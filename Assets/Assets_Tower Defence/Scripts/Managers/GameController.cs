using UnityEngine;
using UnityEngine.SceneManagement; 

public class GameController : MonoBehaviour
{
    [SerializeField] private string levelSelectionSceneName = "LevelSelection"; 
	[SerializeField] private string mainMenuSceneName = "MainMenu";

    public void LoadLevelSelection()
    {
        Debug.Log("Loading Level Selection Scene...");
        
        SceneManager.LoadScene(levelSelectionSceneName);
    }

// New function for your Pause Menu button
    public void LoadMainMenu()
    {
        Debug.Log("Loading Main Menu Scene...");
        
        // Optional but recommended: Unpause time when returning to the main menu
        Time.timeScale = 1f; 
        
        SceneManager.LoadScene(mainMenuSceneName);
    }
	
    public void QuitGame()
    {
        Debug.Log("Game is exiting...");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}