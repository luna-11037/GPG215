using UnityEngine;
using UnityEngine.SceneManagement;
using LootLocker.Requests;

public class LootLockerManager : MonoBehaviour
{
    public static LootLockerManager Instance;

    public bool sessionStarted;

    public string currentRunName;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LootLockerSDKManager.StartGuestSession(response =>
        {
            if (response.success)
            {
                sessionStarted = true;
                Debug.Log("Guest session started!");
            }
            else
            {
                Debug.LogError("Guest login failed!");
            }
        });
    }

    public bool SetRunName(string playerName)
    {
        playerName = playerName.Trim();

        if (string.IsNullOrEmpty(playerName))
            return false;

        currentRunName = playerName;
        return true;
    }
}