using GGMLib.EventChannelSystem;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreTxt;
    public static ScoreManager Instance { get; private set; }

    private int currentScore = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void Start()
    {
        UpdateScore();
    }

    public void AddScore(int addScore)
    {
        currentScore += addScore;
        UpdateScore();
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    private void UpdateScore()
    {
        scoreTxt.text = $"{currentScore}";
    }
}
