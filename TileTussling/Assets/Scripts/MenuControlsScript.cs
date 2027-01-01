using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuControlsScript : MonoBehaviour
{
    public static MenuControlsScript Instance;
    [SerializeField] GameObject YouWin;
    [SerializeField] GameObject YouLose;
    [SerializeField] GameObject MainMenuButton;
    [SerializeField] GameObject RestartButton;
    [SerializeField] GameObject NextLevelButton;
    [SerializeField] GameObject DialogBoxStuff;
    [SerializeField] TMP_Text dialogHolder;
    [SerializeField] Animator knightAnimator;
    public bool gameEnded = false;
    public static bool ranDialogAlready;
    private int dialogIndex;
    [SerializeField] float dialogSpeed;
    private bool clickedDialog;
    // public bool runningDialog;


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
        DialogBoxStuff.SetActive(false);
    }

    public void OpenDialogBox(List<string> dialog)
    {
        DialogBoxStuff.SetActive(true);
        gameEnded = true;
        StartCoroutine(RunDialog(dialog));
    }

    public IEnumerator RunDialog(List<string> dialog)
    {
        yield return null;

        while(dialogIndex < dialog.Count)
        {
            if(dialogIndex % 2 == 0)
            {
                while(dialogHolder.text != dialog[dialogIndex])
                {
                    if(!clickedDialog)
                    {
                        yield return new WaitForSeconds(dialogSpeed);
                        dialogHolder.text += dialog[dialogIndex][dialogHolder.text.Length];
                    }
                    else
                        dialogHolder.text = dialog[dialogIndex];
                }
                clickedDialog = false;

                while(!clickedDialog)
                {
                    yield return null;
                }

            }
            else
                knightAnimator.SetTrigger(dialog[dialogIndex]);
            
            
            dialogHolder.text = "";
            clickedDialog = false;
            dialogIndex++;
        }

        gameEnded = false;
        ranDialogAlready = true;
        DialogBoxStuff.SetActive(false);
    }

    public void ClickDialog()
    {
        clickedDialog = true;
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
