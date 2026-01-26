using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Startgame : MonoBehaviour
{
    // Start is called before the first frame update
    public void OnClikStart()
    {
        Debug.Log("start");
        SceneManager.LoadScene("Ninja run");
    }
    public void OnClikExit()
    {
        //#if Unity_EDITOR
        //EditorApllication.isPlaying = false;
        Debug.Log("ByeBye");
        SceneManager.LoadScene("Main Menu");
    }

}
