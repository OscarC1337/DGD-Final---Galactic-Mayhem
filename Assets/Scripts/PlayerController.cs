using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float movementSpeed = 3;
    public Rigidbody2D rb;
    public int maxHealth = 3;
    public int currentHealth;
    void Start()
    {
        
    }


    void Update()
    {
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.position += Vector3.left * movementSpeed * Time.deltaTime;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.position += Vector3.right * movementSpeed * Time.deltaTime;
        }

        if (Keyboard.current.upArrowKey.isPressed)
        {
            transform.position += Vector3.up * movementSpeed * Time.deltaTime;
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            transform.position += Vector3.down * movementSpeed * Time.deltaTime;
        }

        if (transform.position.x > 9.5f)
        {
            Vector3 pos = transform.position;
            pos.x = -9.5f;
            transform.position = pos;
        }
        else if (transform.position.x < -9.5f)
        {
            Vector3 pos = transform.position;
            pos.x = 9.5f;
            transform.position = pos;
        }

        if (transform.position.y > 5f)
        {
            Vector3 pos = transform.position;
            pos.y = -5f;
            transform.position = pos;
        }

        else if (transform.position.y < -5f)
        {
            Vector3 pos = transform.position;
            pos.y = 5f;
            transform.position = pos;
        }
    }
}
