using UnityEngine;
using UnityEngine.SceneManagement;

// This script controls the Main Menu UI
// It loads the main Game scene when Start is pressed
public class MainMenuUI : MonoBehaviour
{
    public string gameSceneName = "Game"; 

    public void StartGame()
    {
        // Reset time scale 
        Time.timeScale = 1f;

        // Load the selected game scene
        SceneManager.LoadScene(gameSceneName);
    }

    public void ShowLeaderboard()
    {

        #if UNITY_ANDROID
        GooglePlayManager.Instance.ShowLeaderboard();
        #endif

    }

    public void ShowAchievements()
    {

        #if UNITY_ANDROID
        GooglePlayManager.Instance.ShowAchievements();
        #endif

    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
