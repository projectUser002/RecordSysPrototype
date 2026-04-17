using R3;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthRx : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int _maxHp = 100;
    [SerializeField] private int _lowHealthThreshold = 30;
    [SerializeField] private int _healAmount = 20;

    [Header("UI References")]
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _medkitText;
    [SerializeField] private Button _healButton;
    [SerializeField] private GameObject _warningPanel;
    [SerializeField] private GameObject _gameOverPanel;

    public ReactiveProperty<int> CurrentHp { get; private set; }
    public ReactiveProperty<int> Medkits { get; private set; }

    public ReadOnlyReactiveProperty<bool> CanHeal { get; private set; }
    public ReadOnlyReactiveProperty<bool> IsLowHealth { get; private set; }
    public ReadOnlyReactiveProperty<bool> IsDead { get; private set; }
    private ReplayManager _replayManager;

    private CompositeDisposable _disposables;

    private void Awake()
    {
        _replayManager = FindObjectOfType<ReplayManager>();
        _disposables = new CompositeDisposable();

        CurrentHp = new ReactiveProperty<int>(_maxHp);
        Medkits = new ReactiveProperty<int>(3);

        CanHeal = CurrentHp
            .CombineLatest(Medkits, (hp, kits) => hp < _maxHp && kits > 0)
            .ToReadOnlyReactiveProperty();

        IsLowHealth = CurrentHp
            .Select(hp => hp <= _lowHealthThreshold && hp > 0)
            .ToReadOnlyReactiveProperty();

        IsDead = CurrentHp
            .Select(hp => hp <= 0)
            .ToReadOnlyReactiveProperty();

        CurrentHp.Subscribe(hp => _hpText.text = $"HP: {hp}/{_maxHp}")
                 .AddTo(_disposables);

        Medkits.Subscribe(kits => _medkitText.text = $"Medkits: {kits}")
               .AddTo(_disposables);

        CanHeal.Subscribe(canHeal => _healButton.interactable = canHeal)
               .AddTo(_disposables);

        IsLowHealth.Subscribe(show => _warningPanel.SetActive(show))
                   .AddTo(_disposables);

        IsDead.Subscribe(dead => _gameOverPanel.SetActive(dead))
               .AddTo(_disposables);

        _healButton.onClick.AddListener(() =>
        {
            if (_replayManager != null && _replayManager.IsPlaying)
                return;

            if (CanHeal.CurrentValue)
            {
                if (_replayManager != null && !_replayManager.IsPlaying)
                {
                    _replayManager.RecordCommand(new HealCommand(_replayManager.CurrentTick, _healAmount));
                }
                CurrentHp.Value = Mathf.Min(CurrentHp.Value + _healAmount, _maxHp);
                Medkits.Value--;
            }
        });
    }

    public void TakeDamage(int damage)
    {
        if (_replayManager != null && !_replayManager.IsPlaying)
        {
            _replayManager.RecordCommand(new DamageCommand(_replayManager.CurrentTick, damage));
        }
        CurrentHp.Value = Mathf.Max(CurrentHp.Value - damage, 0);
    }

    public void AddMedkit(int amount = 1)
    {
        Medkits.Value += amount;
    }

    private void OnDestroy()
    {
        _disposables?.Dispose();
    }
}