using UnityEngine;

public class LookAtY : MonoBehaviour
{
    public Transform player;
    public float rotationSpeed = 5f;

    void Update()
    {
        if (player == null) return;

        // Find the direction to the player
        Vector3 direction = player.position - transform.position;

        // Prevent rotation on the X and Z axes
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            // Calculate the target rotation
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            // Smoothly rotate only around the Y-axis
            transform.rotation = Quaternion.Slerp(
                transform.rotation * Quaternion.Euler(Vector3.up * -90),
                targetRotation * Quaternion.Euler(Vector3.up * -90),
                rotationSpeed * Time.deltaTime
            );
        }
    }
}