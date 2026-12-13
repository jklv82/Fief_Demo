using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections.Generic;

// PlayFab 서버 연동을 담당하는 싱글톤 매니저
public class PlayFab_Mgr : G_Singleton<PlayFab_Mgr>
{
    #region 로그인

    // 이메일·비밀번호로 PlayFab 로그인 요청
    public void Login(string email, string password, Action<LoginResult> onSuccess, Action<PlayFabError> onFailure)
    {
        var request = new LoginWithEmailAddressRequest
        {
            Email = email,
            Password = password,
            InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
            {
                GetPlayerProfile = true,
                ProfileConstraints = new PlayerProfileViewConstraints { ShowDisplayName = true },
                GetUserData = true
            }
        };

        PlayFabClientAPI.LoginWithEmailAddress(request, onSuccess, onFailure);
    }

    // 기기 고유 ID를 사용한 게스트 로그인 요청
    public void LoginGuest(string customId, Action<LoginResult> onSuccess, Action<PlayFabError> onFailure)
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = customId,
            CreateAccount = true, // 계정이 없으면 자동으로 신규 계정을 만듭니다!
            InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
            {
                GetPlayerProfile = true,
                ProfileConstraints = new PlayerProfileViewConstraints { ShowDisplayName = true },
                GetUserData = true
            }
        };

        PlayFabClientAPI.LoginWithCustomID(request, onSuccess, onFailure);
    }

    #endregion

    #region 회원가입

    // 이메일·비밀번호·닉네임으로 PlayFab 회원가입 요청
    public void Register(string email, string password, string nickname, Action<RegisterPlayFabUserResult> onSuccess, Action<PlayFabError> onFailure)
    {
        var request = new RegisterPlayFabUserRequest
        {
            Email = email,
            Password = password,
            //DisplayName = nickname, // 튜토리얼에서 이 부분은 필요할 때 활성화합니다.
            RequireBothUsernameAndEmail = false
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, onSuccess, onFailure);
    }

    #endregion
}
