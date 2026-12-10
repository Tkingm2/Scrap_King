using UnityEngine;

public class LookAtPlayer2 : MonoBehaviour
{
    
    public Transform player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update(Vector3 direction1)
    {
        direction1.y = 0f;

        Vector3 direction = player.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (player == null) return;

        transform.LookAt(player.transform, Vector3.up);
        // Create a target position that uses the object's own Y height
        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.rotation = Quaternion.Euler(0, transform.rotation.y, 0);
        transform.rotation *= Quaternion.Euler(Vector3.up * -90);
    }
}
