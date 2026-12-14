
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject endScreen;
    [SerializeField] private Button endButton;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private TMP_Text winText;

    private bool playerWon;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        endScreen.SetActive(false);
    }

    public void WinGame()
    {
        playerWon = true;

        endScreen.SetActive(true);
        winText.text = "You win!";
        buttonText.text = "Continue";
    }

    public void LoseGame()
    {
        playerWon = false;

        endScreen.SetActive(true);
        winText.text = "You lose!";
        buttonText.text = "Retry";
    }

    public void EndButtonPressed()
    {
        if (playerWon)
        {
            SceneManagerScript.Instance.LoadNextLevel();
        }
        else
        {
            SceneManagerScript.Instance.RetryLevel();
        }
    }
}
