using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PickUp : Interactable
{
    
    [SerializeField]  
    private GameObject sword;
    public Animator anim;
    public GameObject swordUI;
    public GameObject HandUI;

    protected override void Interact()
    {
        Debug.Log("interacted with "  + gameObject.name);
        SoundManager.Playsound(SoundType.SwordEquip);
        gameObject.SetActive(false);
        sword.SetActive(true);
        
        anim.SetBool("HasWeapon",true);
        swordUI.SetActive(true);
        HandUI.SetActive(false);


    }
    
}
