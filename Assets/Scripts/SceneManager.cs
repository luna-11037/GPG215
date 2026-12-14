
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    public static SceneManagerScript Instance;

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

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadNextLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Start")
        {
            LoadScene("Level1");
        }
        else if (currentScene == "Level1")
        {
            LoadScene("Level2");
        }
        else if (currentScene == "Level2")
        {
            LoadScene("Level3");
        }
        else if (currentScene == "Level3")
        {
            SpeedrunTime.Instance.CompleteRun();
            LoadScene("Leaderboard");
        }
    }

    public void RetryLevel()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToStart()
    {
        LootLockerManager.Instance.currentRunName = "";
        SpeedrunTime.Instance.ResetTimer();
        LoadScene("Start");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
