using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput; // referneces the play input script generated from the controller in the input system
     public PlayerInput.OnFootActions onFoot; // references the onfoot action map in the controller
    
  //public Animator animM;
    
    

    private Player Player;
    private PlayerLook look;
    void Awake()
    {
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;
        Player = GetComponent<Player>();
        
        look = GetComponent<PlayerLook>();
        onFoot.Jump.performed += ctx => Player.Jump();
        
    }
    private void Start()
    {
       // animM = GetComponent<Animator>();
   }

    
   
    // Update is called once per frame
    void FixedUpdate()
    {
        Player.ProcessMove(onFoot.Movement.ReadValue<Vector2>()); // references the Player scrip's proccessmove method and values which the input system's. player input script inherits from to let the player move
       
        if (Input.GetKeyDown(KeyCode.Mouse0))
        { //to set off the attack trigger in teh animation to cause the player to attack.
           // animM.SetTrigger("Attack");
            
        }
    }
    private void LateUpdate()
    {
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());// inherits from the player look script to 
    }
    
    private void OnEnable()
    {
        onFoot.Enable();
        
    }
    private void OnDisable()
    {
       onFoot.Disable();
       
    }
}
