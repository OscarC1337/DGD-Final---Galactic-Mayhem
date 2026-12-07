using UnityEngine;

public class EnemyDMG : MonoBehaviour
{
    
    public void OnTriggerEnter2D(Collider2D collision)
    {
        
        PlayerHealth player = collision.GetComponent<PlayerHealth>();
        
        if (player != null)
        {
            player.TakeDamage(1);
        }
    }
}