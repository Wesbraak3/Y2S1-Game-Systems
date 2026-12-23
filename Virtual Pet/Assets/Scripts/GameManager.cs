using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public void LoadScene(Scene newScene) {
        SceneManager.LoadScene(newScene.name);   
    }
    public void LoadScene(string sceneName) {
        SceneManager.LoadScene(sceneName);
    }


    public void CloseApplication() {
        Application.Quit();
    }
}
