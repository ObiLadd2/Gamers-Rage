using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InvintorySlot : MonoBehaviour 
{
    public Image image;
    public Color selected, NotSeleceted;
 

    public void Select()
    {
        image.color = selected;
    }
    public void Deselected()
    {
        image.color = NotSeleceted;
    }
  
}
