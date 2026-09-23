using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public InputAction moveAction;


    private Rigidbody playerRb;
    private Vector2 moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();

        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }
    private void FixedUpdate()
    {
        float horizontalInput = moveInput.x;
        float verticalInput = moveInput.y;

        Vector3 moveDirection = transform.forward * verticalInput + transform.right * horizontalInput; //new Vector3(horizontalInput, 0f, verticalInput);

        playerRb.AddForce(moveDirection * speed);
    }
}
