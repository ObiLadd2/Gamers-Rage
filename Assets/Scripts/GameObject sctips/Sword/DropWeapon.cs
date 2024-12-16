using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DropWeapon : MonoBehaviour
{
    public Animator animator;
    public GameObject NonEquipedWeapon;
    public GameObject EquipedSword;
    
    
    InputManager inputManager;

    public GameObject swordUI;
    public GameObject HandUI;

    private void Start()
    {
        animator = GetComponent<Animator>();
        inputManager = GetComponent<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetBool("HasWeapon") && inputManager.onFoot.Drop.triggered)// make player drop the sword
        {
            EquipedSword.SetActive(false);// calls on the sword to make it dissapear 
            NonEquipedWeapon.SetActive(true);// calls on the world sowrd to make it appear
            animator.SetBool("HasWeapon", false);// controlls the animator to prevent unwanted animation.
            NonEquipedWeapon.transform.position = EquipedSword.transform.position;// the world sword appears where the equipped sword dissapeared. 
            swordUI.SetActive(false);// lets player know they dont have sword
            HandUI.SetActive(true);// lets player know they are using thier hands

        }
    }
}
