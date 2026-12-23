using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject settingMenu;
    public GameObject controlsMenu;

    public void Start()
    {
        mainMenu.SetActive(true);
        settingMenu.SetActive(false);
        controlsMenu.SetActive(false);
    }
    public void playGame()
    {
        SceneManager.LoadScene("MainGame");
        Debug.Log("Time: " + Time.timeScale);
    }

    public void exitGame()
    {
        Application.Quit();
        Debug.Log("Exiting Game");
    }

    public void openSettings()
    {
        mainMenu.SetActive(false);
        settingMenu.SetActive(true);
    }

    public void exitSettings()
    {
        mainMenu.SetActive(true);
        settingMenu.SetActive(false);
    }

    public void openControls()
    {
        mainMenu.SetActive(false);
        controlsMenu.SetActive(true);
    }

    public void exitControls()
    {
        mainMenu.SetActive(true);
        controlsMenu.SetActive(false);
    }
}
