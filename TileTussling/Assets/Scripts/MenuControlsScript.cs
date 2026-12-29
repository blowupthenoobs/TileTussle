using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControlsScript : MonoBehaviour
{
    public static MenuControlsScript Instance;
    [SerializeField] GameObject YouWin;
    [SerializeField] GameObject YouLose;
    [SerializeField] GameObject MainMenuButton;
    [SerializeField] GameObject RestartButton;
    [SerializeField] GameObject NextLevelButton;
    public bool gameEnded = false;


    void Awake()
    {
        if(Instance != null)
            Destroy(gameObject);
        else
            Instance = this;

        Time.timeScale = 1;
        YouWin.SetActive(false);
        YouLose.SetActive(false);
        MainMenuButton.SetActive(false);
        RestartButton.SetActive(false);
        NextLevelButton.SetActive(false);
    }

    public void LoseGame()
    {
        Time.timeScale = 0;
        YouLose.SetActive(true);
        RestartButton.SetActive(true);
        MainMenuButton.SetActive(true);
        TileScript.clearTileEffects.Invoke();
        gameEnded = true;
    }

    public void WinGame()
    {
        Time.timeScale = 0;
        YouWin.SetActive(true);
        NextLevelButton.SetActive(true);
        MainMenuButton.SetActive(true);
        TileScript.clearTileEffects.Invoke();
        gameEnded = true;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("GameLevel");
    }

    public void ToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
