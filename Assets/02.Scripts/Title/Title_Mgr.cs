using System;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

// 타이틀 씬에서 로그인·회원가입·자동 로그인·게스트 로그인을 처리하는 매니저
public class Title_Mgr : MonoBehaviour
{
    #region 필드

    [Header("----- GameObject ------")]
    // 로그인 판넬 오브젝트
    public GameObject Login_Panel;
    // 로그인 방식 선택 그룹
    public GameObject Select_Group;
    // 이메일 입력 그룹
    public GameObject Email_Input_Group;
    // 회원가입 판넬
    public GameObject CreateAccountPanel;

    [Header("---- InputField -----")]
    // 이메일 ID 입력 필드
    public InputField ID_InputField;
    // 비밀번호 입력 필드
    public InputField Pw_InputField;
    // 회원가입용 ID 입력 필드
    public InputField Create_ID_InputField;
    // 회원가입용 비밀번호 입력 필드
    public InputField Create_Pw_InputField;

    [Header("---- Button & Options -----")]
    // 로그인 취소 버튼
    public Button Login_Cancel_Btn;
    // 상태 메시지 텍스트
    public Text MessageText;

    // 메시지 표시 타이머 (초)
    private float ShowMsTimer = 0.0f;
    // 이메일 도메인 매핑 오류 여부
    private bool invalidEmailType = false;
    // 이메일 형식 유효성 여부
    private bool isValidFormat = false;
    // 저장된 아이디 임시 보관 문자열
    private string m_SvIdStr = "";

    #endregion

    #region 초기화

    // 저장된 아이디가 있으면 ID 입력칸에 자동으로 채움
    private void Start()
    {
        // 1. 토글 검사 없이, 저장된 아이디가 있으면 무조건 입력칸에 채워줍니다.
        string strId = PlayerPrefs.GetString("MySave_Id", "");
        if (!string.IsNullOrEmpty(strId) && ID_InputField != null)
        {
            ID_InputField.text = strId;
        }

        // (추가 팁) 만약 아까 말씀하신 "기존 유저는 판넬 안 띄우고 바로 시작" 로직을 넣으려면
        // 여기서 strId가 있는지 검사해서 바로 로비로 보내버릴 수도 있습니다!
    }

    // 메시지 표시 타이머를 감소시키고, 만료 시 메시지를 숨김
    private void Update()
    {
        // 메시지 타이머 로직
        if (0.0f < ShowMsTimer)
        {
            ShowMsTimer -= Time.deltaTime;
            if (ShowMsTimer < 0.0f)
            {
                MessageOnOff("", false);
            }
        }
    }

    #endregion

    #region UI 패널 전환 함수

    // 화면 터치 시 저장된 로그인 정보가 있으면 자동 로그인, 없으면 판넬 표시
    public void OnClickScreen()
    {
        string savedId = PlayerPrefs.GetString("MySave_Id", "");
        string savedPw = PlayerPrefs.GetString("MySave_Pw", "");

        if (!string.IsNullOrEmpty(savedId) && !string.IsNullOrEmpty(savedPw))
        {
            MessageOnOff("기존 정보로 접속 중...");

            // 💡 게스트 유저인지 이메일 유저인지 검사합니다.
            if (savedPw == "GUEST")
            {
                // 게스트 자동 로그인
                PlayFab_Mgr.Inst.LoginGuest(savedId,
                    (result) => { UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby"); },
                    (error) => { PlayerPrefs.DeleteKey("MySave_Pw"); Select_Group.SetActive(true); });
            }
            else
            {
                // 이메일 자동 로그인
                ID_InputField.text = savedId;
                Pw_InputField.text = savedPw;
                Submit_LoginBtn();
            }
        }
        else
        {
            if (Login_Panel != null) Login_Panel.SetActive(true);
            if (Select_Group != null) Select_Group.SetActive(true);
            if (Login_Cancel_Btn != null) Login_Cancel_Btn.gameObject.SetActive(true);
        }
    }

    // 로그인 판넬과 선택 그룹을 닫고 타이틀 화면으로 돌아감
    public void GoScreen()
    {
        if (Login_Panel != null) Login_Panel.SetActive(false);
        if (Select_Group != null) Select_Group.SetActive(false);
        if (Login_Cancel_Btn != null) Login_Cancel_Btn.gameObject.SetActive(false);
    }

    // 이메일 로그인 입력 그룹을 열고 선택 그룹을 닫음
    public void EmailLogInOpen()
    {
        if (Select_Group != null) Select_Group.SetActive(false);
        if (Email_Input_Group != null) Email_Input_Group.SetActive(true);
        if (Login_Cancel_Btn != null) Login_Cancel_Btn.gameObject.SetActive(false);
    }

    // 회원가입 판넬을 열고 나머지 판넬을 닫음
    public void CreateAccountOpen()
    {
        if (Login_Panel != null) Login_Panel.SetActive(false);
        if (Select_Group != null) Select_Group.SetActive(false);
        if (Email_Input_Group != null) Email_Input_Group.SetActive(false);
        if (CreateAccountPanel != null) CreateAccountPanel.SetActive(true);
    }

    // 회원가입 취소 시 이메일 로그인 판넬로 복귀하고 입력 초기화
    public void CreateAccountCancel()
    {
        if (CreateAccountPanel != null) CreateAccountPanel.SetActive(false);
        if (Login_Panel != null) Login_Panel.SetActive(true);
        if (Email_Input_Group != null) Email_Input_Group.SetActive(true);

        if (Create_ID_InputField != null) Create_ID_InputField.text = "";
        if (Create_Pw_InputField != null) Create_Pw_InputField.text = "";
    }

    // 이메일 로그인 취소 시 선택 그룹으로 복귀하고 비밀번호 초기화
    public void EmailLogInCancel()
    {
        if (Email_Input_Group != null) Email_Input_Group.SetActive(false);
        if (Select_Group != null) Select_Group.SetActive(true);
        if (Login_Cancel_Btn != null) Login_Cancel_Btn.gameObject.SetActive(true);
        if (Pw_InputField != null) Pw_InputField.text = "";
    }

    #endregion

    #region PlayFab 연동 (PlayFab_Mgr 호출)

    // [이메일 판넬의 '로그인' 버튼] 클릭 시 호출
    public void Submit_LoginBtn()
    {
        string idStr = ID_InputField.text.Trim();
        string pwStr = Pw_InputField.text.Trim();

        if (string.IsNullOrWhiteSpace(idStr) || string.IsNullOrWhiteSpace(pwStr))
        {
            MessageOnOff("Id, Pw는 빈칸 없이 입력해 주세요.");
            return;
        }

        if (!CheckEmailAddress(idStr))
        {
            MessageOnOff("Email 형식이 맞지 않습니다.");
            return;
        }

        MessageOnOff("로그인 시도 중...");
        m_SvIdStr = idStr;

        PlayFab_Mgr.Inst.Login(idStr, pwStr,
            (result) => {
                MessageOnOff("로그인 성공!");

                // [중요] 로그인 성공 시 아이디와 비밀번호를 모두 저장합니다.
                PlayerPrefs.SetString("MySave_Id", idStr);
                PlayerPrefs.SetString("MySave_Pw", pwStr);
                PlayerPrefs.Save();

                // 로비로 이동
                Save_Mgr.Inst.LoadUserData(() =>
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby");
                });
            },
            (error) => {
                // 자동 로그인 중 실패했다면(비번 변경 등), 정보를 지우고 판넬을 띄워줍니다.
                PlayerPrefs.DeleteKey("MySave_Pw");
                MessageOnOff("자동 로그인 실패: 다시 로그인해 주세요.");

                // 다시 로그인 선택창 보여주기
                Select_Group.SetActive(true);
            });
    }

    // 게스트 로그인 버튼 클릭 시 기기 고유 ID로 PlayFab 접속
    public void Submit_GuestLoginBtn()
    {
        MessageOnOff("게스트 계정으로 접속 중...");

        // 유니티가 제공하는 현재 기기의 고유 식별자를 가져옵니다.
        string deviceId = SystemInfo.deviceUniqueIdentifier;

        PlayFab_Mgr.Inst.LoginGuest(deviceId,
            (result) => {
                MessageOnOff("게스트 접속 성공!");

                // 자동 로그인을 위해 게스트 식별자를 저장합니다.
                // (이메일 유저와 구분하기 위해 비밀번호 칸에 "GUEST"라는 암호를 넣어둡니다)
                PlayerPrefs.SetString("MySave_Id", deviceId);
                PlayerPrefs.SetString("MySave_Pw", "GUEST");
                PlayerPrefs.Save();

                // TODO: 로비로 씬 전환
                Save_Mgr.Inst.LoadUserData(() =>
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby");
                });
            },
            (error) => {
                MessageOnOff("게스트 접속 실패 : " + error.ErrorMessage);
            });
    }

    // [회원가입 판넬의 '계정 생성' 버튼] 클릭 시 호출
    public void Submit_CreateAccountBtn()
    {
        string idStr = Create_ID_InputField.text.Trim();
        string pwStr = Create_Pw_InputField.text.Trim();

        if (string.IsNullOrWhiteSpace(idStr) || string.IsNullOrWhiteSpace(pwStr))
        {
            MessageOnOff("Id, Pw는 빈칸 없이 입력해 주세요.");
            return;
        }

        if (!(6 <= pwStr.Length && pwStr.Length <= 20))
        {
            MessageOnOff("비밀번호는 6~20글자로 작성해 주세요.");
            return;
        }

        if (!CheckEmailAddress(idStr))
        {
            MessageOnOff("Email 형식이 맞지 않습니다.");
            return;
        }

        MessageOnOff("회원 가입 중... 잠시만 기다려 주세요.");

        // 💡 수정된 부분: 3번째 인자로 임시 닉네임("신규영주")을 넣어주고, result/error를 받습니다.
        PlayFab_Mgr.Inst.Register(idStr, pwStr, "신규영주",
            (result) => {
                MessageOnOff("가입 성공!");

                if (ID_InputField != null) ID_InputField.text = idStr;
                if (Pw_InputField != null) Pw_InputField.text = pwStr;

                CreateAccountCancel();
            },
            (error) => {
                // PlayFab에서 보내주는 에러 메시지 그대로 출력
                MessageOnOff("가입 실패 : " + error.ErrorMessage);
            });
    }

    #endregion

    #region 유틸리티 (메시지, 정규식)

    // 지정된 메시지를 7초간 표시하는 함수
    private void MessageOnOff(string Mess = "", bool isOn = true)
    {
        if (MessageText != null)
        {
            MessageText.text = Mess;
            MessageText.gameObject.SetActive(isOn);
            if (isOn) ShowMsTimer = 7.0f; // 7초 뒤에 꺼짐
        }
    }

    // 이메일 형식 유효성을 정규식으로 검사하여 결과를 반환
    private bool CheckEmailAddress(string EmailStr)
    {
        invalidEmailType = false;
        isValidFormat = false;

        if (string.IsNullOrEmpty(EmailStr))
            return false;

        EmailStr = Regex.Replace(EmailStr, @"(@)(.+)$", this.DomainMapper, RegexOptions.None);

        if (invalidEmailType)
            return false;

        isValidFormat = Regex.IsMatch(EmailStr,
            @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
            @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
            RegexOptions.IgnoreCase);

        return isValidFormat;
    }

    // 이메일 도메인을 국제화 도메인 이름(IDN)으로 변환하는 정규식 매처
    private string DomainMapper(Match match)
    {
        IdnMapping idn = new IdnMapping();
        string domainName = match.Groups[2].Value;
        try { domainName = idn.GetAscii(domainName); }
        catch (ArgumentException) { invalidEmailType = true; }
        return match.Groups[1].Value + domainName;
    }

    #endregion
}
