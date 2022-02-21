using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;

using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

public class GooglePlayGamesUtils : MonoBehaviour
{
    public static void PostToLeaderboard(long newScore)
    {
        Social.ReportScore(newScore, GPGSIds.leaderboard_high_score, (bool success) => {
            if (success)
            {
                Debug.Log("Posted new score to leaderboard");
            }
            else
            {
                Debug.LogError("Unable to post new score to leaderboard");
            }
        });
    }

    public static void ShowLeaderboardUI()
    {
        // Screen.orientation = ScreenOrientation.Portrait;
        PlayGamesPlatform.Instance.ShowLeaderboardUI(GPGSIds.leaderboard_high_score, (UIStatus status) => {
            // Screen.orientation = ScreenOrientation.LandscapeLeft;
         });
    }

    public static void CompareNSetHighScore(string key, TMP_Text hscore) {
        Social.LoadScores(GPGSIds.leaderboard_high_score, (IScore[] scores) =>
            { 
                if(scores.Length > 0)
                {
                    Debug.Log("Got scores");
                    foreach (IScore score in scores)
                    {
                        if(score.userID == Social.localUser.id)
                        {
                            int localHS = PlayerPrefs.GetInt(key);
                            if(score.value > localHS) {
                                PlayerPrefs.SetInt(key, (int)score.value);
                                hscore.text = score.value.ToString();
                            } else {
                                GooglePlayGamesUtils.PostToLeaderboard(localHS);
                            }
                        }
                    }
                }
                else
                {
                    Debug.Log("No scores");
                }
            });
    }

    private void OnApplicationFocus(bool focusStatus) {
        if(focusStatus) {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }
    }
}
