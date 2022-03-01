using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

public class GooglePlayGamesSignIn : MonoBehaviour {

    private void Start()
    {
        AuthenticateUser();
        DontDestroyOnLoad(this.gameObject);
    }
    
    void AuthenticateUser()
    {
        PlayGamesClientConfiguration config = new PlayGamesClientConfiguration.Builder().Build();
        PlayGamesPlatform.InitializeInstance(config);
        PlayGamesPlatform.Activate();
        Social.localUser.Authenticate((bool success, string msg) =>
        {
            if (success == true)
            {
                Debug.Log("Logged in to Google Play Games Services");
                GooglePlayGamesUtils.CompareNSetHighScore();
            }
            else
            {
                Debug.LogError("Unable to sign in to Google Play Games Services: " + msg);
            }
        });
        
    }
}
