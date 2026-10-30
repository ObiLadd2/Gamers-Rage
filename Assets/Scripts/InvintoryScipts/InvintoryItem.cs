using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.EventSystems;


public class InvintoryItem : MonoBehaviour
{
     

    [Header ("UI")]
    public Image image;
    public Text countText;

    [HideInInspector] public Item item;
    [HideInInspector]public Transform ParentSlot;
    [HideInInspector] public int count = 1;

    public void InitialiseItem(Item newItem)
    {
        item = newItem;
        image.sprite = newItem.image;
        RefreshCount();
    }

    public void RefreshCount()
    {
        countText.text = count.ToString();
        bool textActive = count > 1;
        countText.gameObject.SetActive(textActive);
    }

    
}
