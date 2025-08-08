using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTracker : MonoBehaviour
{
    void Start()
    {
        
        PlayerPrefs.SetString("LastLevel", SceneManager.GetActiveScene().name);
    }
}