using UnityEngine;

public class Win : MonoBehaviour
{
    public float attractionRange = 5f;
    public float attractionForce = 10f;

    private Transform player;
    private Rigidbody2D playerRb;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerRb = playerObj.GetComponent<Rigidbody2D>();
        }
    }

    private void FixedUpdate()
    {
        if (player == null || playerRb == null)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attractionRange)
        {
            Vector2 direction = (transform.position - player.position).normalized;
            
            playerRb.AddForce(direction * attractionForce, ForceMode2D.Force);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attractionRange);
    }
}
