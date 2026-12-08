using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
public class EnemyFollow : MonoBehaviour
{
    private NavMeshAgent ai;
    public float moveSpeed = 5f;
    public float stopDistance = 2f;
    public float rotationSpeed = 10f;

    private Transform player;
    private Rigidbody rb;

    void Start()
    {
        ai = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;
        rb.useGravity = true;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }
    private void Update()
    {
        if (ai != null && player != null)
        {

            ai.SetDestination(player.position);
        }
    }
    /* void FixedUpdate()
     {
         if (player == null)
             return;

         Vector3 direction = player.position - transform.position;
         direction.y = 0f;

         if (direction.magnitude > stopDistance)
         {
             direction.Normalize();

             Vector3 velocity = rb.linearVelocity;

             rb.linearVelocity = new Vector3(
                 direction.x * moveSpeed,
                 velocity.y,
                 direction.z * moveSpeed
             );

             Quaternion targetRotation = Quaternion.LookRotation(direction);

             rb.MoveRotation(Quaternion.Slerp(
                 rb.rotation,
                 targetRotation,
                 rotationSpeed * Time.fixedDeltaTime
             ));
         }
     }*/
}
