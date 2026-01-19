using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Patrol : MonoBehaviour
{
    [SerializeField] Transform[] patrolPoints;
    [SerializeField] float speed, speedRotation, threshold;
    [SerializeField] Transform target;
    Quaternion targetRotation;

    private int patrolIndex;

    void Start()
    {
        patrolIndex = 0;
    }

    
    void Update()
    {
        MoveToTarget();
        RotateObject();
        TargetReached();

    }

    private void TargetReached()
    {
        float delta = (transform.position - patrolPoints[patrolIndex].position).magnitude;
        if (delta <= threshold)
            patrolIndex++;

        if (patrolIndex >= patrolPoints.Length)
            patrolIndex = 0;
    }

    private void MoveToTarget()
    {
        Vector3 newPosition = Vector3.MoveTowards(transform.position, patrolPoints[patrolIndex].position, speed * Time.deltaTime);
        transform.position = newPosition;

    }
    private void RotateObject()
    {
        targetRotation = Quaternion.LookRotation(patrolPoints[patrolIndex].position - transform.position);
        Quaternion newRotation = Quaternion.Lerp(transform.rotation, targetRotation, speedRotation * Time.deltaTime);
        transform.rotation = newRotation;
       
    }
}
