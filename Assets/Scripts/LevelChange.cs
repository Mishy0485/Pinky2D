using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Unity.Burst.Intrinsics.Arm;

public class LevelChange : MonoBehaviour
{
    [SerializeField] private StarManager stars;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        int level = SceneManager.GetActiveScene().buildIndex;

        BonusData.UpdateSave(level, stars.starCollection);
        Debug.Log("Collected : " + stars.starCollection);

        if (level != 6) { 
            SceneManager.LoadScene(level + 1); 
        }
        else { 
            Debug.Log(" Index = 6 "); 
        }
    }
}
