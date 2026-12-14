
using TMPro;
using UnityEngine;

public class RunName : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;

    public void StartRun()
    {
        if (!LootLockerManager.Instance.sessionStarted)
            return;

        string playerName = nameInput.text;

        bool validName = LootLockerManager.Instance.SetRunName(playerName);

        if (validName)
        {
            SceneManagerScript.Instance.LoadScene("Level1");
        }
    }
}
