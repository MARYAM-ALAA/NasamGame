using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 7f;
    [SerializeField] private float verticalSpeed = 0f;

    [Header("Animator")]
    [SerializeField] private Animator animator;

    [Header("Balloon Settings")]
    [SerializeField] private Transform balloon;
    [SerializeField] private float normalBalloonSize = 0.6f;
    [SerializeField] private float targetBalloonSizeToFly = 2.2f;
    [SerializeField] private float balloonInflateRate = 0.6f;

    [Header("Breath Input")]
    [SerializeField] private BreathInput breathInput;
    [SerializeField] private BreathCycleManager breathCycle;

    [Header("Flying Settings")]
    [SerializeField] private Transform treeTarget;
    [SerializeField] private float flySpeed = 5f;
    [SerializeField] private float arriveDistance = 0.2f;

    [Header("State")]
    [SerializeField] private bool canStartBreathSequence = false;

    [Header("Apple Eat Sound")]
    [SerializeField] private AudioSource appleEatAudio;

    private Rigidbody2D rb;
    private Vector2 movement;

    private bool isFlying = false;
    private bool reachedTree = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();

        if (balloon != null)
            balloon.localScale = Vector3.one * normalBalloonSize;
    }

    private void Update()
    {
        bool shouldFreezeForBreath =
            canStartBreathSequence &&
            breathCycle != null &&
            breathCycle.IsRunning &&
            !breathCycle.CycleCompleted &&
            !isFlying;

        if (!isFlying && !shouldFreezeForBreath)
        {
            HandleMovementInput();
            HandleAnimationAndFlip();
        }
        else
        {
            movement = Vector2.zero;
            if (animator != null) animator.SetBool("isRunning", false);
        }

        HandleBreathInflation();

        if (isFlying)
            FlyToTreeTarget();
    }

    private void FixedUpdate()
    {
        if (!isFlying)
            rb.MovePosition(rb.position + movement);
    }

    private void HandleMovementInput()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        movement = new Vector2(inputX * speed, inputY * verticalSpeed) * Time.fixedDeltaTime;
    }

    private void HandleAnimationAndFlip()
    {
        if (animator != null)
            animator.SetBool("isRunning", movement.x != 0);

        if (movement.x != 0)
            transform.localScale = new Vector3(movement.x >= 0 ? 1 : -1, 1, 1);
    }

    private void HandleBreathInflation()
    {
        if (breathCycle == null || balloon == null || breathInput == null)
            return;

        if (!canStartBreathSequence) return;
        if (!breathCycle.IsRunning) return;
        if (breathCycle.CycleCompleted) return;
        if (isFlying) return;

        bool canInflateNow =
            breathCycle.CurrentPhase == BreathCycleManager.Phase.Exhale &&
            breathInput.IsExhaling;

        if (canInflateNow)
        {
            float newSize = balloon.localScale.x + balloonInflateRate * Time.deltaTime;
            balloon.localScale = Vector3.one * newSize;

            if (balloon.localScale.x >= targetBalloonSizeToFly)
                StartFlying();
        }
    }

    private void StartFlying()
    {
        if (isFlying) return;

        if (treeTarget == null)
        {
            Debug.LogWarning("treeTarget not set!");
            return;
        }

        isFlying = true;
        reachedTree = false;

        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
    }

    private void FlyToTreeTarget()
    {
        Vector3 next = Vector3.MoveTowards(transform.position, treeTarget.position, flySpeed * Time.deltaTime);
        transform.position = next;

        if (Vector3.Distance(transform.position, treeTarget.position) <= arriveDistance)
        {
            isFlying = false;
            reachedTree = true;

            rb.isKinematic = false;

            if (balloon != null)
                balloon.localScale = Vector3.one * normalBalloonSize;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("BreathZone"))
        {
            canStartBreathSequence = true;
        }

        if (other.CompareTag("target"))
        {
       
            if (appleEatAudio != null)
                appleEatAudio.Play();

            Destroy(other.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("BreathZone"))
        {
            canStartBreathSequence = false;

            if (breathCycle != null && !breathCycle.CycleCompleted)
                breathCycle.ResetCycle();

            if (balloon != null && !isFlying)
                balloon.localScale = Vector3.one * normalBalloonSize;
        }
    }

    private void StopFlyingAndReset()
    {
        isFlying = false;
        reachedTree = false;
        rb.isKinematic = false;

        if (balloon != null)
            balloon.localScale = Vector3.one * normalBalloonSize;
    }
}