#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class ResetSave
{
    [MenuItem("Tools/Reset Save")] // in editor directly
    public static void ResetSavedData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("Sauvegarde réinitialisée");
    }
}
#endif
