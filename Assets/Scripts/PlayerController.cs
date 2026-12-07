using UnityEngine;
using UnityEngine.InputSystem;




public class PlayerController : MonoBehaviour
{

    public float movementSpeed = 8;
    public Rigidbody2D rb;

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
    }
}