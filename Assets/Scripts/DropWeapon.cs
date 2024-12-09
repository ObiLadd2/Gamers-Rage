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
        if (animator.GetBool("HasWeapon") && inputManager.onFoot.Drop.triggered)
        {
            EquipedSword.SetActive(false);
            NonEquipedWeapon.SetActive(true);
            animator.SetBool("HasWeapon", false);
            NonEquipedWeapon.transform.position = EquipedSword.transform.position;
            swordUI.SetActive(false);
            HandUI.SetActive(true);

        }
    }
}
