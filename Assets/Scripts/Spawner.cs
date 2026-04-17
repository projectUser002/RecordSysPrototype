using UnityEngine;

public class SpawnerRx : MonoBehaviour
{
    [SerializeField] private GameObject _obstaclePrefab;
    [SerializeField] private GameObject _coinPrefab;
    [SerializeField] private float _spawnInterval = 1.5f;
    [SerializeField] private float _spawnX = 10f;
    [SerializeField] private float _minY = -3f;
    [SerializeField] private float _maxY = 3f;

    private float _timer;
    private IRng _rng;
    private ReplayManager _replayManager;

    private void Start()
    {
        _replayManager = FindObjectOfType<ReplayManager>();
        if (_replayManager != null)
            _rng = _replayManager.GetRng();
        else
            Debug.LogError("ReplayManager not found in scene!");
    }

    private void Update()
    {
        if (_rng == null) return; // Защита от null

        _timer += Time.deltaTime;
        if (_timer > _spawnInterval)
        {
            _timer = 0f;
            SpawnObjects();
        }
    }

    private void SpawnObjects()
    {
        if (ObjectPoolRx.Instance == null)
        {
            Debug.LogError("ObjectPoolRx.Instance is null!");
            return;
        }

        float yPosObstacle = _rng.Range(_minY, _maxY);
        var obstacle = ObjectPoolRx.Instance.Get(_obstaclePrefab);
        if (obstacle != null)
            obstacle.transform.position = new Vector3(_spawnX, yPosObstacle, 0);

        float yPosCoin = _rng.Range(_minY, _maxY);
        var coin = ObjectPoolRx.Instance.Get(_coinPrefab);
        if (coin != null)
            coin.transform.position = new Vector3(_spawnX, yPosCoin, 0);
    }
}