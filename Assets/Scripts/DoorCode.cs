using UnityEngine;
using System.Collections;

public class DoorCode : MonoBehaviour
{
    public GameObject[] plates;
    public bool[] requiredStates; 
    
    private Plate[] plateScripts;
    private bool doorOpened = false;

    private void Start()
    {
        if (plates.Length != requiredStates.Length)
        {
            Debug.LogError("El número de placas no coincide con el número de estados requeridos");
            enabled = false;
            return;
        }

        plateScripts = new Plate[plates.Length];
        for (int i = 0; i < plates.Length; i++)
        {
            plateScripts[i] = plates[i].GetComponent<Plate>();
            if (plateScripts[i] == null)
            {
                Debug.LogError($"La placa en el índice {i} no tiene el componente Plate");
                enabled = false;
                return;
            }
        }

        doorOpened = false;
    }

    private void Update()
    {
        if (doorOpened)
            return;

        bool allConditionsMet = true;
        for (int i = 0; i < plateScripts.Length; i++)
        {
            if (plateScripts[i].isActivated != requiredStates[i])
            {
                allConditionsMet = false;
                break;
            }
        }

        if (allConditionsMet)
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        doorOpened = true;
        
        // Hacer la puerta invisible e intransitable
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.enabled = false;
        
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;
        
        // Desactivar el script
        enabled = false;
    }
}
