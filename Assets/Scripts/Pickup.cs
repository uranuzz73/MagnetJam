using UnityEngine;

public class Pickup : MonoBehaviour
{
    public GameObject player;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == player)
        {
            player.GetComponent<PlayerMovement>().EnableMagnet();
            this.gameObject.SetActive(false);
        }
    }
}
