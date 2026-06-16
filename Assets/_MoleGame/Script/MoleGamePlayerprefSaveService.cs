using UnityEngine;

public class MoleGamePlayerprefSaveService: IMoleGameSaveService
{

    const string c_PlayerPrefKey = "HighScore";

    public int Load()
    {
        return PlayerPrefs.GetInt(c_PlayerPrefKey, 0);
    }

    public void Save(int highScore)
    {
        PlayerPrefs.SetInt(c_PlayerPrefKey, highScore);
        PlayerPrefs.Save();
    }
}
