using UnityEngine;
using UnityEngine.InputSystem;

public class Magnet : MonoBehaviour
{
    public float force = 10f;
    public float range = 5f;
    public float maxVelocity = 8f;
    public float frontAngle = 30f;
    public float deceleration = 20f;
    public float playerPullForce = 200f;

    private Transform player;
    private Rigidbody2D playerRb;
    private PlayerMovement playerMovement;
    private bool isUsingMagnetBlock = false;

    private void Awake()
    {
        player = transform.parent;
        playerRb = player.GetComponent<Rigidbody2D>();
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        bool attracting = Mouse.current.leftButton.isPressed;
        bool repelling = Mouse.current.rightButton.isPressed;
        var affected = new System.Collections.Generic.HashSet<Rigidbody2D>();

        bool wasPullingBlock = isUsingMagnetBlock;
        isUsingMagnetBlock = false;

        if (attracting)
            AttractMetalics(affected);
        if (repelling)
            RepelMetalics(affected);

        // Gestionar colisiones con paredes magnéticas y movimiento del jugador
        if (isUsingMagnetBlock && !wasPullingBlock)
        {
            EnablePhaseThrough(true);
            playerMovement.canMove = false;
        }
        else if (!isUsingMagnetBlock && wasPullingBlock)
        {
            EnablePhaseThrough(false);
            playerMovement.canMove = true;
        }

        Collider2D[] allMetalics = Physics2D.OverlapCircleAll(transform.position, 100f);
        foreach (var hit in allMetalics)
        {
            if (hit.CompareTag("Metalic"))
            {
                Rigidbody2D rb = hit.attachedRigidbody;
                if (rb != null && !affected.Contains(rb))
                {
                    if (rb.linearVelocity.magnitude > 0.01f)
                    {
                        Vector2 decel = -rb.linearVelocity.normalized * deceleration * Time.deltaTime;
                        if (decel.magnitude > rb.linearVelocity.magnitude)
                            rb.linearVelocity = Vector2.zero;
                        else
                            rb.linearVelocity += decel;
                    }
                }
            }
        }
    }

    bool IsInFront(Vector2 targetPosition)
    {
        Vector2 toTarget = (targetPosition - (Vector2)transform.position).normalized;
        Vector2 forward = transform.up;
        float dot = Vector2.Dot(forward, toTarget);
        float minDot = Mathf.Cos(frontAngle * Mathf.Deg2Rad * 0.5f);
        return dot > minDot;
    }

    void AttractMetalics(System.Collections.Generic.HashSet<Rigidbody2D> affected)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        foreach (var hit in hits)
        {
            if (IsInFront(hit.transform.position))
            {
                if (hit.CompareTag("MagnetBlock"))
                {
                    isUsingMagnetBlock = true;
                    Vector2 direction = (hit.transform.position - transform.position).normalized;
                    playerRb.AddForce(direction * playerPullForce, ForceMode2D.Force);
                }
                else if (hit.CompareTag("Metalic"))
                {
                    Rigidbody2D rb = hit.attachedRigidbody;
                    if (rb != null)
                    {
                        Vector2 direction = (transform.position - hit.transform.position).normalized;
                        rb.AddForce(direction * force, ForceMode2D.Impulse);
                        if (rb.linearVelocity.magnitude > maxVelocity)
                            rb.linearVelocity = rb.linearVelocity.normalized * maxVelocity;
                        if (Vector2.Distance(transform.position, hit.transform.position) < 0.5f)
                            rb.linearVelocity = Vector2.zero;
                        affected.Add(rb);
                    }
                }
            }
        }
    }

    void RepelMetalics(System.Collections.Generic.HashSet<Rigidbody2D> affected)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        foreach (var hit in hits)
        {
            if (IsInFront(hit.transform.position))
            {
                if (hit.CompareTag("MagnetBlock"))
                {
                    isUsingMagnetBlock = true;
                    Vector2 direction = (transform.position - hit.transform.position).normalized;
                    playerRb.AddForce(direction * playerPullForce, ForceMode2D.Force);
                }
                else if (hit.CompareTag("Metalic"))
                {
                    Rigidbody2D rb = hit.attachedRigidbody;
                    if (rb != null)
                    {
                        Vector2 direction = (hit.transform.position - transform.position).normalized;
                        rb.AddForce(direction * force, ForceMode2D.Impulse);
                        if (rb.linearVelocity.magnitude > maxVelocity)
                            rb.linearVelocity = rb.linearVelocity.normalized * maxVelocity;
                        affected.Add(rb);
                    }
                }
            }
        }
    }

    private void EnablePhaseThrough(bool enable)
    {
        GameObject[] magneticWalls = GameObject.FindGameObjectsWithTag("MagneticWall");
        Collider2D[] playerColliders = player.GetComponentsInChildren<Collider2D>();

        foreach (GameObject wall in magneticWalls)
        {
            Collider2D wallCollider = wall.GetComponent<Collider2D>();
            if (wallCollider != null)
            {
                foreach (Collider2D playerCol in playerColliders)
                {
                    Physics2D.IgnoreCollision(playerCol, wallCollider, enable);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
        Vector3 forward = transform.up;
        float halfAngle = frontAngle * 0.5f;
        Quaternion leftRot = Quaternion.Euler(0, 0, -halfAngle);
        Quaternion rightRot = Quaternion.Euler(0, 0, halfAngle);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + leftRot * forward * range);
        Gizmos.DrawLine(transform.position, transform.position + rightRot * forward * range);
    }
}
