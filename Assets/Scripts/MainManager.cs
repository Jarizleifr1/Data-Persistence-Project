using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text BestScoreText;
    public GameObject GameOverText;

    public TMP_InputField NameInputField;
    public Button StartButton;

    private bool m_Started = false;
    private int m_Points = 0;
    private bool m_GameOver = false;

    private int m_BestScore = 0;
    private string m_BestPlayerName = "Name";
    private string m_CurrentPlayerName = "";

    public bool IsGameActive
    {
        get { return m_Started && !m_GameOver; }
    }

    void Start()
    {
        LoadBestScore();

        ScoreText.text = $"Score : {m_Points}";
        BestScoreText.text = $"Best Score : {m_BestPlayerName} : {m_BestScore}";
        GameOverText.SetActive(false);

        if (NameInputField != null)
        {
            NameInputField.gameObject.SetActive(true);
            NameInputField.text = "";
            NameInputField.ActivateInputField();
        }

        if (StartButton != null)
        {
            StartButton.gameObject.SetActive(true);
        }

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };

        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                Brick brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    void Update()
    {
        if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    public void StartGame()
    {
        if (m_Started)
            return;

        if (NameInputField == null)
            return;

        string enteredName = NameInputField.text.Trim();

        if (string.IsNullOrWhiteSpace(enteredName))
            return;

        m_CurrentPlayerName = enteredName;

        NameInputField.gameObject.SetActive(false);

        if (StartButton != null)
        {
            StartButton.gameObject.SetActive(false);
        }

        m_Started = true;

        float randomDirection = Random.Range(-1.0f, 1.0f);
        Vector3 forceDir = new Vector3(randomDirection, 1, 0);
        forceDir.Normalize();

        Ball.transform.SetParent(null);
        Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : {m_Points}";

        if (m_Points > m_BestScore)
        {
            m_BestScore = m_Points;
            m_BestPlayerName = m_CurrentPlayerName;

            BestScoreText.text = $"Best Score : {m_BestPlayerName} : {m_BestScore}";
            SaveBestScore();
        }
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);
    }

    void SaveBestScore()
    {
        PlayerPrefs.SetInt("BestScore", m_BestScore);
        PlayerPrefs.SetString("BestPlayerName", m_BestPlayerName);
        PlayerPrefs.Save();
    }

    void LoadBestScore()
    {
        m_BestScore = PlayerPrefs.GetInt("BestScore", 0);
        m_BestPlayerName = PlayerPrefs.GetString("BestPlayerName", "Name");
    }
}
