using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Player : MonoBehaviour
{
    [Header("Side Movement")]
    public float xLimit = 4f;
    public float tiltSensitivity = 3.5f;
    public float maxTiltInput = 0.7f;

    [Header("Side Speed Scaling")]
    public float startSideSpeed = 4f;
    public float sideSpeedIncreasePerSecond = 0.3f;
    public float maxSideSpeed = 8f;

    [Header("Forward Movement")]
    public float startForwardSpeed = 10f;
    public float forwardSpeedIncreasePerSecond = 0.5f;
    public float maxForwardSpeed = 25f;

    [Header("Button Hold Acceleration")]
    public float holdSpeedIncrease = 8f;
    public float maxHoldMoveSpeed = 10f;

    [Header("UI")]
    public TextMeshProUGUI liveScoreText;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip gameOverClip;

    public InputAction moveAction;   // keyboard / gamepad

    private bool isGameOver = false;
    private bool isMovingLeft = false;
    private bool isMovingRight = false;

    private float holdMoveSpeed = 0f;
    private float currentForwardSpeed;
    private float currentSideSpeed;
    private float startZ;

    void OnEnable()
    {
        if (moveAction != null)
            moveAction.Enable();
    }

    void OnDisable()
    {
        if (moveAction != null)
            moveAction.Disable();
    }

    void Start()
    {
        startZ = transform.position.z;
        currentForwardSpeed = startForwardSpeed;
        currentSideSpeed = startSideSpeed;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isGameOver)
            return;

        float moveInput = 0f;

        // ---------- TILT INPUT ----------
        float tiltX = Input.acceleration.x;
        tiltX = Mathf.Clamp(tiltX, -maxTiltInput, maxTiltInput);
        moveInput += tiltX * tiltSensitivity;

        // ---------- BUTTON HOLD ----------
        if (isMovingLeft)
        {
            holdMoveSpeed += holdSpeedIncrease * Time.deltaTime;
            holdMoveSpeed = Mathf.Min(holdMoveSpeed, maxHoldMoveSpeed);
            moveInput -= holdMoveSpeed;
        }
        else if (isMovingRight)
        {
            holdMoveSpeed += holdSpeedIncrease * Time.deltaTime;
            holdMoveSpeed = Mathf.Min(holdMoveSpeed, maxHoldMoveSpeed);
            moveInput += holdMoveSpeed;
        }
        else
        {
            holdMoveSpeed = 0f;
        }

#if UNITY_EDITOR
        // ---------- KEYBOARD ----------
        if (moveAction != null)
        {
            Vector2 input = moveAction.ReadValue<Vector2>();
            moveInput += input.x;
        }
#endif

        // ---------- SPEED INCREASE ----------
        currentForwardSpeed = Mathf.Min(
            currentForwardSpeed + forwardSpeedIncreasePerSecond * Time.deltaTime,
            maxForwardSpeed);

        currentSideSpeed = Mathf.Min(
            currentSideSpeed + sideSpeedIncreasePerSecond * Time.deltaTime,
            maxSideSpeed);

        // ---------- MOVEMENT ----------
        Vector3 position = transform.position;

        position.x += moveInput * currentSideSpeed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -xLimit, xLimit);

        position.z += currentForwardSpeed * Time.deltaTime;
        transform.position = position;

        // ---------- SCORE ----------
        if (liveScoreText != null)
        {
            float score = transform.position.z - startZ;
            liveScoreText.text = "Score: " + Mathf.FloorToInt(score);
        }
    }

    // ---------- MOBILE BUTTON EVENTS ----------
    public void StartMoveLeft()
    {
        isMovingLeft = true;
        isMovingRight = false;
        holdMoveSpeed = 0f;
    }

    public void StopMoveLeft()
    {
        isMovingLeft = false;
        holdMoveSpeed = 0f;
    }

    public void StartMoveRight()
    {
        isMovingRight = true;
        isMovingLeft = false;
        holdMoveSpeed = 0f;
    }

    public void StopMoveRight()
    {
        isMovingRight = false;
        holdMoveSpeed = 0f;
    }

    // ---------- COLLISION ----------
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (audioSource != null && gameOverClip != null)
                audioSource.PlayOneShot(gameOverClip);

            isGameOver = true;

            float score = transform.position.z - startZ;
            GameManager gm = FindFirstObjectByType<GameManager>();

            if (gm != null)
            {
                gm.ShowScore(score);
                gm.GameOver();
            }
        }
    }
}
