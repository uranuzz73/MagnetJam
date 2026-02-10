using UnityEngine;
using UnityEngine.InputSystem;

public class Sword : MonoBehaviour
{
    public Transform player;
    public float attachDistance = 1f; 
    public float orbitRadius = 1.5f; 
    public float rotationSpeed = 10f; 

    private Rigidbody2D rb;
    private bool isAttached = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        Collider2D[] swordColliders = GetComponentsInChildren<Collider2D>();
        Collider2D[] playerColliders = player.GetComponentsInChildren<Collider2D>();
        
        foreach (Collider2D swordCol in swordColliders)
        {
            foreach (Collider2D playerCol in playerColliders)
            {
                Physics2D.IgnoreCollision(swordCol, playerCol, true);
            }
        }
    }

    private void Update()
    {
        bool attracting = Mouse.current.leftButton.isPressed;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (attracting && distanceToPlayer <= attachDistance)
        {
            if (!isAttached)
            {
                AttachToPlayer();
            }
            FollowPlayerMouse();
        }
        else
        {
            if (isAttached)
            {
                Detach();
            }
        }
    }

    private void AttachToPlayer()
    {
        isAttached = true;
        
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void FollowPlayerMouse()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        
        Vector2 direction = (mouseWorldPos - player.position).normalized;

        // Mantener siempre la misma distancia fija (orbitRadius)
        Vector2 targetPosition = (Vector2)player.position + direction * orbitRadius;
        transform.position = targetPosition;

        if (direction.sqrMagnitude > 0.01f)
        {
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 180f;
            
            float currentAngle = transform.eulerAngles.z;
            float smoothAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, 0, smoothAngle);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
        }
    }

    public void Detach()
    {
        isAttached = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}
