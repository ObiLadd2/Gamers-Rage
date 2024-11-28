using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PickUp : Interactable
{
    public GameObject sword;
    public Animator animator;
    protected override void Interact()
    {
        Debug.Log("interacted with "  + gameObject.name);
        SoundManager.Playsound(SoundType.SwordEquip);
        Destroy(gameObject);
        sword.SetActive(true);
        animator.SetBool("HasWeapon",true);
       


    }
}
