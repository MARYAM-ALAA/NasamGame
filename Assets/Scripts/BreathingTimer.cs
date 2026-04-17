using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class BreathingTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text messageText;

    public int totalFish = 5;
    public float inhaleTime = 3f;
    public float exhaleTime = 6f;

    private int fishEaten = 0;

    void Start()
    {
        StartCoroutine(BreathingLoop());
    }

    IEnumerator BreathingLoop()
    {
        while (fishEaten < totalFish)
        {
            // شهيق
            messageText.text = "Take a deep breath!";
            yield return StartCoroutine(CountDown(inhaleTime));

            // زفير
            messageText.text = "Release your breath!";
            yield return StartCoroutine(CountDown(exhaleTime));
        }

        WinGame();
    }

    IEnumerator CountDown(float duration)
    {
        float timeLeft = duration;
        while (timeLeft > 0)
        {
            timerText.text = Mathf.Ceil(timeLeft).ToString();
            timeLeft -= Time.deltaTime;
            yield return null;
        }
        timerText.text = "0";
    }

    public void EatFish()
    {
        fishEaten++;

        if (fishEaten >= totalFish)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        messageText.text = "Good Job!";
        timerText.text = "";

        SceneManager.LoadScene("WinScene");
    }
}
