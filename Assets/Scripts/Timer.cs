using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timertext;
    [SerializeField] float remainingTime;
    // Update is called once per frame
   
    void Update()
    {
        //make sure that the value doesnt go below 0:00
        if(remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime < 0)
        {
            remainingTime = 0.00f;
            timertext.color = Color.red;
        }
        // to give the player an indication of how much time they have left.
        //if (remainingTime > 10f)
        //{

       // }
      
           
       
        int Minutes = Mathf.FloorToInt(remainingTime / 60);
        int Seconds = Mathf.FloorToInt(remainingTime % 60);
        timertext.text = string.Format("{0:00}:{1:00}",Minutes,Seconds);

        
    }
}
