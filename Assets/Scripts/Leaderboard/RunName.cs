
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RunNameUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Button continueButton;

    public void StartRun()
    {
        if (string.IsNullOrWhiteSpace(nameInput.text))
            return;

        StartCoroutine(WaitForLogin());
    }

    private IEnumerator WaitForLogin()
    {
        continueButton.interactable = false;

        float waitTime = 10f;

        while (LootLockerManager.Instance != null &&
               !LootLockerManager.Instance.sessionStarted &&
               waitTime > 0)
        {
            waitTime -= Time.deltaTime;
            yield return null;
        }

        if (LootLockerManager.Instance == null)
        {
            continueButton.interactable = true;
            yield break;
        }

        if (!LootLockerManager.Instance.sessionStarted)
        {
            continueButton.interactable = true;
            yield break;
        }

        if (!LootLockerManager.Instance.SetRunName(nameInput.text))
        {
            continueButton.interactable = true;
            yield break;
        }
        SpeedrunTime.Instance.StartRun();
        SceneManager.LoadScene("Level1");
    }
}
