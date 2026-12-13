using UnityEngine;

// 레벨업 시 아이템 선택 UI를 표시·숨기고, 랜덤 아이템 3개를 선정하는 컨트롤러
public class LevelUp : MonoBehaviour
{
    #region 필드

    // 이 UI의 RectTransform 참조
    RectTransform rect;
    // 자식의 모든 아이템 슬롯 배열
    Item_Ctrl[] items;

    #endregion

    #region 초기화

    // RectTransform 및 자식 아이템 슬롯 참조 획득
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        items = GetComponentsInChildren<Item_Ctrl>(true);
    }

    void Start()
    {

    }

    void Update()
    {

    }

    #endregion

    #region UI 표시/숨기기

    // 레벨업 UI를 표시하고 게임을 일시 정지
    public void Show()
    {
        Next();
        rect.localScale = Vector3.one;
        Game_Mgr.inst.Stop();
        Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.LevelUp);
        Audio_Mgr.inst.EffectBgm(true);
    }

    // 레벨업 UI를 숨기고 게임을 재개
    public void Hide()
    {
        rect.localScale = Vector3.zero;
        Game_Mgr.inst.Resume();
        Audio_Mgr.inst.PlaySfx(Audio_Mgr.Sfx.Select);
        Audio_Mgr.inst.EffectBgm(false);
    }

    // 지정된 인덱스의 아이템 슬롯 클릭 이벤트를 직접 호출
    public void Select(int index)
    {
        items[index].OnClick();
    }

    #endregion

    #region 랜덤 아이템 선정

    // 중복 없이 랜덤 3개의 아이템 슬롯만 활성화
    void Next()
    {
        foreach (Item_Ctrl item in items)
        {
            item.gameObject.SetActive(false);
        }

        if (items.Length < 3)
        {
            Debug.LogError("[LevelUp] 아이템 슬롯이 최소 3개 이상 필요합니다.");
            return;
        }

        int[] ran = new int[3];

        while (true)
        {
            ran[0] = Random.Range(0, items.Length);
            ran[1] = Random.Range(0, items.Length);
            ran[2] = Random.Range(0, items.Length);

            if (ran[0] != ran[1] && ran[1] != ran[2] && ran[0] != ran[2])
                break;
        }

        for (int index = 0; index < ran.Length; index++)
        {
            Item_Ctrl ranItem = items[ran[index]];

            if (ranItem.level == ranItem.data.damages.Length)
            {
                if (items.Length > 4)
                    items[4].gameObject.SetActive(true);
            }
            else
            {
                ranItem.gameObject.SetActive(true);
            }
        }
    }

    #endregion
}
