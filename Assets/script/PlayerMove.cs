using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] float speedMax, speedRotation;
    [SerializeField] Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        //float inputX = Input.GetAxisRaw("Horizontal");
        //Vector3 position = transform.position;
        //position.x += inputX;
        //float inputY = Input.GetAxisRaw("Vertical");
        //position.z += inputY;
        //transform.position = position;
        //transform.rotation *= Quaternion.Euler(0, 45, 0);
    }
    private void Update()
    {
        DoRotation();
    }
    void FixedUpdate()
    {
        Vector3 inputMove = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        inputMove = inputMove.normalized * speedMax * Time.fixedDeltaTime;
        rb.MovePosition(transform.position + inputMove);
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
        transform.rotation *= Quaternion.Euler(0, -speedRotation * Time.deltaTime, 0);
    }
    private void RightRotation()
    {
        transform.rotation *= Quaternion.Euler(0, +speedRotation * Time.deltaTime, 0);
    }
}
