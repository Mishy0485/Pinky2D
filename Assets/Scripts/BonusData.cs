using System.Collections.Generic;
using UnityEngine;

// Each level is counting how many stars you are getting if it's better than the previous try
// then this class is updating the map esle nothing is done 

// In the lobby's script, we are updating the strings


// A class which never dies and make a save possible : fruits data
public static class BonusData
{
    // key : PlayerPrefs
    private static string Key(int levelIndex) => $"Level{levelIndex}";

    public static int GetStars(int LevelInndex)
    {
        return PlayerPrefs.GetInt(Key(LevelInndex));
    }

    public static void SetStar(int levelIndex, int value)
    {
        PlayerPrefs.SetInt(Key(levelIndex), value);
    }

    public static void UpdateSave(int levelIndex, int currentStarCollection)
    {
        Debug.Log(currentStarCollection);
        // if you gain more stars than the previous try update
        if (GetStars(levelIndex) < currentStarCollection)
        {
            Debug.Log("UpdateStars");
            SetStar(levelIndex, currentStarCollection);
            PlayerPrefs.Save();
        }
    }
}

