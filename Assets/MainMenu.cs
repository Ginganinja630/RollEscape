using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject resumeButton;

    void Start()
    {
        
        if (!PlayerPrefs.HasKey("LastLevel"))
            resumeButton.SetActive(false);
    }

    public void StartGame()
    {
        
        SceneManager.LoadScene("Tutorial");

       
        PlayerPrefs.SetString("LastLevel", "Tutorial");
    }

    public void ResumeLastLevel()
    {
        
        string lastLevel = PlayerPrefs.GetString("LastLevel", "Tutorial");
        SceneManager.LoadScene(lastLevel);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}