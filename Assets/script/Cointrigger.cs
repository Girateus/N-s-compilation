using UnityEngine;

public class Cointrigger : MonoBehaviour
{
    [SerializeField] int gold;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
     if (other .CompareTag("Player"))
     {
            PlayerItem playeritem = other.gameObject.GetComponent<PlayerItem>();
            playeritem.AddGold(gold);
            Destroy(gameObject);
     }
    }
}
