using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _restartDelay = 3f;
    [SerializeField] private float _mouseSensetivity = 2f;

    [SerializeField] private PlayerCharacter _player;
    [SerializeField] private PlayerGun _playerGun;

    private MultiplayerManager _multiplayerManager;

    private bool _hold = false;

    private void Start()
    {
        _multiplayerManager = MultiplayerManager.Instance;
    }


    private void Update()
    {
        if (_hold) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        bool isShoot = Input.GetMouseButtonDown(0);

        bool space = Input.GetKeyDown(KeyCode.Space);

        _player.SetInput(h, v, mouseX * _mouseSensetivity);
        _player.RotateX(-mouseY * _mouseSensetivity);

        if (space) _player.Jump();

        if (isShoot && _playerGun.TryShoot(out ShootInfo info)) SendShoot(ref info);

        SendMove();
    }

    private void SendShoot(ref ShootInfo shootInfo)
    {
        shootInfo.key = _multiplayerManager.SessionId;
        string json = JsonUtility.ToJson(shootInfo);
        _multiplayerManager.SendMessage("shoot", json);
    }

    private void SendMove()
    {
        _player.GetMoveInfo(out Vector3 position, out Vector3 velocity, out Vector3 rotationAngles);

        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"pX", position.x}, 
            {"pY", position.y},
            {"pZ", position.z},
            {"vX", velocity.x},
            {"vY", velocity.y},
            {"vZ", velocity.z},
            {"rX", rotationAngles.x},
            {"rY", rotationAngles.y},
            {"rZ", rotationAngles.z}
       };

        _multiplayerManager.SendMessage("move", data);
    }

    public void Restart(string jsonRestartInfo)
    {
        StartCoroutine(Hold());

        RestartInfo info = JsonUtility.FromJson<RestartInfo>(jsonRestartInfo);
        _player.SetInput(0f, 0f, 0f);
        _player.transform.position = new Vector3(info.x, 0f, info.z);
        _player.SetVelocityToZero();

        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"pX", info.x},
            {"pY", 0},
            {"pZ", info.z},
            {"vX", 0},
            {"vY", 0},
            {"vZ", 0},
            {"rX", 0},
            {"rY", 0},
            {"rZ", 0}
       };

        _multiplayerManager.SendMessage("move", data);
    }

    private IEnumerator Hold()
    {
        _hold = true;
        yield return new WaitForSecondsRealtime(_restartDelay);
        _hold = false;
    }
}

[System.Serializable]
public struct ShootInfo
{
    public string key;
    public float pX;
    public float pY;
    public float pZ;
    public float vX;
    public float vY;
    public float vZ;
}

public struct RestartInfo
{
    public float x;
    public float z;
}
