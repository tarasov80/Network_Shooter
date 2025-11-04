using UnityEngine;
using System.Collections.Generic;

public class EnemyCharacter : Character
{
    private string _sessionId;

    [SerializeField] private Health _health;
    [SerializeField] private Transform _head;

    private Vector3 _targetPosition = Vector3.zero;
    private float _velocityMagnitude = 0f;

    public void Init(string sessionId)
    {
        _sessionId = sessionId;
    }

    private void Update()
    {
        if (_velocityMagnitude > 0.1f)
        {
            float maxDistance = _velocityMagnitude * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, _targetPosition, maxDistance);
        }
        else
        {
            transform.position = _targetPosition;
        }
    }

    public void SetSpeed(float value) => speed = value;
    public void SetMaxHP(int value)
    {
        maxHealth = value;
        _health.SetMax(value);
        _health.SetCurrent(value);
    }

    public void RestoreHP(int value)
    {
        _health.SetCurrent(value);
    }

    public void SetMovement(in Vector3 position, in Vector3 velocity, in float avgInterval)
    {
        _targetPosition = position + (velocity * avgInterval);
        _velocityMagnitude = velocity.magnitude;

        this.velocity = velocity;
    }

    public void ApplyDamage(int value)
    {
        _health.ApplyDamage(value);

        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"id", _sessionId},
            { "value", value}
        };

        MultiplayerManager.Instance.SendMessage("damage", data);
    }

    public void SetRotateX(float value)
    {
        _head.localEulerAngles = new Vector3(value, 0f, 0f);
    }

    public void SetRotateY(float value)
    {
        transform.localEulerAngles = new Vector3(0f, value, 0f);
    }
}
