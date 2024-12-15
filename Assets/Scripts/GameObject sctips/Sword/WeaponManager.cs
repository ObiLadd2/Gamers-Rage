using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public Animator anim;
    public GameObject sword;
   // public GameObject Gun;
    // Start is called before the first frame update
  

    public void SwordPickUp()
    {
       sword.SetActive(true);
        anim.SetBool("HasSword",true);
    }
 
}
