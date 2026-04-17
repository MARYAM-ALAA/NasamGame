using UnityEngine;
using UnityEngine.UI;

public class BreathingTimerDualText : MonoBehaviour
{
    [Header("UI Texts")]
    public Text timerText; 
    public Text phaseText; 

    [Header("Phase Durations (seconds)")]
    public float inhaleDuration = 4f;
    public float holdDuration = 4f;
    public float exhaleDuration = 4f;

    [Header("Phase Labels")]
    public string inhaleLabel = "Inhale";
    public string holdLabel = "Hold";
    public string exhaleLabel = "Exhale";
    public string finishedLabel = "Done";

    private enum BreathPhase { Inhale, Hold, Exhale }
    private BreathPhase currentPhase = BreathPhase.Inhale;
    private float phaseElapsed = 0f;

    private void Update()
    {
        if (timerText == null || phaseText == null) return;

        phaseElapsed += Time.deltaTime;

        float currentDuration = GetCurrentPhaseDuration();

        if (phaseElapsed >= currentDuration)
        {
            phaseElapsed = 0f;
            AdvancePhase();
        }

        
        timerText.text = $"{Mathf.Max(0f, currentDuration - phaseElapsed):0.0}s";
        phaseText.text = GetCurrentPhaseLabel();
    }

    private void AdvancePhase()
    {
        switch (currentPhase)
        {
            case BreathPhase.Inhale: currentPhase = BreathPhase.Hold; break;
            case BreathPhase.Hold: currentPhase = BreathPhase.Exhale; break;
            case BreathPhase.Exhale: currentPhase = BreathPhase.Inhale; break;
        }
    }

    private float GetCurrentPhaseDuration()
    {
        switch (currentPhase)
        {
            case BreathPhase.Inhale: return inhaleDuration;
            case BreathPhase.Hold: return holdDuration;
            case BreathPhase.Exhale: return exhaleDuration;
            default: return 0f;
        }
    }

    private string GetCurrentPhaseLabel()
    {
        switch (currentPhase)
        {
            case BreathPhase.Inhale: return inhaleLabel;
            case BreathPhase.Hold: return holdLabel;
            case BreathPhase.Exhale: return exhaleLabel;
            default: return "";
        }
    }
}
