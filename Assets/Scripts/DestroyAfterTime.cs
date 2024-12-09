using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
   

    private void Update()
    {
        Destroy(gameObject,10f);
        Invoke("POP", 9.5f);
    }

    private void POP()
    {
        Debug.Log(gameObject.name + " popped");
        SoundManager.Playsound(SoundType.POP,0.5f);
    }
}
