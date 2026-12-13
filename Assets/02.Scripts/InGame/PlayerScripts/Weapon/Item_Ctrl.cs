using UnityEngine;
using UnityEngine.UI;

// 레벨업 선택 UI 아이템 슬롯: 데이터 표시, 클릭 시 무기/장비 생성 또는 강화를 처리
public class Item_Ctrl : MonoBehaviour
{
    #region 필드

    // 이 슬롯에 연결된 아이템 데이터
    public ItemData data;
    // 현재 아이템 레벨
    public int level;
    // 생성된 무기 컴포넌트 참조
    public Weapon weapon;
    // 생성된 장비 컴포넌트 참조
    public Gear gear;

    // 아이템 아이콘 Image 컴포넌트
    Image icon;
    // 레벨 표시 Text 컴포넌트
    Text textLevel;
    // 이름 표시 Text 컴포넌트
    Text textName;
    // 설명 표시 Text 컴포넌트
    Text textDesc;

    #endregion

    #region 초기화

    // UI 컴포넌트 참조 획득 및 아이콘·이름 초기 설정
    private void Awake()
    {
        if (data == null)
        {
            Debug.LogError($"[Item_Ctrl] {name}에 ItemData가 연결되어 있지 않습니다.");
            return;
        }

        icon = GetComponentsInChildren<Image>()[1];
        icon.sprite = data.itemIcon;

        Text[] texts = GetComponentsInChildren<Text>();

        if (texts.Length < 3)
        {
            Debug.LogError($"[Item_Ctrl] {name}에 Text UI가 3개 필요합니다.");
            return;
        }

        textLevel = texts[0];
        textName = texts[1];
        textDesc = texts[2];

        textName.text = data.itemName;
    }

    // 활성화 시 현재 레벨에 맞는 설명 텍스트를 갱신
    private void OnEnable()
    {
        if (data == null) return;
        if (data.damages == null || level >= data.damages.Length) return;

        textLevel.text = $"Lv.{level + 1}";

        switch (data.itemType)
        {
            case ItemData.ItemType.Melee:
            case ItemData.ItemType.Range:
                textDesc.text = string.Format(data.itemDesc, data.damages[level] * 100, data.counts[level]);
                break;

            case ItemData.ItemType.Glove:
            case ItemData.ItemType.Shoe:
                textDesc.text = string.Format(data.itemDesc, data.damages[level] * 100);
                break;

            default:
                textDesc.text = string.Format(data.itemDesc);
                break;
        }
    }

    #endregion

    #region 클릭 처리

    // 아이템 슬롯 클릭 시 유형에 따라 무기/장비를 생성하거나 기존 것을 강화
    public void OnClick()
    {
        switch (data.itemType)
        {
            case ItemData.ItemType.Melee:
            case ItemData.ItemType.Range:
                if (level == 0)
                {
                    GameObject newWeapon = new GameObject();
                    weapon = newWeapon.AddComponent<Weapon>();
                    weapon.Init(data);
                }
                else
                {
                    float nextDamage = data.baseDamage;
                    int nextCount = 0;

                    nextDamage += data.baseDamage * data.damages[level];
                    nextCount += data.counts[level];

                    weapon.LevelUp(nextDamage, nextCount);
                }
                level++;
                break;
            case ItemData.ItemType.Glove:
            case ItemData.ItemType.Shoe:
                if (level == 0)
                {
                    GameObject newGear = new GameObject();
                    gear = newGear.AddComponent<Gear>();
                    gear.Init(data);
                }
                else
                {
                    float nextRate = data.damages[level];
                    gear.LevelUp(nextRate);
                }
                level++;
                break;
            case ItemData.ItemType.Heal:
                Game_Mgr.inst.health = Game_Mgr.inst.maxHealth;
                break;
        }

        if (level == data.damages.Length)
        {
            GetComponent<Button>().interactable = false;
        }
    }

    #endregion
}
