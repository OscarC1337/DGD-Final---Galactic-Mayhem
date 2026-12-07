using UnityEngine;

public class Missile : MonoBehaviour
{
    
    public float speed = 10f;
    public float duration = 3f;
    public Rigidbody2D rb;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, duration);
        rb.linearVelocity = transform.right * speed;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);        
        }
    }
}