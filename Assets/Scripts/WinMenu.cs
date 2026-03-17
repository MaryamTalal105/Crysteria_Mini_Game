using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMenu : MonoBehaviour
{
    public void PlayAgain()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.RestartMusic();
        }

        SceneManager.LoadScene("MainScene");
    }

    public void BackToMenu()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.RestartMusic();
        }

        SceneManager.LoadScene("StartScene");
    }
}