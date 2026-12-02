using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyController : MonoBehaviour
{
    public GameObject Enemy;
    public Rigidbody2D rb;
    public Transform player; 
    public float pathingSpeed = 2f;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (player != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, pathingSpeed * Time.deltaTime);
        }  
    }
}

 

