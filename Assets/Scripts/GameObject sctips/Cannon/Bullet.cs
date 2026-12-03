using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet: MonoBehaviour
{

    /// <summary>
    /// this script is attached to the cannonball prefab and handles the collision 
    /// with destructable objects. When the cannonball collides with a destructable object, 
    /// it will deal damage to the object and instantiate an explosion effect. The explosion effect will also apply a knockback force to nearby rigidbodies.
    /// Note: the cannonball prefab is also used in the gun script, so the cannonball can be shot from both the cannon and the gun.
    /// </summary>

  //  public Gun gun; // try to find a different way to reference this later on, maybe through the player script or the gun script itself. This is just a temporary solution for now.

    [SerializeField] private float Damage;
   
    private Rigidbody rb;
   public Transform firePoint;

    public GameObject exp;
    public float expForce, radius;
    private IEnumerator coroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, 5f); // destroy the cannonball after 5 seconds to prevent it from existing indefinitely in the scene.
        firePoint = GameObject.FindAnyObjectByType<Gun>().firePoint;// this is a temporary solution to get the fire point of the gun. I will find a better way to do this later on.
    }

    private void Start()
    {
        
        rb = GetComponent<Rigidbody>();
       
       if (firePoint == null)
        {
            Debug.LogWarning("Fire point reference for cannonball is missing.");
        }

       if (rb == null)
        {
            Debug.LogWarning("Rigidbody reference for cannonball is missing.");
        }

         // upon instantiation of the cannonball, if it is shot from the gun, it will be given a force in the direction of the gun's fire point.
        
           gameObject.transform.localScale = new Vector3(20f, 20f, 20f);
            rb.AddForce(firePoint.forward * 2000f, ForceMode.Force);
        
    }
    private void OnTriggerEnter(Collider other)
    {
       
        Destroy(gameObject);
        if  (other.gameObject.TryGetComponent<Destructable>(out Destructable destructable))
        {
            GameObject _exp = Instantiate(exp, transform.position, Quaternion.identity);
            Invoke("BulletKnockBack", 1f);
            Debug.Log("boom"); //confirmation
            Destroy(_exp, 2f);
            
            // do damage to the Destructable object else nothing happens.
              
                if (destructable != null)
                {
                    destructable.Health -= Damage;

                } 

        }
    }
   

    private void BulletKnockBack()
    {
      
         Collider[] colliders = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider nearby in colliders)
        {
            Rigidbody rb = nearby.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddExplosionForce(expForce, transform.position, radius);

            }

        }
    }
}
