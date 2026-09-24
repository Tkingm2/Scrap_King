using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public float jump = 5f;
    public InputAction moveAction;

    public InputAction jumpAction;

    private Rigidbody rb;
    private Vector3 moveInput;

    private bool jumpInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        moveAction.Enable();

        jumpAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        jumpInput = jumpAction.IsPressed();
        
        if (jumpInput)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jump);
            jumpInput = false;
        }
        moveInput = moveAction.ReadValue<Vector3>();
    }

    private void FixedUpdate()
    {
        float horizontalInput = moveInput.x;
        float verticalInput = moveInput.y;

        Vector3 moveDirection = transform.forward * verticalInput + transform.right * horizontalInput; //new Vector3(horizontalInput, 0f, verticalInput);

        rb.AddForce(moveDirection * speed);
    }
}
