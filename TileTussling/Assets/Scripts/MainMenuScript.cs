using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("GameLevel");
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        //In unity
            UnityEditor.EditorApplication.isPlaying = false;
        #elif UNITY_WEBGL
        //In WEBGL build
            Application.OpenURL("https://blowupthenoobs.itch.io");
        #else
        //In windows/mac/linux build
            Application.Quit();
        #endif
    }
}
