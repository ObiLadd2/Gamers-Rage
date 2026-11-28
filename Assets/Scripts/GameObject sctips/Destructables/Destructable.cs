using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class Destructable : MonoBehaviour
{
    public  GameObject broken;

    [SerializeField] private float startingHealth = 100f;
    public float health = 100f;

    

    private void Start()
    {
        health = startingHealth;
    }

    public float Health
    {
        get { return health; }
        set
        {
            health = value;
            if (health <= 0)
            {
                breakObject();
            }
        }
    }



    // When the destuctable object looses all its health the object is detroyed and a broken version of the object is instaciated.
    public void breakObject()
    {
        Destroy(gameObject);
        Instantiate(broken,transform.position,transform.rotation);
       // PointsManager.instance.AddPoints();
    }
}
