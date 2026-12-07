using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{

    public GameObject missilePrefab;
    public Transform firingPoint;   

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (missilePrefab != null && firingPoint != null)
        {
            Instantiate(missilePrefab, firingPoint.position, firingPoint.rotation);
        }
    }
}