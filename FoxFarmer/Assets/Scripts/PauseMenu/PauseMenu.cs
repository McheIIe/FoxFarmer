using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject settingsMenu;
    public GameObject controlsMenu;

    void Start()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(false);
        controlsMenu.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(settingsMenu.activeSelf)
            {
                closeSettings();
            } else
            {
                pauseMenu.SetActive(!pauseMenu.activeSelf);
                if (pauseMenu.activeSelf == true)
                {
                    Time.timeScale = 0;
                }
                else
                {
                    Time.timeScale = 1;
                }
                Debug.Log("Time: " + Time.timeScale);
            }
        }
    }

    public void resumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
        Debug.Log("Time: " + Time.timeScale);
    }

    public void quitGame()
    {
        Application.Quit();
        Debug.Log("Qutting Game");
    }

    public void openMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1;
        Debug.Log("Time: " + Time.timeScale);
    }

    public void openSettingsMenu()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    public void closeSettings()
    {
        pauseMenu.SetActive(true);
        settingsMenu.SetActive(false);
    }

    public void OpenPauseMenuyWithButton()
    {
        pauseMenu.SetActive(!pauseMenu.activeSelf);
        if (pauseMenu.activeSelf)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
        Debug.Log("Time: " + Time.timeScale);
    }

    public void openControlsMenu()
    {
        pauseMenu.SetActive(false);
        controlsMenu.SetActive(true);
    }

    public void closeControls()
    {
        pauseMenu.SetActive(true);
        controlsMenu.SetActive(false);
    }
}
