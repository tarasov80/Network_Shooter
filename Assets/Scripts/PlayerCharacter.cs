using Colyseus.Schema;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter: Character
{
    [SerializeField] private Health _health;

    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private Transform _head;
    [SerializeField] private Transform _cameraPoint;
    [SerializeField] private CheckFly _checkFly;

    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _maxHeadAngle = 90f;
    [SerializeField] private float _minHeadAngle = -90f;
    [SerializeField] private float _jumpForce = 50f;
    [SerializeField] private float _jumpDelay = 0.2f;


    private float _inputH;
    private float _inputV;
    private float _rotateY;
    private float _currentRotateX;
    private float _jumpTime;

    private void Start()
    {
        Transform camera = Camera.main.transform;
        camera.parent = _cameraPoint;
        camera.localPosition = Vector3.zero;
        camera.localRotation = Quaternion.identity;

        _health.SetCurrent(maxHealth);
        _health.SetMax(maxHealth);
    }

    public void SetInput(float h, float v, float rotateY)
    {
        _inputH = h;
        _inputV = v;
        _rotateY += rotateY;
    }

    public void Move()
    {
        Vector3 velocity = (transform.forward * _inputV + transform.right * _inputH).normalized * _speed;
        velocity.y = _rigidbody.linearVelocity.y;
        base.velocity = velocity;

        _rigidbody.linearVelocity = base.velocity;
    }

    public void SetVelocityToZero()
    {
        _rigidbody.linearVelocity = Vector3.zero;
    }

    private void RotateY()
    {
        _rigidbody.angularVelocity = new Vector3(0f, _rotateY, 0f);
        _rotateY = 0f;
    }
    public void RotateX(float value) 
    {
        _currentRotateX = Mathf.Clamp(_currentRotateX + value, _minHeadAngle, _maxHeadAngle);
        _head.localEulerAngles = new Vector3(_currentRotateX, 0f, 0f);
    }

    public void Jump()
    {
        if (_checkFly.IsFly) return;
        if (Time.time - _jumpTime < _jumpDelay) return; 

        _jumpTime = Time.time;
        _rigidbody.AddForce(0f, _jumpForce, 0f, ForceMode.VelocityChange);
    }

    private void FixedUpdate()
    {
        Move();
        RotateY();
    }

    public void GetMoveInfo(out Vector3 position, out Vector3 velocity, out Vector3 rotationAngles)
    {
        position = transform.position;
        velocity = _rigidbody.linearVelocity;

        rotationAngles.x = _head.localEulerAngles.x;
        rotationAngles.y = transform.localEulerAngles.y;
        rotationAngles.z = 0f;
    }

    public void OnChange(List<DataChange> changes)
    {
        foreach (DataChange change in changes)
        {
            switch (change.Field)
            {
                case "loss":
                    MultiplayerManager.Instance.lossCounter.SetPlayerLoss((byte)change.Value);
                    break;
                case "currentHP":
                    _health.SetCurrent((sbyte)change.Value);
                    break;

                default:
                    //Debug.LogWarning("Не обрабатывается изменение поля " + change.Field);
                    break;
            }
        }
    }
}
