using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyController : MonoBehaviour
{
    public GameObject Enemy;
    public Rigidbody2D rb;
    public float Speed = 2f;
    Vector2 vel = new Vector2(0, 0);
    public Transform player; 
    public float pathingSpeed = 3f;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (player != null)
        {
            // Calculate a step toward the player and update position
            transform.position = Vector2.MoveTowards(transform.position, player.position, pathingSpeed * Time.deltaTime);
        }  
    }
}

 

