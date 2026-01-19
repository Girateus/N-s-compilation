using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProximityDetection : MonoBehaviour
{
    GameObject targetPlayer;
    
    // Start is called before the first frame update
    void Start()
    {
        targetPlayer = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {

        float distance = (transform.position - targetPlayer.transform.position) .magnitude;
        if (distance < 1f)
            AddAutoDestruction();

    }

    private void AddAutoDestruction()
    {
        //AutoDestruction autoDestruction = gameObject.GetComponent<AutoDestruction>();
        //if (autoDestruction == null)
        //{
        gameObject.AddComponent<AutoDestruction>();
        Destroy(this);
        //}
    }
}
