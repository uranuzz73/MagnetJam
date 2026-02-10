using UnityEngine;

public class Plate : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    public float darkenAmount = 0.9f; 
    public bool isActivated = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Metalic"))
        {
            isActivated = true;
            
            if (spriteRenderer != null)
                spriteRenderer.color = originalColor * darkenAmount;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Metalic"))
        {
            isActivated = false;
            
            if (spriteRenderer != null)
                spriteRenderer.color = originalColor;
        }
    }
}
