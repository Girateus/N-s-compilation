using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChagementdeCouloire : MonoBehaviour
{
    [SerializeField]
    private float vitesseDeplacement, distanceEntreCouloirs;



    [SerializeField]
    private int couloirCible;

    [SerializeField]
    private float seuilDistance = 0.01f;

    void Update()
    {
     
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ChangerCouloir(-1);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            ChangerCouloir(1);
        }

        Vector3 positionCible = new Vector3(couloirCible * distanceEntreCouloirs, 0f, transform.position.z);

        
        if (Vector3.Distance(transform.position, positionCible) > seuilDistance)
        {
            
            transform.position = Vector3.Lerp(transform.position, positionCible, vitesseDeplacement * Time.deltaTime);
        }
        else
        {
            
            transform.position = positionCible;
        }
    }

    void ChangerCouloir(int direction)
    {
        couloirCible += direction;

        
        couloirCible = Mathf.Clamp(couloirCible, -1, 1);
    }
}
