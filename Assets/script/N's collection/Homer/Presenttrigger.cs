using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Presenttrigger : MonoBehaviour
{
    [SerializeField] int present;
    [SerializeField] private SO_Present _present;

    // Start is called before the first frame update
    void Start()
    {

    }
    void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlayerScore stats))
            {
                PlayerItem playeritem = other.gameObject.GetComponent<PlayerItem>();
                playeritem.AddGold(present);
                stats.MakeMoney(_present.Present);
                Destroy(gameObject);
            }
        }


    

    
}
