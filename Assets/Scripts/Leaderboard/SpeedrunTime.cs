
using System;
using UnityEngine;

public class SpeedrunTime : MonoBehaviour
{
    public static SpeedrunTime Instance;
    public event Action<float> OnTimeUpdated;

    private float startTime;
    private bool isRunning = false;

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

    private void Update()
    {
        if (isRunning)
        {
            float currentTime = Time.time - startTime;
            OnTimeUpdated?.Invoke(currentTime);
        }
    }

    public void StartRun()
    {
        if (isRunning)
            return;

        startTime = Time.time;
        isRunning = true;

        OnTimeUpdated?.Invoke(0f);
    }
    public void CompleteRun()
    {
        if (!isRunning)
            return;

        float completionTime = Time.time - startTime;

        isRunning = false;

        LeaderboardManager.Instance.SubmitTime(completionTime);
    }

    public void ResetTimer()
    {
        isRunning = false;

        OnTimeUpdated?.Invoke(0f);
    }
}