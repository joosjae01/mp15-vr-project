using System.Collections.Generic;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private TargetListSO _targetListSO;
    [SerializeField] private List<Transform> _spawnPointList;
    [SerializeField] private float _spawnPeriod;

    public GameEvent OnGameCleared;

    private IPoolService _poolService;
    private IDelayService _delayService;
    private TargetData _targetData;
    private Coroutine _spawnRoutine;

    private void Start()
    {
        GetServices();
        Init();
    }

    public void StartSpawn()
    {
       _spawnRoutine = _delayService.Repeat(_spawnPeriod, SpawnTarget);
    }

    public void StopSpawn()
    {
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
