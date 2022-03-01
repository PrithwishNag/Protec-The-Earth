using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;

using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;
using UnityEngine.Events;

public class GooglePlayGamesUtils : MonoBehaviour
{
    public static UnityEvent OnCompleteCompareNSetHighScore;

    private void Awake() {
        GooglePlayGamesUtils.OnCompleteCompareNSetHighScore = 
        new UnityEvent();
    }

    public static void PostToLeaderboard(long newScore)
    {
        if(Social.localUser.authenticated) {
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
    }

    public static void ShowLeaderboardUI()
    {
        if(Social.localUser.authenticated) {
            PlayGamesPlatform.Instance.ShowLeaderboardUI(GPGSIds.leaderboard_high_score, (UIStatus status) => {});
        }
    }

    public static void CompareNSetHighScore() {
        const string key = "Highscore";
        if(Social.localUser.authenticated) {
            Social.LoadScores(GPGSIds.leaderboard_high_score, (IScore[] scores) =>
                { 
                    if(scores.Length > 0)
                    {
                        Debug.Log("Got scores");
                        bool foundUser = false;
                        foreach (IScore score in scores)
                        {
                            if(score.userID == Social.localUser.id)
                            {
                                foundUser = true;
                                int localHS = PlayerPrefs.GetInt(key);
                                int maxHS = 0;
                                if(score.value >= localHS) {
                                    maxHS = (int)score.value;
                                    PlayerPrefs.SetInt(key, (int)score.value);
                                } else {
                                    maxHS = localHS;
                                    GooglePlayGamesUtils.PostToLeaderboard(localHS);
                                }
                                OnCompleteCompareNSetHighScore.Invoke();
                            }
                        }
                        if(!foundUser) {
                            int localHS = PlayerPrefs.GetInt(key);
                            GooglePlayGamesUtils.PostToLeaderboard(localHS);
                        }
                    }
                    else
                    {
                        Debug.Log("No scores");
                    }
                });
        }
    }
}
