using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int totalCrystals = 5;

    public TextMeshProUGUI scoreText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateScore();

        if (AudioManager.instance != null)
        {
            if (!AudioManager.instance.musicSource.isPlaying)
            {
                AudioManager.instance.RestartMusic();
            }
        }
    }

    public void AddScore()
    {
        score++;
        UpdateScore();

        if (score >= totalCrystals)
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.winSound);
            }

            Invoke("LoadWinScene", 1.8f);
        }
    }
    void LoadWinScene()
    {
        SceneManager.LoadScene("WinScene");
    }

    void UpdateScore()
    {
        scoreText.text = "Crystals: " + score;
    }
}