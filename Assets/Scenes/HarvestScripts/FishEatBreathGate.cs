using UnityEngine;

public class FishBreathEatGate : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BreathInput breathInput;          // BreathInput بتاعك
    [SerializeField] private FishplayerMovement movement;      // عشان نوقف حركة السمكة الكبيرة أثناء التحدي
    [SerializeField] private BreathingTimer breathingTimer;
    [SerializeField] private AudioSource fishes;

    [Header("Breath Rules")]
    [SerializeField] private float inhaleDuration = 3.0f;      // شهيق ثابت بالمايك
    [SerializeField] private float exhaleDuration = 6.0f;      // زفير ثابت بالمايك
    [SerializeField] private float failResetDelay = 0.4f;      // سماحية قبل ما نصفر لو الإشارة وقعت

    [Header("Debug")]
    [SerializeField] private bool debugLogs = true;
    [SerializeField] private int logEveryNFrames = 20;         // لوج دوري أثناء المرحلة

    private GameObject _currentTarget;
    private float _inhaleTimer;
    private float _holdTimer;
    private float _exhaleTimer;
    private float _failTimer;

    private enum State { Idle, Inhale, Exhale, Completed }
    private State _state = State.Idle;

    private void Awake()
    {
        if (movement == null) movement = GetComponent<FishplayerMovement>();
    }

    private void Update()
    {
        if (_state == State.Idle || _currentTarget == null) return;

        // لوج دوري بسيط
        if (debugLogs && Time.frameCount % logEveryNFrames == 0)
        {
            Debug.Log(
                $"[FishBreath] State={_state} | " +
                $"Inhale={_inhaleTimer:F2}/{inhaleDuration:F2} | " +
                $"Exhale={_exhaleTimer:F2}/{exhaleDuration:F2} | " +
                $"MicState={(breathInput != null ? breathInput.DebugState : "NULL")}"
            );
        }

        switch (_state)
        {
            case State.Inhale: UpdateInhale(); break;
            case State.Exhale: UpdateExhale(); break;
            case State.Completed: EatCurrentFish(); break;
        }
    }

    private void EnterState(State newState)
    {
        _state = newState;

        if (!debugLogs) return;

        switch (_state)
        {
            case State.Inhale:
                Debug.Log("[FishBreath] ENTER INHALE (mic)");
                break;
            case State.Exhale:
                Debug.Log("[FishBreath] ENTER EXHALE (mic)");
                break;
            case State.Completed:
                Debug.Log("[FishBreath] ENTER COMPLETED -> EAT");
                break;
        }
    }

    private void UpdateInhale()
    {
        if (breathInput != null && breathInput.IsInhaling)
        {
            _inhaleTimer += Time.deltaTime;
            _failTimer = 0f;
        }
        else
        {
            _failTimer += Time.deltaTime;
            if (_failTimer >= failResetDelay)
            {
                _inhaleTimer = 0f;
                _failTimer = 0f;
            }
        }

        if (_inhaleTimer >= inhaleDuration)
        {
            _holdTimer = 0f;
            _failTimer = 0f;
            EnterState(State.Exhale);
        }
    }

    private void UpdateExhale()
    {
        if (breathInput != null && breathInput.IsExhaling)
        {
            _exhaleTimer += Time.deltaTime;
            _failTimer = 0f;
        }
        else
        {
            _failTimer += Time.deltaTime;
            if (_failTimer >= failResetDelay)
            {
                _exhaleTimer = 0f;
                _failTimer = 0f;
            }
        }

        if (_exhaleTimer >= exhaleDuration)
        {
            EnterState(State.Completed);
        }
    }

    private void EatCurrentFish()
    {
        if (_currentTarget != null)
        {
            if (debugLogs) Debug.Log("[FishBreath] FISH EATEN ✅");

            Destroy(_currentTarget);

            if (breathingTimer != null) breathingTimer.EatFish();
            if (fishes != null) fishes.Play();
        }

        // رجّع الحركة
        if (movement != null) movement.SetCanMove(true);

        // Reset
        _currentTarget = null;
        _inhaleTimer = 0f;
        _holdTimer = 0f;
        _exhaleTimer = 0f;
        _failTimer = 0f;
        _state = State.Idle;
    }

    private void StartChallenge(GameObject target)
    {
        _currentTarget = target;

        _inhaleTimer = 0f;
        _holdTimer = 0f;
        _exhaleTimer = 0f;
        _failTimer = 0f;

        if (movement != null) movement.SetCanMove(false);

        if (debugLogs)
            Debug.Log($"[FishBreath] START CHALLENGE with target: {target.name}");

        EnterState(State.Inhale);
    }

    private void CancelChallenge(string reason)
    {
        if (debugLogs)
            Debug.Log($"[FishBreath] CANCEL CHALLENGE: {reason}");

        _currentTarget = null;
        _inhaleTimer = 0f;
        _holdTimer = 0f;
        _exhaleTimer = 0f;
        _failTimer = 0f;
        _state = State.Idle;

        if (movement != null) movement.SetCanMove(true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("target")) return;

        if (debugLogs)
            Debug.Log($"[FishBreath] OnTriggerEnter2D with: {other.name}");

        if (_state == State.Idle)
            StartChallenge(other.gameObject);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (_currentTarget == null) return;

        if (other.gameObject == _currentTarget)
            CancelChallenge("Player moved away from target fish");
    }
}
