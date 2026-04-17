using System;

/*
 * Stores the data that is written to and read from the JSON save file
 * This is plain data only with no gameplay logic inside
 */

[Serializable]
public class SaveData
{
    public int highScore;
    public int bestWave;
    public int totalKills;
    public int totalPickupsCollected;
    public int totalSessionsPlayed;
    public int totalShotsFired;
    public int totalShotsHit;
}