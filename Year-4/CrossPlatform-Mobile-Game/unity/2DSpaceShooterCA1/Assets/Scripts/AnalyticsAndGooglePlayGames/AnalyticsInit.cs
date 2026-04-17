using UnityEngine;
using GameAnalyticsSDK;


 // Initializes GameAnalytics once


public class AnalyticsInit : MonoBehaviour
{
    private static AnalyticsInit instance;

    private void Awake()
    {
        GameAnalytics.Initialize();
    }
}