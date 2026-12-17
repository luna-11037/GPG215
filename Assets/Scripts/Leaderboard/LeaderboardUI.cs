using TMPro;
using UnityEngine;
using LootLocker.Requests;

public class LeaderboardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text leaderboardText;

    private void Start()
    {
        ShowLeaderboard();
    }

    public void ShowLeaderboard()
    {
        leaderboardText.text = "Loading...";

        LeaderboardManager.Instance.GetLeaderboard(
            UpdateLeaderboard
        );
    }

    private void UpdateLeaderboard(LootLockerGetScoreListResponse response)
    {
        leaderboardText.text = "";

        foreach (var entry in response.items)
        {
            string playerName = entry.metadata;

            float time = entry.score / 1000f;

            int minutes = Mathf.FloorToInt(time / 60f);
            float seconds = time % 60f;

            leaderboardText.text +=
                entry.rank + ". " +
                playerName + " - " +
                minutes.ToString("00") + ":" +
                seconds.ToString("00.000") + "\n";
        }
    }
}