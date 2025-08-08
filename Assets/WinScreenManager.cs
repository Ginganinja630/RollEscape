using UnityEngine;

public class WinScreenManager : MonoBehaviour
{
    public void QuitGame()
    {
        Debug.Log("Quitting Game...");

#if UNITY_EDITOR
        // Only use this inside the editor — wrap it in its own using statement
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}