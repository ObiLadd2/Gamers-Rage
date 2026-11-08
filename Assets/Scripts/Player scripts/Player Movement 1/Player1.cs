using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class Player1 : MonoBehaviour // contains all player input functionality
{
  
    //public Animator Manim;
    private CharacterController controller;
    //private PlayerInput inputActions;
    private Vector3 velocity;
    private bool isGrounded;
    public float speed = 5f;
    public float gravity = -10f;
    public float jumpHeight = 3f;



   
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
         Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = controller.isGrounded;
       

    }
    public void ProcessMove(Vector2 input)
    { 
        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = input.x;
        moveDirection.z = input.y;
        ;
        controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);
        
        //checking to see if the player is moving and applying that to the animator.
       //if(input.x == 0 && moveDirection.z == 0)
       // {
       //     Manim.SetBool("CanMove", false);
       // } else
       // {
       //     Manim.SetBool("CanMove",true);
       // }
       
        //jump data refereing to the inputmanager
        velocity.y += gravity * Time.deltaTime;
        if(isGrounded && velocity.y < 0)
        {
            velocity.y = -2;
        }
        controller.Move(velocity  * Time.deltaTime);
        
        //Debug.Log(velocity.y);
        
        
    }

    public void Jump()
    {
        if(isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
    }
    public void PickUp()
    {
       // Manim.SetBool("HasWeapon", true);
    }
   

}
