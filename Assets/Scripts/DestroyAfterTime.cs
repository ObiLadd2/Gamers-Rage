using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
   

    private void Update()
    {
        Destroy(gameObject,10f);
    }
}
