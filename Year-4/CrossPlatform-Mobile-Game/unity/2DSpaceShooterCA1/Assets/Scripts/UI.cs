using UnityEngine;
using TMPro;

// This script controls the ingame UI
// It displays player HP, current wave, and score
public class UI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text hpText;
    public TMP_Text waveText;
    public TMP_Text scoreText;

    [Header("Targets")]
    public Health playerHealth; // Reference to player's Health component

    private void OnEnable()
    {
        // Subscribe to ScoreChanged event so UI updates only when score changes
        GameManager.Instance.ScoreChanged += OnScoreChanged;
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks 
        GameManager.Instance.ScoreChanged -= OnScoreChanged;
    }

    private void Start()
    {
        // Initialize score text at start
        OnScoreChanged(GameManager.Instance.Score);
    }

    private void Update()
    {
        // Update HP display
        hpText.text = "HP " + playerHealth.currentHp + " / " + playerHealth.maxHp;

        // Update Wave display
        waveText.text = "Wave " + GameManager.Instance.CurrentWave;
    }

    private void OnScoreChanged(int newScore)
    {
        // This method is called only when score changes
        scoreText.text = "Score " + newScore;
    }
}
