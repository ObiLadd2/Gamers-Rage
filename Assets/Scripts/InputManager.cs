using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
     public PlayerInput.OnFootActions onFoot;

    //for animations 
  public Animator animM;
    //private bool isMoving = false;
    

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
        animM = GetComponent<Animator>();
   }

    
   
    // Update is called once per frame
    void FixedUpdate()
    {
        Player.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
        //to set off the attack trigger in teh animation to cause the player to attack.
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            animM.SetTrigger("Attack");
            
        }
    }
    private void LateUpdate()
    {
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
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
