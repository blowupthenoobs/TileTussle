using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] List<MapItem> maps = new List<MapItem>();
    public static List<MapItem> mapList;
    private static int currentMapIndex = -1;

    void Awake()
    {
        currentMapIndex = -1;
        if(mapList == null)
            mapList = maps;
    }

    public void SelectLevel(int index)
    {
        MenuControlsScript.ranDialogAlready = false;
        currentMapIndex = index;
        TileManagerScript.mapData = mapList[currentMapIndex];
        SceneManager.LoadScene("GameLevel");
    }

    public static void SetNextLevel()
    {
        MenuControlsScript.ranDialogAlready = false;
        currentMapIndex++;
        TileManagerScript.mapData = mapList[currentMapIndex];
        SceneManager.LoadScene("GameLevel");
    }

    public void StartGame()
    {
        SelectLevel(0);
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
