using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timertext;
    [SerializeField] float remainingTime;
    public GameObject Congrats;
    // Update is called once per frame
    PointsManager pm;
    private void Start()
    {
        pm = GetComponent<PointsManager>();
    }
    void Update()
    {
        //make sure that the value doesnt go below 0:00
        if(remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        } else if (remainingTime < 0) 
        {
            remainingTime = 0.00f;
            timertext.color = Color.red;
            if(pm.highscore < pm.score )
            {
                Congradulations();
            }
        }
        // to give the player an indication of how much time they have left.

       


        int Minutes = Mathf.FloorToInt(remainingTime / 60);
        int Seconds = Mathf.FloorToInt(remainingTime % 60);
        timertext.text = string.Format("{0:00}:{1:00}",Minutes,Seconds);
        
       
        
    }
    private void Congradulations()
    {
        Congrats.SetActive(true);
        SoundManager.Playsound(SoundType.Congrats);
        Debug.Log("Congrats");
    }
}
