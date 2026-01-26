using UnityEngine;

public class RunnerPlayer : MonoBehaviour
{
    [SerializeField] float _acc, _maxSpeed;
    [SerializeField] float _lineWidth;

    float _currentSpeed;
    int _targetLine;

    private void Start()
    {
        _currentSpeed = 0;
        _targetLine = 0;
    }

    private void Update()
    {
        MoveForward();
        MoveSide();
    }

    private void MoveSide()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            _targetLine--;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            _targetLine++;
        }

        Vector3 position = transform.position;
        position.x = _targetLine * _lineWidth;
        transform.position = position;
    }

    private void MoveForward()
    {
        if (_currentSpeed < _maxSpeed)
        {
            _currentSpeed += _acc * Time.deltaTime;
            _currentSpeed = Mathf.Clamp(_currentSpeed, 0, _maxSpeed);
        }

        Vector3 position = transform.position;
        position.z += _currentSpeed * Time.deltaTime;
        transform.position = position;
    }
}
