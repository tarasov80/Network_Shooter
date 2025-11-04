using Colyseus;
using System;
using System.Collections.Generic;
using UnityEngine;

public class MultiplayerManager : ColyseusManager<MultiplayerManager>
{
    [field: SerializeField] public LossCounter lossCounter { get; private set; }

    [SerializeField] private PlayerCharacter _playerCharacterPrefab;
    [SerializeField] private EnemyController _enemyPrefab;

    private ColyseusRoom<State> _room;
    private Dictionary<string, EnemyController> _enemies = new Dictionary<string, EnemyController>();

    public string SessionId => _room.SessionId;

    protected override void Awake()
    {
        base.Awake();
        Instance.InitializeClient();
        Connect(); 
    }

    private async void Connect()
    {
        // ƒанные дл€ передачи при подсоединении к комнате
        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            { "speed", _playerCharacterPrefab.speed },
            { "hp", _playerCharacterPrefab.maxHealth }
        };

        _room = await Instance.client.JoinOrCreate<State>("state_handler", data);

        _room.OnStateChange += OnChange;

        _room.OnMessage<string>("Shoot", ApplyShoot); 
    }

    private void ApplyShoot(string jsonShootInfo)
    {
        ShootInfo info = JsonUtility.FromJson<ShootInfo>(jsonShootInfo);

        if (!_enemies.ContainsKey(info.key))
        {
            Debug.LogError("Ќесуществующий враг пыталс€ стрел€ть!");
            return;
        }

        _enemies[info.key].Shoot(info);

    }

    private void OnChange(State state, bool isFirstState)
    {
        if (!isFirstState) return;

        state.players.ForEach((key, player) =>
        {
            if (key == _room.SessionId) CreatePlayer(player);
            else CreateEnemy(key, player);
        }
        );

        state.players.OnAdd += CreateEnemy;
        state.players.OnRemove += RemoveEnemy;
    }

    private void CreatePlayer(Player player)
    {
        Vector3 position = new Vector3(player.pX, player.pY, player.pZ);
        var playerCharacter = Instantiate(_playerCharacterPrefab, position, Quaternion.identity);

        player.OnChange += playerCharacter.OnChange;

        _room.OnMessage<string>("Restart", playerCharacter.GetComponent<PlayerController>().Restart);
    }

    private void CreateEnemy(string key, Player player)
    {
        Vector3 position = new Vector3(player.pX, player.pY, player.pZ);
        
        EnemyController enemyController = Instantiate(_enemyPrefab, position, Quaternion.identity);
        enemyController.Init(key, player);

        _enemies.Add(key, enemyController);
    }
    private void RemoveEnemy(string key, Player player)
    {
        if (!_enemies.ContainsKey(key)) return;
        
        var enemy = _enemies[key];

        enemy.Destroy();
        _enemies.Remove(key);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _room.Leave();
    }

    public void SendMessage(string key, Dictionary<string, object> data)
    {
        _room.Send(key, data);
    }

    public void SendMessage(string key, string data)
    {
        _room.Send(key, data);
    }
}
