using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordTrail : MonoBehaviour
{
    
    public TrailRenderer trailRenderer;
    // Start is called before the first frame update
    private void Start()
    {
        trailRenderer.gameObject.SetActive(false);
    }
    public void RenderTrail()
    {
       trailRenderer.gameObject.SetActive(true);
    }
    public void RemoveTrial()
    {
        trailRenderer.gameObject.SetActive(false);
    }
}
