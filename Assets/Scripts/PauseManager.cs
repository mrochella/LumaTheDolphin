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
        // Ensure the game starts unpaused and the menu is hidden
        Time.timeScale = 1f;
        pauseMenuPanel.SetActive(false);
        pauseButton.SetActive(true);
    }

    public void PauseGame()
    {
        isPaused = true;
        
        // 1. Freeze the game time
        Time.timeScale = 0f;
        
        // 2. Show the menu, hide the pause button
        pauseMenuPanel.SetActive(true);
        pauseButton.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;

        // 1. Unfreeze the game time
        Time.timeScale = 1f;

        // 2. Hide the menu, show the pause button
        pauseMenuPanel.SetActive(false);
        pauseButton.SetActive(true);
    }
    public void RestartLevel()
    {
        // 1. Important: Unfreeze time before reloading, or the next scene starts frozen!
        Time.timeScale = 1f; 
        
        // 2. Reload the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}