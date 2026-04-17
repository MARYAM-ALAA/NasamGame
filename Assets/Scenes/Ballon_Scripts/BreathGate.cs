using UnityEngine;

public class BreathGate : MonoBehaviour
{
    [SerializeField] private BreathCycleManager breathCycle;
    [SerializeField] private Collider2D holeCollider;    
    [SerializeField] private Collider2D gateTrigger;     

    private bool opened = false;
    private bool cycleStarted = false;

    private void Update()
    {
        if (opened) return;

        if (breathCycle != null && breathCycle.CycleCompleted)
        {
            OpenGate();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (opened) return;
        if (!other.CompareTag("Player")) return;

       
        if (!cycleStarted && breathCycle != null)
        {
            cycleStarted = true;
            breathCycle.BeginCycle();
        }
    }

    private void OpenGate()
    {
        opened = true;

        if (holeCollider != null)
            holeCollider.enabled = false;

       
        if (gateTrigger != null)
            gateTrigger.enabled = false;
    }
}
