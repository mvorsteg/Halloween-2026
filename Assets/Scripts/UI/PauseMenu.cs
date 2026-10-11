using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Runtime.CompilerServices;
using System;
public class PauseMenu : MonoBehaviour
{
    public enum MenuMode
    {
        Unpaused,
        PauseMenu,
        Inventory,
        Settings
    }

    [SerializeField]
    private GameObject pauseMenu, inventoryMenu, settingsMenu;
    private bool isPaused;

    private static PauseMenu instance;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {
        ResumeGame();
    }

    public static void TogglePause()
    {
        if (instance.isPaused)
        {
            instance.ResumeGame();
        }
        else
        {
            instance.PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;

        SwitchToMenu(MenuMode.PauseMenu);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SwitchToMenu(MenuMode.Unpaused);
    }

    public void OnResumeClicked()
    {
        ResumeGame();
    }

    public void OnInventoryClicked()
    {
        SwitchToMenu(MenuMode.Inventory);
    }

    public void OnSettingsClicked()
    {
        SwitchToMenu(MenuMode.Settings);
    }

    public void OnReturnToMenuClicked()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void OnBackButtonClicked()
    {
        SwitchToMenu(MenuMode.PauseMenu);
    }

    public void OnExitToDesktopClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void SwitchToMenu(MenuMode mode)
    {
        switch (mode)
        {
            case MenuMode.Unpaused:
                {
                    pauseMenu.gameObject.SetActive(false);
                    inventoryMenu.gameObject.SetActive(false);
                    settingsMenu.gameObject.SetActive(false);
                }
                break;
            case MenuMode.PauseMenu:
                {
                    pauseMenu.gameObject.SetActive(true);
                    inventoryMenu.gameObject.SetActive(false);
                    settingsMenu.gameObject.SetActive(false);
                }
                break;
            case MenuMode.Inventory:
                {
                    pauseMenu.gameObject.SetActive(false);
                    inventoryMenu.gameObject.SetActive(true);
                    settingsMenu.gameObject.SetActive(false);
                }
                break;
            case MenuMode.Settings:
                {
                    pauseMenu.gameObject.SetActive(false);
                    inventoryMenu.gameObject.SetActive(false);
                    settingsMenu.gameObject.SetActive(true);
                }
                break;
        }
    }
}