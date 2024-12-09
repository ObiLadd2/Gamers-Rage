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
     //exp.SetActive(true); //spawns in the explosion vfx
      Destroy(gameObject,2.1f); 
      
        Invoke("knockback", 2);
        Debug.Log("boom");
        Invoke("BOOMSFX", 2);
       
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
    private void BOOMSFX()
    {
        SoundManager.Playsound(SoundType.explode); 
    }
}
