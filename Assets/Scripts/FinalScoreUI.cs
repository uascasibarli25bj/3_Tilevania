using TMPro;
using UnityEngine;

public class EndScoreUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI gameOverTestua1;
    [SerializeField] TextMeshProUGUI gameOverTestua2;
    [SerializeField] TextMeshProUGUI bizitzakTestua1;
    [SerializeField] TextMeshProUGUI bizitzakTestua2;
    [SerializeField] TextMeshProUGUI puntuazioTestua1;
    [SerializeField] TextMeshProUGUI puntuazioTestua2;
    [SerializeField] TextMeshProUGUI enemiesTestua1;
    [SerializeField] TextMeshProUGUI enemiesTestua2;
    [SerializeField] TextMeshProUGUI cronoTestua1;
    [SerializeField] TextMeshProUGUI cronoTestua2;

    bool gameOver;

    void Start()
    {
        gameOver = GameSession.Instance.IsGameOver();
        if (gameOver)
        {
            gameOverTestua1.text = "GAME OVER";
            gameOverTestua2.text = "GAME OVER";
        }

        else
        {
            gameOverTestua1.text = "YOU WIN!!!";
            gameOverTestua2.text = "YOU WIN!!!";
        }

        bizitzakTestua1.text = "" + GameSession.Instance.GetLives();
        bizitzakTestua2.text = "" + GameSession.Instance.GetLives();

        puntuazioTestua1.text = "" + GameSession.Instance.GetScore();
        puntuazioTestua2.text = "" + GameSession.Instance.GetScore();

        enemiesTestua1.text = "" + GameSession.Instance.GetEnemies();
        enemiesTestua2.text = "" + GameSession.Instance.GetEnemies();

        float time = GameSession.Instance.GetRunTime();
        cronoTestua1.text = ResetRunTime(time);
        cronoTestua2.text = ResetRunTime(time);
    }

    string ResetRunTime(float time)
    {
        int min = Mathf.FloorToInt(time / 60f);
        int seg = Mathf.FloorToInt(time % 60f);
        int mil = Mathf.FloorToInt((time * 1000) % 1000);

        return $"{min:00}:{seg:00}.{mil:000}";
    }
}
