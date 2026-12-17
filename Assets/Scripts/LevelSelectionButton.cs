using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectionButton : MonoBehaviour
{
    public void LoadLevelOne()
    {
        SceneManager.LoadSceneAsync("Level1");

    }

    public void LoadLevelTwo()
    {
        SceneManager.LoadSceneAsync("Level2");
    }

    public void LoadLevelThree()
    {
        SceneManager.LoadSceneAsync("Level3");

    }

    public void LoadAllLevels()
    {
        SceneManager.LoadSceneAsync("Develop");

    }
    public void BackToMainMenu()
    {
        SceneManager.LoadSceneAsync("MainMenu");

    }

    public void Play()
    {
        SceneManager.LoadSceneAsync("Level Selection");

    }

    public void Leaderboard()
    {
        SceneManager.LoadSceneAsync("Leaderboard");

    }

}
