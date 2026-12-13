using UnityEngine;
using UnityEngine.UI;

// 캐릭터 선택 목록의 개별 카드 UI: 초상화·이름 표시, 선택/강화 버튼 이벤트 관리
public class CharacterCard : MonoBehaviour
{
    #region 필드

    // 캐릭터 초상화 이미지
    public Image portrait;
    // 캐릭터 이름 텍스트
    public Text nameText;
    // 캐릭터 선택 버튼
    public Button selectButton;
    // 강화 화면으로 이동하는 버튼
    public Button enhanceButton;
    // 선택된 상태를 표시하는 마크 오브젝트
    public GameObject selectedMark;

    // 이 카드가 나타내는 캐릭터 ID
    int characterId;
    // 선택 콜백 (외부에서 주입)
    System.Action<int> onSelect;

    #endregion

    #region 초기화

    // 캐릭터 ID, 스프라이트, 이름, 선택/강화 콜백으로 카드 UI를 초기화
    public void Init(int id, Sprite sprite, string charName, System.Action<int> onSelect, System.Action<int> onEnhance = null)
    {
        characterId = id;

        if (portrait != null)   portrait.sprite = sprite;
        if (nameText != null)   nameText.text   = charName;

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => onSelect?.Invoke(characterId));
        }
        if (enhanceButton != null && onEnhance != null)
        {
            enhanceButton.onClick.RemoveAllListeners();
            enhanceButton.onClick.AddListener(() => onEnhance?.Invoke(characterId));
        }
    }

    #endregion

    #region 선택 표시

    // 선택된 상태(selectedMark) 활성화/비활성화
    public void SetSelected(bool on)
    {
        if (selectedMark != null) selectedMark.SetActive(on);
    }

    #endregion
}
