using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// 타일맵 기반 건물 배치 모드, 미리보기(고스트), 이동, 복원을 관리하는 매니저
public class TileBuilding_Mgr : MonoBehaviour
{
    #region 필드

    [Header("Tilemaps")]
    // 지면 타일맵
    public Tilemap groundTilemap;
    // 건설 가능 타일맵
    public Tilemap buildableTilemap;
    // 잠금/블록 타일맵
    public Tilemap blockTilemap;

    [Header("Camera")]
    // 메인 카메라
    public Camera mainCamera;

    [Header("Building")]
    // 현재 선택된 건물 데이터
    public BuildingData selectedBuildingData;
    // 건물 오브젝트들이 배치될 부모 Transform
    public Transform buildingParent;

    [Header("Preview")]
    // 미리보기 타일맵
    public Tilemap previewTilemap;
    // 건설 가능 상태 타일
    public TileBase canBuildTile;
    // 건설 불가 상태 타일
    public TileBase cannotBuildTile;

    [Header("UI")]
    // 로비 UI 참조
    public LobbyUI lobbyUI;
    // 건물 정보 패널 참조
    public BuildingInfoPanel buildingInfoPanel;

    // 건설 모드 활성 여부
    bool isBuildMode;
    // 현재 마우스가 가리키는 셀 위치
    Vector3Int currentCell;

    // 현재 고스트의 좌우 반전 여부
    bool currentFlipX;
    // 이동 중인 건물 컨트롤러
    Building_Ctrl movingBuilding;
    // 이동 전 건물 레벨 백업
    int movingOriginalLevel;
    // 고스트(미리보기) 오브젝트
    GameObject ghostBuilding;
    // 고스트의 SpriteRenderer
    SpriteRenderer ghostRenderer;

    // 건설 모드 여부 외부 공개 프로퍼티
    public bool IsBuildMode => isBuildMode;

    // 셀 위치 → 건물 컨트롤러 딕셔너리 (배치 충돌 검사용)
    Dictionary<Vector3Int, Building_Ctrl> builtBuildings = new Dictionary<Vector3Int, Building_Ctrl>();

    #endregion

    #region 초기화

    // 카메라가 없으면 Camera.main으로 자동 할당
    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    #endregion

    #region 업데이트

    // 건설 모드 여부에 따라 미리보기 갱신 / 클릭 배치 / 수확 클릭 처리
    private void Update()
    {
        if (isBuildMode)
        {
            UpdatePreview();

            if (Input.GetKeyDown(KeyCode.F))
            {
                currentFlipX = !currentFlipX;
                lobbyUI?.ShowNotice(currentFlipX ? "[F] 뒤집기 ON" : "[F] 뒤집기 OFF");
            }

            if (Input.GetMouseButtonDown(0))
                TryBuildAtMousePosition();

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
                EndBuildMode();
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
                TryHarvestAtMousePosition();
        }
    }

    #endregion

    #region 수확 클릭

    // 건설 모드 외에 건물을 클릭하면 정보 패널을 열음
    void TryHarvestAtMousePosition()
    {
        if (mainCamera == null) return;

        // UI 위에서 클릭 시 무시
        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 200f))
        {
            if (hit.collider.TryGetComponent<Building_Ctrl>(out var building))
                building.OpenInfoPanel();
        }
    }

    #endregion

    #region 고스트 미리보기

    // 마우스 위치의 셀에 고스트를 이동시키고 건설 가능 여부에 따라 색상 변경
    void UpdatePreview()
    {
        if (mainCamera == null || selectedBuildingData == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (!groundPlane.Raycast(ray, out float enter)) return;

        Vector3 worldPos = ray.GetPoint(enter);
        Vector3Int cellPos = groundTilemap.WorldToCell(worldPos);
        bool canPlace = CanBuild(cellPos);

        if (ghostBuilding != null)
        {
            ghostBuilding.transform.position = GetBuildCenter(cellPos, selectedBuildingData);

            if (ghostRenderer != null)
            {
                ghostRenderer.color = canPlace
                    ? new Color(0.4f, 1f, 0.4f, 0.6f)
                    : new Color(1f, 0.3f, 0.3f, 0.6f);
                ghostRenderer.flipX = currentFlipX;
                Vector3 p = ghostBuilding.transform.position;
                ghostRenderer.sortingOrder = Mathf.RoundToInt(-(p.x + p.z) * 100);
            }
        }
    }

    #endregion

    #region 건설 처리

    // 마우스 위치를 지면에 레이캐스트하여 건물 배치 시도
    void TryBuildAtMousePosition()
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 worldPos = ray.GetPoint(enter);
            Vector3Int cellPos = groundTilemap.WorldToCell(worldPos);
            TryBuild(cellPos);
        }
    }

    // 셀 위치에 건물 배치 가능 여부 확인 후 이동 또는 신규 건설 처리
    void TryBuild(Vector3Int cellPos)
    {
        if (selectedBuildingData == null)
        {
            Debug.LogWarning("[TileBuilding_Mgr] 선택된 건물 데이터가 없습니다.");
            return;
        }

        if (!CanBuild(cellPos))
        {
            Debug.Log("건설할 수 없는 위치입니다.");
            return;
        }

        if (movingBuilding != null)
        {
            Building_Ctrl old = movingBuilding;
            Vector3Int oldCell = old.cellPos;
            int savedLevel = movingOriginalLevel;
            movingBuilding = null;

            Save_Mgr.Inst.RemoveBuilding(oldCell);
            Destroy(old.gameObject);

            PlaceBuilding(selectedBuildingData, cellPos, savedLevel, currentFlipX);
            Save_Mgr.Inst.RegisterBuilding(selectedBuildingData.id, cellPos, savedLevel, currentFlipX);

            string movedName = selectedBuildingData.buildingName;
            Save_Mgr.Inst.SaveUserData(() =>
            {
                lobbyUI?.Refresh();
                lobbyUI?.ShowNotice($"{movedName} 이동 완료!");
            });
        }
        else
        {
            if (!Save_Mgr.Inst.TryUseGold(selectedBuildingData.costGold))
            {
                lobbyUI?.ShowNotice($"골드가 부족합니다. (필요 {selectedBuildingData.costGold} / 보유 {Save_Mgr.Inst.Gold})");
                lobbyUI?.Refresh();
                return;
            }

            if (selectedBuildingData.buildingPrefab == null)
            {
                Debug.LogError("[TileBuilding_Mgr] 건물 프리팩이 없습니다.");
                return;
            }

            PlaceBuilding(selectedBuildingData, cellPos, 0, currentFlipX);
            Save_Mgr.Inst.RegisterBuilding(selectedBuildingData.id, cellPos, 0, currentFlipX);

            // 새 건물 설치 시 영주 경험치 +20
            Save_Mgr.Inst.AddLordExp(20);

            string builtName = selectedBuildingData.buildingName;
            Save_Mgr.Inst.SaveUserData(() =>
            {
                lobbyUI?.Refresh();
                lobbyUI?.ShowNotice($"{builtName} 건설 완료!");
            });
        }

        EndBuildMode();
    }

    #endregion

    #region 저장/복원

    // 저장된 건물 목록을 씬에 복원
    public void RestoreBuildings(List<Save_Mgr.BuildingRecord> records)
    {
        if (records == null || records.Count == 0) return;

        var allDatas = lobbyUI?.buildingDatas;
        if (allDatas == null) return;

        foreach (var record in records)
        {
            BuildingData data = allDatas.Find(d => d.id == record.id);
            if (data == null)
            {
                Debug.LogWarning($"[TileBuilding_Mgr] 저장된 건물 ID를 찾을 수 없음: {record.id}");
                continue;
            }

            if (data.buildingPrefab == null)
            {
                Debug.LogWarning($"[TileBuilding_Mgr] 건물 프리팩 없음: {record.id}");
                continue;
            }

            PlaceBuilding(data, new Vector3Int(record.x, record.y, 0), record.level, record.flipX);
        }

        Debug.Log($"[TileBuilding_Mgr] 건물 복원 완료: {records.Count}개");
    }

    #endregion

    #region 건물 배치

    // 프리팹을 인스턴스화하고 Building_Ctrl을 초기화하며 셀 점유 딕셔너리에 등록
    void PlaceBuilding(BuildingData data, Vector3Int cellPos, int savedLevel = 0, bool savedFlipX = false)
    {
        Vector3 buildPos = GetBuildCenter(cellPos, data);

        GameObject go = Instantiate(data.buildingPrefab, buildPos, Quaternion.identity, buildingParent);
        Building_Ctrl building = go.GetComponent<Building_Ctrl>() ?? go.AddComponent<Building_Ctrl>();
        building.Init(data, cellPos, lobbyUI, buildingInfoPanel, savedLevel, savedFlipX);

        foreach (Vector3Int offset in GetOccupiedOffsets(data))
            builtBuildings[cellPos + offset] = building;
    }

    #endregion

    #region 건설 모드 제어

    // 건설 모드 시작: 선택 데이터 설정, 고스트 생성, 안내 메시지 표시
    public void StartBuildMode(BuildingData data)
    {
        selectedBuildingData = data;
        isBuildMode = true;
        currentCell = new Vector3Int(int.MinValue, int.MinValue, 0);
        currentFlipX = false;

        CreateGhost(data);

        if (previewTilemap != null)
            previewTilemap.ClearAllTiles();

        lobbyUI?.ShowNotice("[F] 뒤집기  [ESC/우클릭] 취소");
    }

    // 이동 모드 시작: 기존 건물을 비활성화하고 건설 모드로 전환
    public void StartMoveMode(Building_Ctrl building)
    {
        movingBuilding = building;
        movingOriginalLevel = building.Level;

        foreach (Vector3Int offset in GetOccupiedOffsets(building.data))
            builtBuildings.Remove(building.cellPos + offset);

        building.gameObject.SetActive(false);
        StartBuildMode(building.data);
        currentFlipX = building.flipX;
    }

    // 건설 모드 종료: 상태 초기화, 고스트 제거, 이동 중 건물 복원
    public void EndBuildMode()
    {
        isBuildMode = false;
        selectedBuildingData = null;
        currentFlipX = false;

        DestroyGhost();

        if (movingBuilding != null)
        {
            movingBuilding.gameObject.SetActive(true);
            foreach (Vector3Int offset in GetOccupiedOffsets(movingBuilding.data))
                builtBuildings[movingBuilding.cellPos + offset] = movingBuilding;
            movingBuilding = null;
        }

        if (previewTilemap != null)
            previewTilemap.ClearAllTiles();
    }

    #endregion

    #region 고스트 관리

    // 건물 프리팹을 기반으로 반투명 고스트 오브젝트 생성
    void CreateGhost(BuildingData data)
    {
        DestroyGhost();
        if (data.buildingPrefab == null) return;

        ghostBuilding = Instantiate(data.buildingPrefab, Vector3.zero, Quaternion.identity);
        ghostBuilding.name = "GhostPreview";

        foreach (var col in ghostBuilding.GetComponentsInChildren<Collider>())
            col.enabled = false;
        foreach (var mb in ghostBuilding.GetComponentsInChildren<MonoBehaviour>())
            mb.enabled = false;

        ghostRenderer = ghostBuilding.GetComponentInChildren<SpriteRenderer>();
        if (ghostRenderer != null)
            ghostRenderer.color = new Color(0.4f, 1f, 0.4f, 0.6f);
    }

    // 고스트 오브젝트를 파괴하고 참조 초기화
    void DestroyGhost()
    {
        if (ghostBuilding != null)
        {
            Destroy(ghostBuilding);
            ghostBuilding = null;
            ghostRenderer = null;
        }
    }

    #endregion

    #region 유틸리티

    // 지정 셀에 선택된 건물 크기만큼 배치 가능한지 검사
    bool CanBuild(Vector3Int cellPos)
    {
        if (groundTilemap == null || buildableTilemap == null || selectedBuildingData == null)
            return false;

        foreach (Vector3Int offset in GetOccupiedOffsets(selectedBuildingData))
        {
            Vector3Int cell = cellPos + offset;

            if (!groundTilemap.HasTile(cell)) return false;
            if (!buildableTilemap.HasTile(cell)) return false;
            if (blockTilemap != null && blockTilemap.HasTile(cell)) return false;
            if (builtBuildings.ContainsKey(cell)) return false;
        }

        return true;
    }

    // 건물 크기(sizeX, sizeZ)에 따른 점유 오프셋 목록 반환
    List<Vector3Int> GetOccupiedOffsets(BuildingData data)
    {
        var offsets = new List<Vector3Int>();
        int sx = Mathf.Max(1, data.sizeX);
        int sz = Mathf.Max(1, data.sizeZ);

        for (int x = 0; x < sx; x++)
            for (int z = 0; z < sz; z++)
                offsets.Add(new Vector3Int(x, z, 0));

        return offsets;
    }

    // 건물 크기를 고려한 배치 중심 월드 좌표 반환
    Vector3 GetBuildCenter(Vector3Int cellPos, BuildingData data)
    {
        int sx = Mathf.Max(1, data.sizeX);
        int sz = Mathf.Max(1, data.sizeZ);

        Vector3 min = groundTilemap.GetCellCenterWorld(cellPos);
        Vector3 max = groundTilemap.GetCellCenterWorld(cellPos + new Vector3Int(sx - 1, sz - 1, 0));

        return (min + max) / 2f;
    }

    // 고스트 오브젝트의 중심 월드 좌표를 previewTilemap 기준으로 계산
    Vector3 GetGhostCenter(Vector3Int cellPos)
    {
        int sx = Mathf.Max(1, selectedBuildingData.sizeX);
        int sz = Mathf.Max(1, selectedBuildingData.sizeZ);

        // previewTilemap 기준으로 중심 좌표 계산
        Vector3 min = previewTilemap.GetCellCenterWorld(cellPos);
        Vector3 max = previewTilemap.GetCellCenterWorld(cellPos + new Vector3Int(sx - 1, sz - 1, 0));
        return (min + max) / 2f;
    }

    #endregion
}
