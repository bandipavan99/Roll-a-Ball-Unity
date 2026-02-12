using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject gameOverPanel;          // Assign your panel (with CanvasGroup for fade)
    public TextMeshProUGUI scoreText;         // Assign TMP score text inside panel
    public CanvasGroup gameOverCanvasGroup;   // Add CanvasGroup component to GameOverPanel and assign

    [Header("Audio")]
    public AudioSource bgMusic;               // Drag your background music AudioSource here

    // Call this before GameOver to set score text
    public void ShowScore(float score)
    {
        scoreText.text =
            "<size=80%><color=#FFD600>SCORE:</color></size> <b><color=#FFC107>" +
            Mathf.FloorToInt(score).ToString() + "</color></b>";
    }

    public void GameOver()
    {
        // stop background music when game ends
        if (bgMusic != null)
            bgMusic.Stop();                   // stops playback immediately [web:110]

        Time.timeScale = 0f;
        StartCoroutine(FadeInPanel());
    }

    // Fade in the Game Over panel for a smooth effect
    IEnumerator FadeInPanel()
    {
        gameOverPanel.SetActive(true);
        gameOverCanvasGroup.alpha = 0;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 2;  // seconds for fade-in
            gameOverCanvasGroup.alpha = Mathf.Lerp(0, 1, t);
            yield return null;
        }
        gameOverCanvasGroup.alpha = 1;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        // start music again for new run
        if (bgMusic != null)
            bgMusic.Play();                   // restarts clip from beginning [web:113]

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
