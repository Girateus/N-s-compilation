using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class normal : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float speedRotation;
    // Start is called before the first frame update
    void Start()
    {
        DoRotation();
    }


    // Update is called once per frame
    void Update()
    {
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        if (input.magnitude > 1)
            input.Normalize();
        transform.position += (transform.rotation * input) * speed * Time.deltaTime;
    }

    private void DoRotation()
    {
        if (Input.GetKey(KeyCode.Q))
            LeftRotation();
        if (Input.GetKey(KeyCode.E))
            RightRotation();
    }


    private void LeftRotation()
    {
        transform.rotation *= Quaternion.Euler(0, - speedRotation * Time.deltaTime, 0);
    }
    private void RightRotation()
    {
        transform.rotation *= Quaternion.Euler(0, + speedRotation * Time.deltaTime, 0);
    }
}
