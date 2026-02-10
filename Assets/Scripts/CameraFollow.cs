using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;

    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 newPos = player.transform.position;
            newPos.z = transform.position.z; 
            transform.position = newPos;
        }
    }
}
