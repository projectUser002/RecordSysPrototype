using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ReplayManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int _tickRate = 50;

    [Header("UI Buttons")]
    [SerializeField] private Button _recordStartButton;
    [SerializeField] private Button _recordStopButton;
    [SerializeField] private Button _replayPlayButton;

    private CommandRecorder _recorder;
    private ReplayPlayer _player;
    private IRng _rng;
    public int CurrentTick { get; private set; }
    public bool IsPlaying => _player != null && _player.IsPlaying;

    private static ReplayData _pendingReplayData;

    private void Awake()
    {
        _recorder = new CommandRecorder();
        _player = new ReplayPlayer();

        // Инициализируем RNG сразу
        int seed = Random.Range(0, int.MaxValue);
        _rng = new UnityRng(seed);
    }

    private void Start()
    {
        if (_pendingReplayData != null)
        {
            _player.Load(_pendingReplayData);
            _rng = new UnityRng(_pendingReplayData.Seed);
            _player.Play();
            _pendingReplayData = null;
            Debug.Log($"Replay started automatically with seed {_player.ReplayData.Seed}");
            return;
        }

        _recordStartButton.onClick.AddListener(StartRecording);
        _recordStopButton.onClick.AddListener(StopRecording);
        _replayPlayButton.onClick.AddListener(PlayLastReplay);
    }

    private void FixedUpdate()
    {
        CurrentTick++;
        if (_recorder.IsRecording)
        {
            _recorder.UpdateTick(CurrentTick);
        }

        if (_player.IsPlaying)
        {
            _player.UpdateTick(CurrentTick);
        }
    }

    public void StartRecording()
    {
        _recorder.StartRecording(_tickRate, _rng.Seed);
        Debug.Log($"Recording started with seed: {_rng.Seed}");
    }

    public void StopRecording()
    {
        _recorder.StopRecording();
        var data = _recorder.GetReplayData();
        _player.Load(data);
        Debug.Log($"Recording stopped. Commands: {data.Commands.Count}");
    }

    public void PlayLastReplay()
    {
        if (_player.ReplayData == null)
        {
            Debug.LogWarning("No replay data to play.");
            return;
        }

        _pendingReplayData = _player.ReplayData;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RecordCommand(ICommand command)
    {
        _recorder.Record(command);
    }

    public IRng GetRng() => _rng;
}