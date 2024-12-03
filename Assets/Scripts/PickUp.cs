using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PickUp : Interactable
{
    
    [SerializeField]  
    private GameObject sword;
    public Animator anim;

    protected override void Interact()
    {
        Debug.Log("interacted with "  + gameObject.name);
        SoundManager.Playsound(SoundType.SwordEquip);
        gameObject.SetActive(false);
        sword.SetActive(true);
        
        anim.SetBool("HasWeapon",true);
        
        


    }
    
}
