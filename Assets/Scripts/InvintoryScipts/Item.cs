using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "ScriptableItem", menuName = "New Item")]
public class Item : ScriptableObject
{



   

    [Header("Only UI")]

    public bool Stackable = true;
    
    [ Header("Only GamePlay") ]
    public GameObject WeaponPrefab;
   
    public ItemType itemType;
    public ActionType actionType;
    public Vector2Int range = new Vector2Int(5, 4);

    [Header("Both")] 
    public Sprite image;

   
}
 public enum ItemType
 {
        Melee,
        Ranged,
        Thrown,

}

 public enum ActionType
 {
        Attack,
        Shoot,
        ThrowAttack,
 }