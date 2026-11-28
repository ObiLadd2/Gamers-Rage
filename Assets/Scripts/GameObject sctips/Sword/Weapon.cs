using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject SparksVFX;
    public GameObject SparkPoint;
    public int _damage = 50;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<Destructable>(out Destructable destructable))
        {
            if (destructable.health > 0)
            {
                Sparks();
                destructable.health -= _damage;
            }

        }
    }
    private void Sparks()
    {
        Instantiate(SparksVFX, SparkPoint.transform.position, SparkPoint.transform.rotation);
    }
}
