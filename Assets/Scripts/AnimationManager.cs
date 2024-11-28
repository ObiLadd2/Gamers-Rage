using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class AnimationManager : MonoBehaviour
{
    // Start is called before the first frame update
    private Animator anim;
    [SerializeField] private bool isMoving = false;
    private Player player;
    

    void Start()
    {
        anim = GetComponent<Animator>();
        player = GetComponent<Player>();
        
    }

    // Update is called once per frame
    void Update()
    {
        

        
        if (isMoving == true)
        {
            anim.SetBool("canMove", true);
        }
       
        if (isMoving == false)
        {
            anim.SetBool("canMove",false);
        }
    }
   
}
