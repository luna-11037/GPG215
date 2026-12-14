using TMPro;
using UnityEngine;

public class SpeedrunTimerUI : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;

    private void OnEnable()
    {
        SpeedrunTime.Instance.OnTimeUpdated += UpdateTimer;
    }

    private void OnDisable()
    {
        SpeedrunTime.Instance.OnTimeUpdated -= UpdateTimer;
    }

    private void UpdateTimer(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        float seconds = time % 60f;

        timerText.text = minutes.ToString("00") + ":" +
                         seconds.ToString("00.000");
    }
}