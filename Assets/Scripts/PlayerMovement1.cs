
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float acceleration = 20f;
    public float airControl = 5f;
    public float jumpForce = 8f;
    public float gravity = 25f;
    public float rotationSpeed = 150f;

    [Header("Roll / Dash")]
    public float dashSpeed = 18f;
    public float dashDuration = 0.35f;
    public float dashCooldown = 1f;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool isGrounded;

    private float xLookInput;

    private bool isDashing;
    private float dashTimer;
    private float dashCooldownTimer;
    private Vector3 dashDirection;

    public Transform cameraTransform;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.useGravity = false;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        xLookInput = Input.GetAxis("LookX");

        RotatePlayer();

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        moveDirection =
            (forward * vertical + right * horizontal).normalized;

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.y = jumpForce;
            rb.linearVelocity = velocity;

            isGrounded = false;
        }

        // Dash / Roll
        if (Input.GetKeyDown(KeyCode.LeftShift)
            && !isDashing
            && dashCooldownTimer <= 0)
        {
            StartDash();
        }

        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

        // Dash movement
        if (isDashing)
        {
            dashTimer -= Time.fixedDeltaTime;

            velocity.x = dashDirection.x * dashSpeed;
            velocity.z = dashDirection.z * dashSpeed;

            if (dashTimer <= 0)
            {
                isDashing = false;
            }
        }
        else
        {
            Vector3 targetVelocity = moveDirection * moveSpeed;

            float control = isGrounded ? acceleration : airControl;

            velocity.x = Mathf.MoveTowards(
                velocity.x,
                targetVelocity.x,
                control * Time.fixedDeltaTime
            );

            velocity.z = Mathf.MoveTowards(
                velocity.z,
                targetVelocity.z,
                control * Time.fixedDeltaTime
            );
        }

        // Custom gravity
        velocity.y -= gravity * Time.fixedDeltaTime;

        rb.linearVelocity = velocity;
    }

    void StartDash()
    {
        isDashing = true;

        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        // Dash in movement direction
        if (moveDirection.magnitude > 0.1f)
        {
            dashDirection = moveDirection;
        }
        else
        {
            dashDirection = transform.forward;
        }

        dashDirection.y = 0;
        dashDirection.Normalize();
    }

    void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

    private void RotatePlayer()
    {
        transform.Rotate(
            Vector3.up,
            xLookInput * rotationSpeed * Time.deltaTime
        );
    }
}