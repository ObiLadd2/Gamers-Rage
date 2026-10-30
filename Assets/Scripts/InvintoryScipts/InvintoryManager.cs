using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class InvintoryManager : MonoBehaviour
{

    public int MaxStackedItems = 4;


    int SelectedSlot = -1;

    public InvintorySlot[] invintorySlots;
    public InvintorySlot[] storageSlots;
    public GameObject invintoryItemPrefab;
  

    private void Start()
    {
        ChangeSelectedSlot(0);
    }
    private void Update()
    {
        if (Input.inputString != null)
        {
            bool isNumber = int.TryParse(Input.inputString, out int number);
            if (isNumber && number > 0 && number < 8)
            {
                ChangeSelectedSlot(number - 1);
            }
        }
    }

    void ChangeSelectedSlot(int NewValue)
    {
        if(SelectedSlot >= 0)
        { 
            invintorySlots[SelectedSlot].Deselected();
        }
       
        
        

        invintorySlots[NewValue].Select();
        SelectedSlot = NewValue;
    }
    public bool AddItem(Item item )
    {

        // Check if there are any slots which has the same item with a lower count than the max
        for (int i = 0; i < invintorySlots.Length; i++)
        {
            InvintorySlot slot = invintorySlots[i];
            InvintoryItem itemInSlot = slot.GetComponentInChildren<InvintoryItem>();

            if (itemInSlot != null && itemInSlot.item == item && itemInSlot.count < MaxStackedItems && itemInSlot.item.Stackable == true)
            {
                
                itemInSlot.count++;
                itemInSlot.RefreshCount();
                return true;

            }

        }

        // find any empty slot
        for (int i = 0; i < invintorySlots.Length; i++)
        {
            InvintorySlot slot = invintorySlots[i];
            InvintoryItem itemInSlot = slot.GetComponentInChildren<InvintoryItem>();

            if (itemInSlot == null)
            { 
                SpawnNewItem(item,slot);
                return true;
            
            }

        }
        return false;
    }

    void SpawnNewItem(Item item , InvintorySlot slot)
    {
        GameObject newItemGo = Instantiate(invintoryItemPrefab, slot.transform);
        InvintoryItem invintoryItem = newItemGo.GetComponent<InvintoryItem>() ;
        invintoryItem.InitialiseItem(item);
    }


    public Item GetSelectedItem(bool use) // if the true the item is used and the count for the selected slot is reduced.
    {
        InvintorySlot slot = invintorySlots[SelectedSlot];
        InvintoryItem itemInSlot = slot.GetComponentInChildren<InvintoryItem>();

        if (itemInSlot != null)
        {
            Item item = itemInSlot.item;

            if (use)
            {
                
                itemInSlot.count--;
                if (itemInSlot.count <= 0)
                {
                    Destroy(itemInSlot.gameObject);
                    
                }
                else
                {
                    itemInSlot.RefreshCount();
                }
            }

            return item;
        }
        return null;
    }



    //-----------------------------------------------
    // This is for he storage system.
    //------------------------------------------------

    public bool AddStorageItem(Item STitem)
    {

        // Check if there are any slots which has the same item with a lower count than the max
        for (int i = 0; i < invintorySlots.Length; i++)
        {
            InvintorySlot slot = storageSlots[i];
            InvintoryItem SitemInSlot = slot.GetComponentInChildren<InvintoryItem>();

            if (SitemInSlot != null && SitemInSlot.item == STitem && SitemInSlot.count < MaxStackedItems && SitemInSlot.item.Stackable == true)
            {

                SitemInSlot.count++;
                SitemInSlot.RefreshCount();
                return true;

            }

        }

        // find any empty slot
        for (int i = 0; i < storageSlots.Length; i++)
        {
            InvintorySlot slot = storageSlots[i];
            InvintoryItem itemInSlot = slot.GetComponentInChildren<InvintoryItem>();

            if (itemInSlot == null)
            {
                SpawnNewItem(STitem, slot);
                return true;

            }

        }
        return false;

    }

   

    


}