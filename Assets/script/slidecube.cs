using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class slidecube: MonoBehaviour
{
 
    [SerializeField] private float speed = 0.01f;
    
    private void Update()
    {
        MovePlayer();
    }
    private void MovePlayer()
    {
        Vector3 position = transform.position;
        position.x = position.x + speed;
        transform.position = position;
    }
}
