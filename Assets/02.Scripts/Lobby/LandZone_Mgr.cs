using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

// 영지 구역 잠금/해금, 오버레이 생성, 구역 구매 처리를 담당하는 매니저
public class LandZone_Mgr : MonoBehaviour
{
    #region 내부 데이터 클래스

    // 영지 구역 데이터 (ID, 이름, 셀 범위, 구매 비용)
    [System.Serializable]
    public class ZoneData
    {
        // 구역 고유 ID
        public int id;
        // 구역 이름
        public string zoneName;
        // 구역 최소 셀 좌표
        public Vector2Int cellMin;
        // 구역 최대 셀 좌표
        public Vector2Int cellMax;
        // 구매 비용 (골드)
        public int costGold;
    }

    #endregion

    #region 필드

    [Header("참조")]
    // 지면 타일맵
    public Tilemap groundTilemap;
    // 잠금 타일이 배치되는 블록 타일맵
    public Tilemap blockTilemap;
    // 잠금 상태를 표시할 타일
    public TileBase lockTile;
    // 메인 카메라
    public Camera mainCamera;
    // 건물 배치 매니저
    public TileBuilding_Mgr buildingMgr;
    // 구매 확인 패널
    public LandPurchasePanel purchasePanel;
    // 오버레이 오브젝트들의 부모 Transform
    public Transform overlayParent;
    // 로비 UI 참조 (구매 후 자원 갱신용)
    public LobbyUI lobbyUI;

    [Header("구역 정의")]
    // 전체 구역 데이터 배열
    public ZoneData[] zones;

    [Header("Overlay 설정")]
    [Range(0.1f, 1f)]
    // 오버레이 쿼드 크기 비율
    public float overlayScale = 0.85f;

    [Header("레벨 요구 설정")]
    // 첫 번째 구역 구매에 필요한 영주 레벨
    public int baseRequiredLevel = 2;
    // 구역 구매마다 증가하는 필요 레벨
    public int levelPerZone = 5;

    // 구역 ID → 오버레이 루트 오브젝트 딕셔너리
    readonly Dictionary<int, GameObject> overlays = new();

    #endregion

    #region 초기화

    // 시작 시 모든 미해금 구역에 블록 타일과 오버레이를 생성
    void Start()
    {
        blockTilemap.color = new Color(0.25f, 0.3f, 0.6f, 0.7f);
        blockTilemap.ClearAllTiles();

        foreach (var zone in zones)
            if (!IsUnlocked(zone.id)) LockZone(zone);
    }

    #endregion

    #region 클릭 처리

    // 마우스 클릭으로 잠긴 구역 셀을 선택 시 구매 패널을 표시 (레벨 부족 시 안내)
    void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (buildingMgr != null && buildingMgr.IsBuildMode) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        var groundPlane = new Plane(Vector3.up, Vector3.zero);
        if (!groundPlane.Raycast(ray, out float dist)) return;

        Vector3Int cell = groundTilemap.WorldToCell(ray.GetPoint(dist));

        foreach (var zone in zones)
        {
            if (IsUnlocked(zone.id)) continue;
            if (cell.x >= zone.cellMin.x && cell.x <= zone.cellMax.x &&
                cell.y >= zone.cellMin.y && cell.y <= zone.cellMax.y)
            {
                int required = GetCurrentRequiredLevel();
                int lordLevel = Save_Mgr.Inst != null ? Save_Mgr.Inst.LordLevel : 1;
                if (lordLevel < required)
                {
                    lobbyUI?.ShowNotice($"영주 레벨 {required} 이상 필요합니다. (현재 Lv.{lordLevel})");
                    return;
                }
                purchasePanel.Show(zone, required, OnPurchase);
                return;
            }
        }
    }

    #endregion

    #region 구역 잠금/해금

    // 구역 범위에 블록 타일을 배치하고 오버레이를 생성
    void LockZone(ZoneData zone)
    {
        for (int x = zone.cellMin.x; x <= zone.cellMax.x; x++)
            for (int y = zone.cellMin.y; y <= zone.cellMax.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                if (groundTilemap.HasTile(cell))
                    blockTilemap.SetTile(cell, lockTile);
            }

        CreateOverlay(zone);
    }

    // 구매 확인 시 골드 소모, 블록 타일 제거, 오버레이 삭제 및 저장
    void OnPurchase(ZoneData zone)
    {
        if (Save_Mgr.Inst == null || !Save_Mgr.Inst.TryUseGold(zone.costGold))
        {
            purchasePanel.ShowNotEnoughGold();
            return;
        }

        // BlockTilemap 타일 제거
        for (int x = zone.cellMin.x; x <= zone.cellMax.x; x++)
            for (int y = zone.cellMin.y; y <= zone.cellMax.y; y++)
                blockTilemap.SetTile(new Vector3Int(x, y, 0), null);

        // 오버레이 제거
        if (overlays.TryGetValue(zone.id, out var go))
        {
            Destroy(go);
            overlays.Remove(zone.id);
        }

        Save_Mgr.Inst.UnlockZone(zone.id);
        Save_Mgr.Inst.SaveUserData(() => lobbyUI?.Refresh());
        purchasePanel.Hide();
    }

    #endregion

    #region 오버레이 생성

    // 구역 중심에 반투명 Quad와 가격·레벨 라벨을 생성하여 묶음 오브젝트로 관리
    void CreateOverlay(ZoneData zone)
    {
        Vector3 wMin = groundTilemap.GetCellCenterWorld(new Vector3Int(zone.cellMin.x, zone.cellMin.y, 0));
        Vector3 wMax = groundTilemap.GetCellCenterWorld(new Vector3Int(zone.cellMax.x, zone.cellMax.y, 0));
        Vector3 center = (wMin + wMax) * 0.5f;
        center.y = 0.02f;

        float sx = (wMax.x - wMin.x + groundTilemap.cellSize.x) * overlayScale;
        float sz = (wMax.z - wMin.z + groundTilemap.cellSize.y) * overlayScale;

        // 반투명 Quad (XZ 평면)
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = $"ZoneOverlay_{zone.id}";
        quad.transform.SetParent(overlayParent);
        quad.transform.position = center;
        quad.transform.rotation = Quaternion.Euler(90, 0, 0);
        quad.transform.localScale = new Vector3(sx, sz, 1f);
        Destroy(quad.GetComponent<MeshCollider>());

        var mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = new Color(0.15f, 0.15f, 0.5f, 0.55f);
        quad.GetComponent<Renderer>().material = mat;

        // 가격 + 필요 레벨 라벨
        var labelGo = new GameObject($"ZoneLabel_{zone.id}");
        labelGo.transform.SetParent(overlayParent);
        labelGo.transform.position = center + Vector3.up * 0.05f;
        labelGo.transform.rotation = Quaternion.LookRotation(
            -mainCamera.transform.forward, mainCamera.transform.up);
        labelGo.transform.localScale = Vector3.one * 0.25f;

        int required = GetCurrentRequiredLevel();
        var tm = labelGo.AddComponent<TextMesh>();
        tm.text = $"{zone.zoneName}\nGold {zone.costGold}\nLv.{required} 필요";
        tm.alignment = TextAlignment.Center;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.fontSize = 28;
        tm.color = Color.white;
        tm.fontStyle = FontStyle.Bold;

        // 두 오브젝트를 묶어서 관리
        var root = new GameObject($"Zone_{zone.id}");
        root.transform.SetParent(overlayParent);
        quad.transform.SetParent(root.transform);
        labelGo.transform.SetParent(root.transform);
        overlays[zone.id] = root;
    }

    #endregion

    #region 유틸리티

    // 특정 구역 ID가 해금되었는지 여부를 반환
    public bool IsUnlocked(int id) => Save_Mgr.Inst != null && Save_Mgr.Inst.IsZoneUnlocked(id);

    // 현재 해금된 구역 수를 기반으로 다음 구역 구매에 필요한 영주 레벨 계산
    // 공식: baseRequiredLevel + (구매한 구역 수) * levelPerZone
    public int GetCurrentRequiredLevel()
    {
        int bought = zones != null ? zones.Count(z => IsUnlocked(z.id)) : 0;
        return baseRequiredLevel + bought * levelPerZone;
    }

    #endregion
}
