using System;
using UnityEngine;

public class Flappyjump : MonoBehaviour
{
    [SerializeField] private float speed, jumpForce;
    [SerializeField] Rigidbody rb;
    //[SerializeField] float jumpForce;
    [SerializeField] AudioSource audioplayer;

    // Start is called before the first frame update
    void Start()
    {

    }
    private void Update()
    {
        MovePlayer();
        if (Input.GetKeyDown(KeyCode.Space))
            Flappyfly();


    }

    private void Flappyfly()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void MovePlayer()
    {
        Vector3 position = transform.position;
        position.x += speed * Time.deltaTime;
        transform.position = position;
    }
    private void OnCollisionEnter(Collision collision)
    {
        PlayerDie();   
    }

    private void PlayerDie()
    {
            audioplayer.Play();
            //gameObject.SetActive(false);
            Debug.Log("T'est mort");
        enabled = false;
        
    }
}