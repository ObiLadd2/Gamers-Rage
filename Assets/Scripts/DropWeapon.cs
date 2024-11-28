using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropWeapon : MonoBehaviour
{
    public Animator animator;
    public GameObject swordPrefab;
    public GameObject EquipedSword;
    private Transform droppedObject;
    InputManager inputManager;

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
            Instantiate(swordPrefab, transform.position, transform.rotation);
            animator.SetBool("HasWeapon", false);
        }
    }
}
