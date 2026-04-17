#if UNITY_ANDROID
using UnityEngine;
using GooglePlayGames;
using UnityEngine.SocialPlatforms;



// This script manages Google Play Games sign-in,
// leaderboard submission, and achievement unlocking
public class GooglePlayManager : MonoBehaviour
{
    public static GooglePlayManager Instance;

    private bool isSignedIn = false;

    private void Awake()
    {
        // Keep only one GooglePlayManager in the game
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeGooglePlay();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeGooglePlay()
    {
        // Enable Play Games logging during testing
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();

        // Try to sign the player in
        Social.localUser.Authenticate(success =>
        {
            isSignedIn = success;
            Debug.Log("Play Games sign in: " + success);
        });
    }

    public bool IsSignedIn()
    {
        return isSignedIn;
    }

    public void SubmitHighScore(long score)
    {
        if (!isSignedIn)
            return;

        Social.ReportScore(score, GPGSIds.leaderboard_highscore, success =>
        {
            Debug.Log("High score submitted: " + success);
        });
    }

    public void UnlockAchievement(string achievementId)
    {
        if (!isSignedIn)
            return;

        Social.ReportProgress(achievementId, 100.0f, success =>
        {
            Debug.Log("Achievement unlocked: " + achievementId + " success: " + success);
        });
    }

    public void UnlockReachWave3Achievement()
    {
        UnlockAchievement(GPGSIds.achievement_reach_wave_3);
    }

    public void UnlockFirstBossAchievement()
    {
        UnlockAchievement(GPGSIds.achievement_first_boss);
    }

    public void UnlockScore5000PointsAchievement()
    {
        UnlockAchievement(GPGSIds.achievement_score_5000_points);
    }

    public void UnlockCollect10PickupsAchievement()
    {
        UnlockAchievement(GPGSIds.achievement_collect_10_pickups);
    }

    public void ShowLeaderboard()
    {
        if (!isSignedIn)
            return;

        Social.ShowLeaderboardUI();
    }

    public void ShowAchievements()
    {
        if (!isSignedIn)
            return;

        Social.ShowAchievementsUI();
    }
}

#endif