using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public bool canMove = true;
    
    InputAction moveAction;
    Rigidbody2D rb;
    public GameObject magnetObj;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    private void Start()
    {
        magnetObj.SetActive(false);
    }

    private void FixedUpdate()
    {
        if (canMove)
        {
            float movX = moveAction.ReadValue<Vector2>().x;
            float movY = moveAction.ReadValue<Vector2>().y;
            Vector2 movement = new Vector2(movX, movY);

            rb.linearVelocity = movement * speed;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

        }

        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        Vector2 direction = (mouseWorldPos - transform.position);

        if (direction.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rb.rotation = angle;
        }
    }

    public void EnableMagnet() 
    {
        magnetObj.SetActive(true);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Win"))
        {
            GameManager.Instance.Win();
        }
    }
}
