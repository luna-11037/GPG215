using System;
using UnityEngine;
using LootLocker.Requests;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    [SerializeField] private string leaderboardKey;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SubmitTime(float time)
    {
        if (!LootLockerManager.Instance.sessionStarted)
            return;

        string playerName = LootLockerManager.Instance.currentRunName;

        string runID = Guid.NewGuid().ToString();

        int score = Mathf.RoundToInt(time * 1000f);

        LootLockerSDKManager.SubmitScore(
            runID,
            score,
            leaderboardKey,
            playerName,
            response =>
            {
                if (response.success)
                {
                    Debug.Log("Speedrun time submitted!");
                }
                else
                {
                    Debug.LogError("Score submission failed!");
                }
            }
        );
    }

    public void GetLeaderboard(
        Action<LootLockerGetScoreListResponse> callback)
    {
        LootLockerSDKManager.GetScoreList(
            leaderboardKey,
            5,
            0,
            response =>
            {
                if (response.success)
                {
                    callback?.Invoke(response);
                }
                else
                {
                    Debug.LogError("Couldn't load leaderboard!");
                }
            }
        );
    }
}