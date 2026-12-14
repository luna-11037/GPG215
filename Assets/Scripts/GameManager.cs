using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject endScreen;

    [SerializeField] private GameObject winButton;
    [SerializeField] private GameObject loseButton;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (endScreen != null)
        {
            endScreen.SetActive(false);
        }
    }

    public void WinGame()
    {
        endScreen.SetActive(true);
        loseButton.SetActive(false);
    }

    public void LoseGame()
    {
        endScreen.SetActive(true);
        winButton.SetActive(false);
    }
}