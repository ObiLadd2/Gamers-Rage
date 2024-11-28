using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PLayerWalk : MonoBehaviour
{
    // Start is called before the first frame update

    public void playerWalk()
    {
        SoundManager.Playsound(SoundType.Walk);
    }
}
