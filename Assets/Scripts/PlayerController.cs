using UnityEngine;
using R3;

public class PlayerControllerRx : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _upForce = 5f;
    [SerializeField] private float _gravity = -9.8f;

    [Header("Boundaries")]
    [SerializeField] private float _minY = -5f;
    [SerializeField] private float _maxY = 5f;

    private PlayerHealthRx _playerHealth;
    private GameManagerRx _gameManager;
    private ReplayManager _replayManager;

    private float _verticalVelocity;
    private bool _inputActive;

    private void Start()
    {
        _playerHealth = GetComponent<PlayerHealthRx>();
        _gameManager = FindObjectOfType<GameManagerRx>();
        _replayManager = FindObjectOfType<ReplayManager>();
    }

    private void Update()
    {
        if (_replayManager != null && _replayManager.IsPlaying)
            return;

        _inputActive = Input.GetKey(KeyCode.Space) || Input.touchCount > 0;
    }

    private void FixedUpdate()
    {
        if (_replayManager == null || !_replayManager.IsPlaying)
        {
            if (_inputActive)
            {
                ApplyInput(1f, Time.fixedDeltaTime);
                int currentTick = _replayManager != null ? _replayManager.CurrentTick : 0;
                _replayManager?.RecordCommand(new MoveCommand(currentTick, 1f));
            }
        }

        ApplyPhysics(Time.fixedDeltaTime);
    }

    public void ApplyInput(float input, float deltaTime)
    {
        if (input > 0f)
        {
            _verticalVelocity += _upForce * deltaTime;
        }
    }

    private void ApplyPhysics(float deltaTime)
    {
        _verticalVelocity += _gravity * deltaTime;
        Vector3 newPosition = transform.position + Vector3.up * _verticalVelocity * deltaTime;

        newPosition.y = Mathf.Clamp(newPosition.y, _minY, _maxY);
        transform.position = newPosition;

        if (transform.position.y <= _minY || transform.position.y >= _maxY)
            _verticalVelocity = 0f;

        if ((transform.position.y < _minY || transform.position.y > _maxY) &&
            (_replayManager == null || !_replayManager.IsPlaying))
        {
            _gameManager?.RestartGame();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_replayManager != null && _replayManager.IsPlaying)
            return;

        if (collision.CompareTag("Obstacle"))
        {
            _playerHealth?.TakeDamage(20);
            collision.gameObject.SetActive(false);
        }
        else if (collision.CompareTag("Coin"))
        {
            _playerHealth?.AddMedkit(1);
            _gameManager?.AddScore(1);
            collision.gameObject.SetActive(false);
        }
    }
}