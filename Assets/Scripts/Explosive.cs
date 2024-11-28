using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Explosive : MonoBehaviour
{
    [SerializeField] private float Damage;
    public GameObject exp;
    public float expForce, radius;
    private IEnumerator coroutine;

    private void OnTriggerEnter(Collider other)
    {
        GameObject _exp = Instantiate(exp, transform.position, Quaternion.identity);
        Destroy(_exp,3);
        Invoke("knockback", 1);
        Destroy(gameObject,2.1f);
        if  (other.CompareTag("Broke"))
        {
            Debug.Log("boom");
              
                Destructable destructable = other.GetComponent<Destructable>();

                if (destructable != null)
                {
                    destructable.Health -= Damage;

                }

        }
    }
   

    private void knockback()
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
