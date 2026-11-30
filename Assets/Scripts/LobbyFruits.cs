using TMPro;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyFruits : MonoBehaviour
{
    [SerializeField] private int Stars = 1;
    [SerializeField] private int levelIndex;
    [SerializeField] TMP_Text StarText;

    private void Start()
    {   
        StarText.text = $"{BonusData.GetStars(levelIndex)}/{Stars}";
    }
}
