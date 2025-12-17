using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenu : MonoBehaviour
{    
    public void ResetGame()
    {
        if (GameSession.Instance != null)
        {
            GameSession.Instance.ResetAll();
            GameSession.Instance.DestroySession();
        }

        SceneManager.LoadScene("StartMenu");
    }
}
