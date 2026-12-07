using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    
    public int maxHealth = 3;
    public int currentHealth;

    public void Start()
    {
        currentHealth = maxHealth;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        
        gameObject.SetActive(false); 
    }
}