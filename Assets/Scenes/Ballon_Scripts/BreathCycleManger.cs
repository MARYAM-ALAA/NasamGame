using UnityEngine;

public class BreathCycleManager : MonoBehaviour
{
    public enum Phase { None, Inhale, Hold, Exhale, Completed }

    [Header("Durations (seconds)")]
    [SerializeField] private float inhaleDuration = 4f;
    [SerializeField] private float holdDuration = 7f;
    [SerializeField] private float exhaleDuration = 8f;

    [Header("Input")]
    [SerializeField] private BreathInput breathInput;

    [Header("Prompt Audio (AudioSources)")]
    [SerializeField] private AudioSource inhalePromptSource;
    [SerializeField] private AudioSource holdPromptSource;
    [SerializeField] private AudioSource exhalePromptSource;

    public Phase CurrentPhase { get; private set; } = Phase.None;
    public float PhaseProgress01 { get; private set; }
    public bool CycleCompleted => CurrentPhase == Phase.Completed;
    public bool IsRunning { get; private set; }

    private float _timer;

    private void Start()
    {
        ResetCycle();
    }

    private void Update()
    {
        if (!IsRunning) return;
        if (CurrentPhase == Phase.Completed) return;

        switch (CurrentPhase)
        {
            case Phase.Inhale: UpdateInhale(); break;
            case Phase.Hold: UpdateHold(); break;
            case Phase.Exhale: UpdateExhale(); break;
        }
    }

    public void BeginCycle()
    {
        if (IsRunning) return;
        IsRunning = true;
        StartInhale();
    }

    public void ResetCycle()
    {
        IsRunning = false;
        CurrentPhase = Phase.None;
        _timer = 0f;
        PhaseProgress01 = 0f;

        StopPrompt(inhalePromptSource);
        StopPrompt(holdPromptSource);
        StopPrompt(exhalePromptSource);
    }

    private void StartInhale()
    {
        CurrentPhase = Phase.Inhale;
        _timer = 0f;
        PhaseProgress01 = 0f;
        PlayPrompt(inhalePromptSource);

        Debug.Log("[BreathCycle] START INHALE");
    }

    private void UpdateInhale()
    {
      
        if (breathInput != null && breathInput.IsInhaling)
            _timer += Time.deltaTime;
        else
            _timer = 0f;

        PhaseProgress01 = Mathf.Clamp01(_timer / inhaleDuration);

        if (_timer >= inhaleDuration)
            StartHold();
    }

    private void StartHold()
    {
        CurrentPhase = Phase.Hold;
        _timer = 0f;
        PhaseProgress01 = 0f;
        PlayPrompt(holdPromptSource);

        Debug.Log("[BreathCycle] START HOLD (TIMER ONLY)");
    }

    private void UpdateHold()
    {
        // ✅ Hold Timer فقط - NOT مرتبط بالمايك نهائيًا
        _timer += Time.deltaTime;
        PhaseProgress01 = Mathf.Clamp01(_timer / holdDuration);

        if (_timer >= holdDuration)
            StartExhale();
    }

    private void StartExhale()
    {
        CurrentPhase = Phase.Exhale;
        _timer = 0f;
        PhaseProgress01 = 0f;
        PlayPrompt(exhalePromptSource);

        Debug.Log("[BreathCycle] START EXHALE");
    }

    private void UpdateExhale()
    {
        
        if (breathInput != null && breathInput.IsExhaling)
            _timer += Time.deltaTime;
        else
            _timer = 0f;

        PhaseProgress01 = Mathf.Clamp01(_timer / exhaleDuration);

        if (_timer >= exhaleDuration)
        {
            CurrentPhase = Phase.Completed;
            Debug.Log("[BreathCycle] COMPLETED");
        }
    }

    private void PlayPrompt(AudioSource src)
    {
        if (src == null || src.clip == null) return;

        
        src.Stop();
        src.loop = false;
        src.playOnAwake = false;

        
        src.PlayOneShot(src.clip);
    }

    private void StopPrompt(AudioSource src)
    {
        if (src == null) return;
        if (src.isPlaying) src.Stop();
    }
}
