using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Call this from the Start button
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene"); // use your gameplay scene name
    }
}
