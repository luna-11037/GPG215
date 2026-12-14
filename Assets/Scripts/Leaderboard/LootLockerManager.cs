using UnityEngine;
using UnityEngine.SceneManagement;
using LootLocker.Requests;

public class LootLockerManager : MonoBehaviour
{
    public static LootLockerManager Instance;

    public bool sessionStarted;

    public string loginStatus = "Starting...";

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
                loginStatus = "Login successful!";
            }
            else
            {
                loginStatus = "Login failed: " + response.errorData.message;
            }
        });
    }

    public void StartNewGuestSession()
    {
        sessionStarted = false;
        currentRunName = "";
        loginStatus = "Starting new session...";

        LootLockerSDKManager.StartGuestSession(response =>
        {
            if (response.success)
            {
                sessionStarted = true;
                loginStatus = "Login successful!";
            }
            else
            {
                sessionStarted = false;
                loginStatus = "Login failed: " + response.errorData.message;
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