using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    private Player player;
    public GameObject bulletPrefab;

    public Transform firePoint;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponentInParent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        if (bulletPrefab != null && player != null)
        {
            if (Input.GetKeyDown(player.attack))
            {
                Shoot();
            }


        }
        else
        {
            Debug.LogWarning("Bullet prefab or player reference is missing.");

        }

    }
    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        
    }
}
    
