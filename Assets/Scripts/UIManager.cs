using TMPro;
using UnityEngine;

public class UIManagerRx : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;

    public void UpdateScore(int score)
    {
        _scoreText.text = $"Score: {score}";
    }
}