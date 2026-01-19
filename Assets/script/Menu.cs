using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Start is called before the first frame update
    public void OnClikHomer()
    {
        Debug.Log("Homer");
        SceneManager.LoadScene("Tp menu");
    }
    public void OnClikFlappy()
    {
        Debug.Log("Flappy");
        SceneManager.LoadScene("Flappy Menu");
    }
    public void OnClikExit()
    {
        //#if Unity_EDITOR
        //EditorApllication.isPlaying = false;
        Debug.Log("ByeBye");
        Application.Quit();
    }
}
