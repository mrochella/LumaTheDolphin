using UnityEngine;
using UnityEngine.SceneManagement; 

public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuPanel; // The panel containing Resume/Quit buttons
    public GameObject pauseButton;    // The small button visible during gameplay

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;
        
        // Safety checks to prevent errors if you forgot to assign them
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(true);
    }

    public void PauseGame()
    {
        isPaused = true;
        
        // 1. Freeze the game time
        Time.timeScale = 0f;
        
        // 2. Show the menu, hide the pause button
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;

        // 1. Unfreeze the game time
        Time.timeScale = 1f;

        // 2. Hide the menu, show the pause button
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(true);
    }

    public void RestartLevel()
    {
        // 1. Unfreeze time before reloading, or the next scene starts frozen!
        Time.timeScale = 1f; 
        
        // 2. Reload the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Always unfreeze before leaving
        
        // Leave this empty until you make your Main Menu scene.
        // Later, change to: SceneManager.LoadScene("MainMenu");
        SceneManager.LoadScene("MainMenu");
        Debug.Log("Main Menu Button Clicked");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}