using UnityEngine;
using UnityEngine.Events;

public class PlayerMoveRunner : MonoBehaviour
{    
    [SerializeField] private float _maxSpeed, _acc;
    private float _currentspeed;

    [SerializeField] private int _sideLineMax;
    [SerializeField] private float _lineWidth, _lateralSpeed;
    private int _targetLine;

    [SerializeField] float _jumpForce;
    Rigidbody _rb;
    [SerializeField] AudioSource audioplayer;
    [SerializeField] private UnityEvent _endGame;
    private bool _isGrouned;
    //private bool _isObstacleContact;
    bool isMoving = false;

    private Animator _animator;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponentInChildren<Animator>();
    }
    private void Start()
    {
        _currentspeed = 0f;
        _targetLine = 0;
        _animator.SetBool("Idle", true);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            audioplayer.Play();
            isMoving = true;
        }
        DetectChangeLineKey();
        DetectJumpKey();
    }
    private void DetectChangeLineKey()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            _targetLine--;
        if (Input.GetKeyDown(KeyCode.RightArrow))
            _targetLine++;

        _targetLine = Mathf.Clamp(_targetLine, -_sideLineMax, _sideLineMax);
    }
    private void DetectJumpKey()
    {
        if (Input.GetKeyDown(KeyCode.Space) && _isGrouned)
            Jump();
    }
    private void Jump()
    {
        _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        _animator.SetTrigger("Jumping");
        _isGrouned = false;
    }

 
    private void FixedUpdate()
    {
        if (isMoving)
        {
            ForwardMove();
            LateralMove();
            //_animator.SetBool("Idle", false);
        }
    }
    private void LateralMove()
    {
        Vector3 position = _rb.position;
        position.x = Mathf.Lerp(position.x, _targetLine * _lineWidth, _lateralSpeed * Time.fixedDeltaTime);
        _rb.MovePosition(position);
    }
    private void ForwardMove()
    {
        /*if (_isObstacleContact)
            return;*/

        if (_currentspeed < _maxSpeed)
            _currentspeed += _acc * Time.fixedDeltaTime;
        
        _currentspeed = Mathf.Clamp(_currentspeed, 0, _maxSpeed);
        if (_currentspeed > 0)
        {
            _animator.SetBool("Idle", false);
            _animator.SetFloat("MoveSpeed", _currentspeed / _maxSpeed);
        }


        Vector3 position = _rb.position;
        position.z += _currentspeed * Time.fixedDeltaTime;
        _rb.MovePosition(position);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Pipe"))
            PlayerDie();
    }

    private void PlayerDie()
    {
        _animator.SetTrigger("Collision");
        _endGame.Invoke();
        //gameObject.SetActive(false);
        Debug.Log("T'est mort");
        //Destroy(this);
    }


    // Triggers And Collision
     public void TouchGround()
     {
         _isGrouned = true;
         // envoy� � l'animateur pour d�bloqu� l'�tat du saut
         _animator.SetTrigger("TouchGround");
     }
     /*public void AddBonus(int pBonusID)
     {
         Debug.Log("Take Bonus : " + pBonusID);
     }*/
     /*public void ObstacleDetection(bool pIsContact)
     {
         _isObstacleContact = pIsContact;
         if (pIsContact)
         {
             _animator.SetBool("Idle", true);
             _animator.SetTrigger("ObstacleTrigger");
             _currentspeed = 0;
         }
     }*/
}
