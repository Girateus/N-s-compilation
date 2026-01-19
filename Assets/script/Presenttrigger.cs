using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Presenttrigger : MonoBehaviour
{
    [SerializeField] int present;
    // Start is called before the first frame update
    void Start()
    {

    }
    void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerItem playeritem = other.gameObject.GetComponent<PlayerItem>();
                playeritem.AddGold(present);
                Destroy(gameObject);
            }
        }


    

    
}
