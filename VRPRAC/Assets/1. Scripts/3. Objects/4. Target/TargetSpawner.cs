using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private TargetListSO _targetListSO;
    [SerializeField] private List<Transform> _spawnPointList;
    [SerializeField] private float _spawnPeriod;
    [SerializeField] private float _gameTime;
    [SerializeField] private float _intenseTime;
    public FloatVariable GameTimer;

    public GameEvent OnGameStarted;
    public GameEvent OnGameIntense;
    public GameEvent OnGameCleared;
    public GameEvent OnTimerChanged;

    private IPoolService _poolService;
    private IDelayService _delayService;
    private TargetData _targetData;
    private Coroutine _spawnRoutine;

    private bool _isSpawning = false;
    private bool _isIntense = false;

    private void Start()
    {
        GetServices();
        Init();
    }

    private void Update()
    {
        if (_isSpawning)
        {
            GameTimer.Value = Mathf.Max(GameTimer.Value - Time.deltaTime, 0.0f);
            OnTimerChanged?.Raise();
            if (GameTimer.Value == 0.0f)
            {
                StopSpawn();
                return;
            }

            if(GameTimer.Value <= _intenseTime && !_isIntense)
            {
                _isIntense = true;
            }
        }

        if (_isIntense)
        {
            _isIntense = true;
            OnGameIntense?.Raise();
        }
    }

    public void StartSpawn()
    {
        if (_spawnRoutine != null) _delayService.Stop(_spawnRoutine);
        _isSpawning = true;
        _isIntense = false;
        GameTimer.Value = _gameTime;
        _spawnRoutine = _delayService.Repeat(_spawnPeriod, SpawnTarget);
        OnGameStarted?.Raise();
    }

    public void StopSpawn()
    {
        _isSpawning = false;
        _delayService.Stop(_spawnRoutine);
        _spawnRoutine = null;
        OnGameCleared?.Raise();
    }

    private void SpawnTarget()
    {
        foreach (Transform spawnPoint in _spawnPointList)
        {
            TargetContext ctx = _targetData.GetRandomPrefab();
            IPoolable poolable = _poolService.Take(ctx.Prefab, spawnPoint);
        }
    }

    private void Init()
    {
        _targetData = new(_targetListSO);
    }

    private void GetServices()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
        _delayService = ServiceLocator.Get<IDelayService>();
    }
}
