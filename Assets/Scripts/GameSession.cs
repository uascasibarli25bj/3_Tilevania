using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] Canvas UI;
    [SerializeField] TextMeshProUGUI bizitzakTestua;
    [SerializeField] TextMeshProUGUI puntuazioaTestua;
    [SerializeField] TextMeshProUGUI denboraTestua;

    [SerializeField] int jokalariBizitzak = 3;
    [SerializeField] UnityEngine.UI.Image[] hearts;

    bool gameIsOver = false;
    int puntuazioa = 0;
    int enemies = 0;

    float runTime = 0f;
    bool timerIsRunning = false;

    public static GameSession Instance;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        bizitzakTestua.text = jokalariBizitzak.ToString();
        puntuazioaTestua.text = "0";
    }

    public void Update()
    {
        if (timerIsRunning)
        {
            runTime += Time.deltaTime;
            denboraTestua.text = runTime.ToString("F2");
        }

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (currentSceneIndex == 4)
        {
            ResetGameSession();
        }
    }

    public void StartCrono()
    {
        runTime = 0f;
        timerIsRunning = true;
    }

    public void StopCrono()
    {
        timerIsRunning = false;
    }

    public float GetRunTime()
    {
        return runTime;
    }

    public void ProcessPlayerDeath()
    {
        if (jokalariBizitzak > 1)
        {
            TakeLife();
        }
        else
        {
            gameIsOver = true;
            jokalariBizitzak--;
            ResetGameSession();
        }
    }

    void TakeLife()
    {
        jokalariBizitzak--;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
        bizitzakTestua.text = jokalariBizitzak.ToString();
        Lifes(jokalariBizitzak);
    }

    public void Lifes(int actualLives)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < actualLives)
                hearts[i].enabled = true;
            else
                hearts[i].enabled = false;
        }
    }

    public int GetLives()
    {
        return jokalariBizitzak;
    }

    public int GetScore()
    {
        return puntuazioa;
    }

    void ResetGameSession()
    {
        BackgroundMusic.StopMusic();
        UI.gameObject.SetActive(false);
        GameSession.Instance.StopCrono();
        
        FindFirstObjectByType<EszenaIraunkorra>().ResetEszenaIraunkorra();

        SceneManager.LoadScene("EndScore");
    }

    public void AddToScore(int addToScore)
    {
        puntuazioa += addToScore;
        puntuazioaTestua.text = puntuazioa.ToString();
    }

    public void AddEnemie(int addToScore)
    {
        enemies += addToScore;
    }

    public int GetEnemies()
    {
        return enemies;
    }

    public bool IsGameOver()
    {
        return gameIsOver;
    }

    public void ResetAll()
    {
        jokalariBizitzak = 3;
        puntuazioa = 0;
        enemies = 0;

        runTime = 0f;
        timerIsRunning = false;
        gameIsOver = false;
    }

    public void DestroySession()
    {
        Destroy(gameObject);
    }
}
