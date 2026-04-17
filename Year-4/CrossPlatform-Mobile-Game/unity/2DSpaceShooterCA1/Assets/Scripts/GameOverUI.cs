using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// This script controls the Game Over screen UI
// It displays the final score and allows returning to the main menu
public class GameOverUI : MonoBehaviour
{
    public TMP_Text scoreText; // Text reference for displaying score

    private void Start()
    {
        // Get final score from GameManager singleton
        if (GameManager.Instance != null)
        {
            scoreText.text = "Final Score: " + GameManager.Instance.FinalScore;
        }
    }

    public void ReturnToMainMenu()
    {
        // Load the Main Menu scene when button is pressed
        SceneManager.LoadScene("MainMenu");
    }
}
