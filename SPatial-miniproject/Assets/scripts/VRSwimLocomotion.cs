using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class VRZeroG_Swim : MonoBehaviour
{
    [Header("References")]
    public Transform leftHand;
    public Transform rightHand;

    [Header("Movement")]
    public float strokePower = 4f;
    public float maxSpeed = 6f;
    public float drag = 0.98f;

    [Header("Gesture Settings")]
    public float minHandDistance = 0.25f;
    public float strokeCooldown = 0.5f;

    private CharacterController controller;
    private Vector3 velocity;

    private enum State { Idle, Open }
    private State state = State.Idle;

    private float lastStrokeTime;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        DetectStroke();
        ApplyMovement();
    }

    // =========================
    // 🧠 ZERO-G STROKE DETECTION
    // =========================
    void DetectStroke()
    {
        if (Time.time - lastStrokeTime < strokeCooldown)
            return;

        Vector3 handVector = rightHand.position - leftHand.position;

        float distance = handVector.magnitude;

        // STEP 1: hands open
        if (distance > minHandDistance)
        {
            state = State.Open;
        }

        // STEP 2: hands come together = stroke event
        if (state == State.Open && distance < minHandDistance * 0.6f)
        {
            TriggerStroke(handVector);

            state = State.Idle;
            lastStrokeTime = Time.time;
        }
    }

    // =========================
    // 🚀 CORE ZERO-G MOVEMENT
    // =========================
    void TriggerStroke(Vector3 handVector)
    {
        if (handVector.sqrMagnitude < 0.0001f)
            return;

        Vector3 direction = handVector.normalized;

        velocity += direction * strokePower;
    }

    // =========================
    // 🧲 PHYSICS-LIKE DRIFT (NO GRAVITY)
    // =========================
    void ApplyMovement()
    {
        velocity *= drag;
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        controller.Move(velocity * Time.deltaTime);
    }
}