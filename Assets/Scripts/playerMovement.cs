using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MarioMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float acceleration = 20f;
    public float airControl = 5f;
    public float jumpForce = 8f;
    public float gravity = 25f;
    public float rotationSpeed;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool isGrounded;

    private float xLookInput;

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
        Debug.Log("Mouse Look :" + xLookInput);
        RoatatePlayer();

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        moveDirection = (forward * vertical + right * horizontal).normalized;

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.y = jumpForce;
            rb.linearVelocity = velocity;
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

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

        velocity.y -= gravity * Time.fixedDeltaTime;

        rb.linearVelocity = velocity;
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
    private void RoatatePlayer()
    {
    transform.Rotate(Vector3.up, xLookInput * rotationSpeed * Time.deltaTime);
    }
}
