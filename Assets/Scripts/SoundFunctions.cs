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
    }
}
