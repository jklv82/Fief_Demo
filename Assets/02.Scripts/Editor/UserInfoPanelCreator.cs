using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

// 에디터 메뉴에서 UserInfoPanel을 자동 생성하는 유틸리티
public class UserInfoPanelCreator
{
    [MenuItem("Tools/Create UserInfoPanel")]
    static void CreateUserInfoPanel()
    {
        var canvas = GameObject.Find("Canvas");
        if (canvas == null) { Debug.LogError("Canvas를 찾을 수 없습니다."); return; }

        // ── 루트 패널 ──────────────────────────────────────────────────────
        var panelGO = new GameObject("UserInfoPanel");
        panelGO.transform.SetParent(canvas.transform, false);
        var panelRect = panelGO.AddComponent<RectTransform>();
        panelRect.sizeDelta = new Vector2(500, 620);
        panelRect.anchoredPosition = Vector2.zero;
        var bg = panelGO.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

        var uiPanel = panelGO.AddComponent<UserInfoPanel>();

        // ── 제목 ─────────────────────────────────────────────────────────
        AddTitle(panelGO, "영주 정보", new Vector2(0, 270));

        // ── 영주 레벨 & 경험치 ────────────────────────────────────────────
        uiPanel.lordLevelText = AddText(panelGO, "영주 Lv.1",  new Vector2(-80, 220), 22, FontStyle.Bold);
        uiPanel.lordExpText   = AddText(panelGO, "0 / 100 EXP", new Vector2(80, 220), 18);

        var sliderGO = new GameObject("LordExpBar");
        sliderGO.transform.SetParent(panelGO.transform, false);
        var sliderRect = sliderGO.AddComponent<RectTransform>();
        sliderRect.sizeDelta = new Vector2(420, 20);
        sliderRect.anchoredPosition = new Vector2(0, 190);
        uiPanel.lordExpBar = sliderGO.AddComponent<Slider>();
        uiPanel.lordExpBar.minValue = 0; uiPanel.lordExpBar.maxValue = 1; uiPanel.lordExpBar.value = 0;

        // ── 구분선 + 자원 ─────────────────────────────────────────────────
        AddLabel(panelGO, "─────  자원  ─────", new Vector2(0, 155), 16);
        uiPanel.goldText    = AddLabelValue(panelGO, "골드",     new Vector2(0, 120));
        uiPanel.ironText    = AddLabelValue(panelGO, "철광석",   new Vector2(0, 85));
        uiPanel.foodText    = AddLabelValue(panelGO, "식량",     new Vector2(0, 50));
        uiPanel.crystalText = AddLabelValue(panelGO, "크리스탈", new Vector2(0, 15));

        // ── 강화 ─────────────────────────────────────────────────────────
        AddLabel(panelGO, "─────  캐릭터 강화  ─────", new Vector2(0, -25), 16);
        uiPanel.attackLevelText = AddLabelValue(panelGO, "공격력",   new Vector2(0, -60));
        uiPanel.speedLevelText  = AddLabelValue(panelGO, "이동속도", new Vector2(0, -95));
        uiPanel.hpLevelText     = AddLabelValue(panelGO, "최대체력", new Vector2(0, -130));

        // ── 영지 현황 ─────────────────────────────────────────────────────
        AddLabel(panelGO, "─────  영지 현황  ─────", new Vector2(0, -170), 16);
        uiPanel.zoneCountText     = AddLabelValue(panelGO, "구역 해금",      new Vector2(0, -205));
        uiPanel.buildingCountText = AddLabelValue(panelGO, "건물 배치",      new Vector2(0, -240));
        uiPanel.nextZoneLevelText = AddLabelValue(panelGO, "다음 구역 조건", new Vector2(0, -275));

        // ── 닫기 버튼 ─────────────────────────────────────────────────────
        var closeBtnGO = new GameObject("CloseButton");
        closeBtnGO.transform.SetParent(panelGO.transform, false);
        var closeBtnRect = closeBtnGO.AddComponent<RectTransform>();
        closeBtnRect.sizeDelta = new Vector2(80, 40);
        closeBtnRect.anchoredPosition = new Vector2(190, 270);
        var closeImg = closeBtnGO.AddComponent<Image>();
        closeImg.color = new Color(0.7f, 0.2f, 0.2f, 1f);
        var closeBtn = closeBtnGO.AddComponent<Button>();
        uiPanel.closeButton = closeBtn;
        AddText(closeBtnGO, "닫기", Vector2.zero, 16).color = Color.white;

        // LandZone_Mgr 자동 연결 시도
        var lzm = GameObject.FindFirstObjectByType<LandZone_Mgr>();
        if (lzm != null) uiPanel.landZoneMgr = lzm;

        panelGO.SetActive(false);

        EditorUtility.SetDirty(panelGO);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[UserInfoPanelCreator] UserInfoPanel 생성 완료! LobbyUI.userInfoPanel에 연결하고 UserInfoBtn.onClick에 LobbyUI.OpenUserInfoPanel을 등록하세요.");
        Selection.activeGameObject = panelGO;
    }

    static Text AddText(GameObject parent, string content, Vector2 pos, int size, FontStyle style = FontStyle.Normal)
    {
        var go = new GameObject(content.Length > 8 ? content.Substring(0,8) : content);
        go.transform.SetParent(parent.transform, false);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(200, 30);
        rect.anchoredPosition = pos;
        var t = go.AddComponent<Text>();
        t.text = content;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = size;
        t.fontStyle = style;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        return t;
    }

    static void AddTitle(GameObject parent, string content, Vector2 pos)
    {
        var t = AddText(parent, content, pos, 24, FontStyle.Bold);
        t.GetComponent<RectTransform>().sizeDelta = new Vector2(460, 40);
    }

    static void AddLabel(GameObject parent, string content, Vector2 pos, int size)
    {
        var t = AddText(parent, content, pos, size);
        t.GetComponent<RectTransform>().sizeDelta = new Vector2(460, 30);
    }

    // 라벨(왼쪽) + 값 텍스트(오른쪽) 쌍 생성, 값 텍스트를 반환
    static Text AddLabelValue(GameObject parent, string label, Vector2 pos)
    {
        var labelText = AddText(parent, label, pos + new Vector2(-100, 0), 18);
        labelText.alignment = TextAnchor.MiddleLeft;
        labelText.GetComponent<RectTransform>().sizeDelta = new Vector2(200, 30);

        var valueText = AddText(parent, "—", pos + new Vector2(110, 0), 18, FontStyle.Bold);
        valueText.alignment = TextAnchor.MiddleRight;
        valueText.GetComponent<RectTransform>().sizeDelta = new Vector2(200, 30);
        return valueText;
    }
}
