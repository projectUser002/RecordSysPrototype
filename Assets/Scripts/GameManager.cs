using R3;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerRx : MonoBehaviour
{
    public ReactiveProperty<int> Score { get; private set; } = new(0);

    [SerializeField] private PlayerHealthRx _playerHealth;
    [SerializeField] private UIManagerRx _uiManager;

    private CompositeDisposable _disposables = new();
    private ReplayManager _replayManager;

    private void Start()
    {
        _replayManager = FindObjectOfType<ReplayManager>();

        _playerHealth.IsDead
            .Where(dead => dead)
            .Subscribe(_ =>
            {
                if (_replayManager == null || !_replayManager.IsPlaying)
                    RestartGame();
            })
            .AddTo(_disposables);

        Score.Subscribe(score => _uiManager.UpdateScore(score))
             .AddTo(_disposables);
    }

    public void AddScore(int value)
    {
        Score.Value += value;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        _disposables.Dispose();
    }
}