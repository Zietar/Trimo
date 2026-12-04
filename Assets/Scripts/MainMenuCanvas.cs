using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuCanvas : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject itchQuit;

    public void NewGameButton()
    {
        SceneManager.LoadScene("Valley");
    }
    public void QuitButton()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;

        #elif UNITY_WEBGL
                            mainMenuCanvas.SetActive(false);
                            itchQuit.SetActive(true);

        #else
                            Application.Quit();
        #endif
    }
}
