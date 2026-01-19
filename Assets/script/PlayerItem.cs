using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItem : MonoBehaviour

{
    int gold;
    // Start is called before the first frame update
    void Start()
    {
        gold = 0;
    }

   public void AddGold(int pAddGold)
    {
        gold += pAddGold;
        Debug.Log("Add Gold : " + gold);
    }
}
