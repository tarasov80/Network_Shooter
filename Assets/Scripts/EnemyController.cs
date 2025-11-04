using Colyseus.Schema;
using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyCharacter _enemyCharacter;
    [SerializeField] private EnemyGun _gun;
    
    private List<float> _receivedTimeIntervals = new List<float> { 0f, 0f, 0f, 0f, 0f};
    private float _lastReceivedTime = 0f;
    private bool isFirstChange = true;
    private Player _player;

    public void Init(string key, Player player)
    {
        _enemyCharacter.Init(key);

        _player = player;
        _enemyCharacter.SetSpeed(player.speed);
        _enemyCharacter.SetMaxHP(player.maxHP);
        _player.OnChange += OnChange;
    }

    public void Shoot(in ShootInfo info)
    {
        Vector3 position = new Vector3(info.pX, info.pY, info.pZ);
        Vector3 velocity = new Vector3(info.vX, info.vY, info.vZ);

        _gun.Shoot(position, velocity);
    }

    public void Destroy()
    {
        _player.OnChange -= OnChange;
        Destroy(gameObject, 1f);
    }

    private float AvgInterval
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < _receivedTimeIntervals.Count; i++)
            {
                sum += _receivedTimeIntervals[i];
            }
            return sum / _receivedTimeIntervals.Count;
        }

    } 

    private void SaveReceivedTimeIntervals()
    {
        if (isFirstChange)
        {
            _lastReceivedTime = Time.time;
            return;
        }

        float interval = Time.time - _lastReceivedTime;
        _lastReceivedTime = Time.time;
        _receivedTimeIntervals.Add(interval);
        _receivedTimeIntervals.RemoveAt(0);
    }

    public void OnChange(List<DataChange> changes)
    {
        Vector3 position = transform.position;
        Vector3 velocity = _enemyCharacter.velocity;

        SaveReceivedTimeIntervals();

        foreach (DataChange change in changes)
        {
            switch (change.Field)
            {
                case "loss":
                    MultiplayerManager.Instance.lossCounter.SetEnemyLoss((byte)change.Value);   
                    break;
                case "currentHP":
                    if (((sbyte)change.Value) - (sbyte)change.PreviousValue > 0f)
                    {
                        _enemyCharacter.RestoreHP((sbyte)change.Value);
                    }
                    break;
                case "pX":
                    position.x = (float)change.Value;
                    break;
                case "pY":
                    position.y = (float)change.Value;
                    break;
                case "pZ":
                    position.z = (float)change.Value;
                    break;
                case "vX":
                    velocity.x = (float)change.Value;
                    break;
                case "vY":
                    velocity.y = (float)change.Value;
                    break;
                case "vZ":
                    velocity.z = (float)change.Value;
                    break;
                case "rX":
                    _enemyCharacter.SetRotateX((float)change.Value);
                    break;
                case "rY":
                    _enemyCharacter.SetRotateY((float)change.Value);
                    break;
                default:
                    Debug.LogWarning("Не обрабатывается изменение поля " + change.Field);
                    break;
            }
        }

        _enemyCharacter.SetMovement(position, velocity, AvgInterval);

        isFirstChange = false;
    }
}
