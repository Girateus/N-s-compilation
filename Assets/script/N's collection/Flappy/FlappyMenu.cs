using UnityEngine;
using UnityEngine.SceneManagement;

public class FlappyMenu : MonoBehaviour
{
    // Start is called before the first frame update
    public void OnClikStart()
    {
        Debug.Log("start");
        SceneManager.LoadScene("Flappy");
    }
    public void OnClikExit()
    {
        //#if Unity_EDITOR
        //EditorApllication.isPlaying = false;
        Debug.Log("ByeBye");
        SceneManager.LoadScene("Main Menu");
    }
}
