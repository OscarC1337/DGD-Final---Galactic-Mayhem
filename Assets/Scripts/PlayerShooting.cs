using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{

    public GameObject missilePrefab;
    public Transform firingPoint; 
    public AudioSource audioSource;
    public AudioClip laserSound;

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        
        if (audioSource != null && laserSound != null)
        {
            audioSource.PlayOneShot(laserSound);
        }
        if (missilePrefab != null && firingPoint != null)
        {
           Instantiate(missilePrefab, firingPoint.position, firingPoint.rotation);
        }
    }
}