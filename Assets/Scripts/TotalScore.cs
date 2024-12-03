using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TotalScore : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private float Points;
    private bool hasWeapon;
    private float Bpoints;
    private float totalScore;

    private void Update()
    {
        totalScore = Points + Bpoints; 
        if (hasWeapon)
        {
            Bpoints = 20f;
        }else 
        {
            Bpoints = 0f;
        }
    }
    public void GivePoints()
    {

    }
}
