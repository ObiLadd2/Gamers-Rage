using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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
        else if (remainingTime < 10)
        {
           
            timertext.color = Color.red;
        } else if (remainingTime < 0) 
        { 
            remainingTime = 0;
        }
        // to give the player an indication of how much time they have left.
        
      
           
       
        int Minutes = Mathf.FloorToInt(remainingTime / 60);
        int Seconds = Mathf.FloorToInt(remainingTime % 60);
        timertext.text = string.Format("{0:00}:{1:00}",Minutes,Seconds);

        
    }
}
