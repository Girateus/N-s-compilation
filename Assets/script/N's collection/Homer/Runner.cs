using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Runner : MonoBehaviour
{
    [SerializeField] private float _maxSpeed, _acc;
    private float _currentspeed;

    [SerializeField] private int _sideLineMax;
    [SerializeField] private float _lineWidth, _lateralSpeed;
    private int _targetLine;

    [SerializeField] float jumpForce;
    Rigidbody rb;
    private bool isGrouned;
    private bool isObstacleContact;

    private Animator animator;
    private bool isMoving = false;
    bool isgrouded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
    }
    private void Start()
    {
        _currentspeed = 0f;
        _targetLine = 0;
        animator = GetComponentInChildren<Animator>();
        animator.SetBool("Idle", true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            isMoving = true; 
        }

        if (Input.GetKeyDown(KeyCode.Space) && isgrouded)
            Jump();


    }
    private void FixedUpdate()
    {
        if (isMoving)
        {
            MovePlayer();
            animator.SetBool("Idle" , false);
        }
        
    }

    private void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        animator.SetTrigger("Jumping");
        isgrouded = false;
    }

    private void MovePlayer()
    {
        if (_currentspeed < _maxSpeed)
            _currentspeed += _acc * Time.fixedDeltaTime;

        _currentspeed = Mathf.Clamp(_currentspeed, 0, _maxSpeed);
        if (_currentspeed > 0)
        {
            //animator.SetBool("Idle", false);
            animator.SetFloat("MoveSpeed", _currentspeed / _maxSpeed);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Pipe"))
            PlayerDie();
    }

    private void PlayerDie()
    {
        animator.SetTrigger("Collision");
        //gameObject.SetActive(false);
        Debug.Log("T'est mort");
        Destroy(this);
    }
    public void TouchGround()
    {
        isgrouded = true;
    }
}
