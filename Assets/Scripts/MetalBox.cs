using UnityEngine;

public class MetalBox : MonoBehaviour
{
    private void Start()
    {
        GameObject[] magneticWalls = GameObject.FindGameObjectsWithTag("MagneticWall");
        Collider2D boxCollider = GetComponent<Collider2D>();

        foreach (GameObject wall in magneticWalls)
        {
            Collider2D wallCollider = wall.GetComponent<Collider2D>();
            if (wallCollider != null && boxCollider != null)
            {
                Physics2D.IgnoreCollision(boxCollider, wallCollider, true);
            }
        }
    }
}
