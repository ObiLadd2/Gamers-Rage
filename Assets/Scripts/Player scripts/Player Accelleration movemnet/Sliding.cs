using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Sliding : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform playerobj;
    private Rigidbody rb;
    public Player pm;  

    [Header("Sliding")]
    public float maxSlideTime;
    public float slideForce;
    private float slideTimer;
    

    public float slideYScale;
    private float startYScale;

    [Header("Keybinds")]
    public KeyCode slideKey = KeyCode.LeftControl;
    private float verticalInput;
    private float horizontalInput;

   
  

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<Player>();

        startYScale = playerobj.localScale.y; // Store the initial Y scale of the player
    }

    private void Update()
    {
        
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(slideKey) && (horizontalInput != 0 || verticalInput != 0) && pm.grounded)
        {
            StartSlide();
        }

        if(Input.GetKeyUp(slideKey) && pm.sliding)
        {
            StopSlide();
        }

    }

    private void FixedUpdate()
    {
        if (pm.sliding)
        {
            SlidingMovement();
        }
    }

    private void StartSlide()
    {
        pm.sliding = true;

        playerobj.localScale = new Vector3(playerobj.localScale.x, slideYScale, playerobj.localScale.z); // Change the player's Y scale for sliding
        rb.AddForce(Vector3.down * 5, ForceMode.Impulse); // Apply force in the direction of the orientation

        slideTimer = maxSlideTime; // Reset the slide timer
    }

    private void SlidingMovement()
    {
        Vector3 inputDirection= orientation.forward * verticalInput + orientation.right * horizontalInput;

        // sliding nomal
        if (!pm.OnSlope() || rb.linearVelocity.y > -0.01f)
        {
             rb.AddForce(inputDirection.normalized * slideForce, ForceMode.Force); // Apply force in the direction of movement
             
             slideTimer -= Time.deltaTime; // Decrease the slide timer
        } else
        // sliding on slope
        {
            rb.AddForce(pm.GetSlopeMoveDirection(inputDirection) * slideForce, ForceMode.Force);
            

        }




        if (slideTimer <= 0)
             StopSlide();
        
    }
    private void StopSlide()
    {
        pm.sliding = false;
        playerobj.localScale = new Vector3(playerobj.localScale.x, startYScale, playerobj.localScale.z);
    }
}
