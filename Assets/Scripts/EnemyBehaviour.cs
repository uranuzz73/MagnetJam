using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 20f;
    public float chaseSpeed = 2f;

    private Rigidbody2D rb;
    private bool isChasingPlayer = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            isChasingPlayer = true;
        }
        else
        {
            isChasingPlayer = false;
        }
    }

    private void FixedUpdate()
    {
        if (isChasingPlayer)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            
            rb.linearVelocity = direction * chaseSpeed;
            
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rb.rotation = angle;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            GameManager.Instance.GameOver();

        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
