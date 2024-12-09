using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFunctions : MonoBehaviour
{
    //list of functions to create a sound during an animation
    public void Attack()
    {
        SoundManager.Playsound(SoundType.SwordAttack);
    }
    public void playerWalk()
    {
        SoundManager.Playsound(SoundType.Walk);
    }
   public void Punch()
    {
        SoundManager.Playsound(SoundType.SwordAttack);
        Debug.Log("punch");
    }
    public void Fuze()
    {
        SoundManager.Playsound(SoundType.fuse);
        Debug.Log("Fuze");
    }
    public void RageSwing()
    {
        SoundManager.Playsound(SoundType.Rage,0.5f);
    }
    public void HeavyBreath()
    {
        SoundManager.Playsound(SoundType.HBreath,1);
    }
}
