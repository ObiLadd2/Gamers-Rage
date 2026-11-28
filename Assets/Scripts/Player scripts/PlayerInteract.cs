using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField]
    private Camera cam;
    [SerializeField]
    private float distance = 3f;
    [SerializeField]
    private LayerMask InteractableMask;
    private LayerMask WeaponMask;


    private PlayerUI playerUI;
    //private InputManager inputManager;
    // Start is called before the first frame update
 
    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;   
        playerUI = GetComponent<PlayerUI>();
        //inputManager = GetComponent<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {
       findInteractable();
       
    }

    void findInteractable()
    {
        // playerUI.UpdateText(string.Empty);
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);// to have a ray come from the centre of the camera.
        Debug.DrawLine(ray.origin, ray.origin + ray.direction * distance, Color.red); // draws a line in the scene view to show where the ray is going.
        RaycastHit hitInfo; //the hit object
        if (Physics.Raycast(ray, out hitInfo, distance, InteractableMask))
        {
            if (hitInfo.collider.GetComponent<Collider>() != null) // if the ray cast detects the interactable object 
            {
                Interactable interactable = hitInfo.collider.GetComponent<Interactable>();// getting the data from he interactable object
                //playerUI.UpdateText(interactable.ObjectName); //shows the player what object they are looking at. INHERITS FROM PLAYER UI class

                //if (inputManager.onFoot.Interact.triggered) // if the player presses the "INTERACT" button refernecing the character controller run the script.
                {
                    interactable.BaseInteract();
                }

            }
        }
    }

    void findWeapon()
    {
        // playerUI.UpdateText(string.Empty);
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);// to have a ray come from the centre of the camera.
        Debug.DrawLine(ray.origin, ray.origin + ray.direction * distance, Color.red); // draws a line in the scene view to show where the ray is going.
        RaycastHit hitInfo; //the hit object
        if (Physics.Raycast(ray, out hitInfo, distance, InteractableMask))
        {
            if (hitInfo.collider.GetComponent<Collider>() != null) // if the ray cast detects the interactable object 
            {
                Interactable interactable = hitInfo.collider.GetComponent<Interactable>();// getting the data from he interactable object
                //playerUI.UpdateText(interactable.ObjectName); //shows the player what object they are looking at. INHERITS FROM PLAYER UI class

                //if (inputManager.onFoot.Interact.triggered) // if the player presses the "INTERACT" button refernecing the character controller run the script.
                {
                    interactable.BaseInteract();
                }

            }
        }

    }

}
