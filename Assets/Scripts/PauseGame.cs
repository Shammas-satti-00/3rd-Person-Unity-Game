using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseGame : MonoBehaviour
{
    public bool gamePaused = false;
    public AudioSource levelMusic;
    public GameObject pauseMenu;
    public AudioSource pauseJingle;

    void Start()
    {
        // Keep the cursor unlocked and visible when the game starts
        KeepCursorUnlocked(true);
    }

    void Update()
    {
        if (Input.GetButtonDown("Cancel")) // usually ESC
        {
            if (!gamePaused)
                Pause();
            else
                ResumeGame();
        }

        // Continuously ensure cursor state if needed
        KeepCursorUnlocked(true);
    }

    public void Pause()
    {
        pauseJingle?.Play();
        Time.timeScale = 0f;
        gamePaused = true;
        KeepCursorUnlocked(true);
        levelMusic?.Pause();
        pauseMenu?.SetActive(true);
        Debug.Log("[PauseGame] Game Paused");
    }

    public void ResumeGame()
    {
        pauseMenu?.SetActive(false);
        levelMusic?.UnPause();
        gamePaused = false;
        Time.timeScale = 1f;
        KeepCursorUnlocked(true); // or set to false if you want to lock it during gameplay
        Debug.Log("[PauseGame] Game Resumed");
    }

    public void RestartLevel()
    {
        Debug.Log("[PauseGame] Restarting Level...");
        ResumeGame();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu()
    {
        Debug.Log("[PauseGame] Returning to Main Menu...");
        ResumeGame();
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Debug.Log("[PauseGame] Quitting Game...");
        ResumeGame();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>
    /// Keeps the cursor unlocked and visible (use true to force visible, false to hide and lock)
    /// </summary>
    /// <param name="keepVisible">If true, unlock and show the cursor; if false, hide and lock it.</param>
    public void KeepCursorUnlocked(bool keepVisible)
    {
        if (keepVisible)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
