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
            
            if(pm.highscore < pm.score )
            {
                Congradulations();
                Invoke("GameOver", 4);
            }
        }
        // to give the player an indication of how much time they have left.
        if(remainingTime <= 30f)
        {
            timertext.color = Color.red;
        }
       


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
    private void GameOver()
    {
        SceneManager.LoadScene(0);
        Cursor.lockState = CursorLockMode.Confined;

    }
}
