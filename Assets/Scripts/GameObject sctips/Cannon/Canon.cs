using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Canon : Interactable
{
    // Start is called before the first frame update
    public GameObject Gunpowder;
  
    
    protected override void Interact()
    {
        Debug.Log("interacted with " + gameObject.name);
        
        Destroy(gameObject,2f);
        Gunpowder.SetActive(true);
        SoundManager.Playsound(SoundType.fuse,0.5f);
    }
}
