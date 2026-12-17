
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

    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        if (currentScene == 0)
        {
            SceneManager.LoadScene(1);
        }
        else if (currentScene == 1)
        {
            SceneManager.LoadScene(2);
        }
        else if (currentScene == 2)
        {
            SceneManager.LoadScene(3);
        }
        else if (currentScene == 3)
        {
            SpeedrunTime.Instance.CompleteRun();
            SceneManager.LoadScene(4);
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
        SpeedrunTime.Instance.ResetTimer();
        LootLockerManager.Instance.StartNewGuestSession();
        SceneManager.LoadScene(0);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
