using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuHandler : MonoBehaviour
{

    public void GoSelect()
    {
        SceneManager.LoadScene("SelectPlayMode");
    }

    public void GoScape()
    {
        SceneManager.LoadScene("ScapeRoom");
    }

    public void GoScan()
    {
        SceneManager.LoadScene("ScanGameScene");
    }

    public void GoCredits()
    {
        SceneManager.LoadScene("Credits");
    }

    public void GoMainScene()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
