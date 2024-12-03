using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CannonBall: MonoBehaviour
{
    [SerializeField] private float Damage;
    public GameObject exp;
    public float expForce, radius;
    private IEnumerator coroutine;

    private void OnTriggerEnter(Collider other)
    {
       
        Destroy(gameObject,2.1f);
        if  (other.CompareTag("Broke"))
        {
            GameObject _exp = Instantiate(exp, transform.position, Quaternion.identity);
            Invoke("CannonKnockBack", 1f);
            Debug.Log("boom"); //confirmation
            Destroy(_exp, 2f);
            
            // do damage to the Destructable object else nothing happens.
                Destructable destructable = other.GetComponent<Destructable>();
                if (destructable != null)
                {
                    destructable.Health -= Damage;

                } 

        }
    }
   

    private void CannonKnockBack()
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
