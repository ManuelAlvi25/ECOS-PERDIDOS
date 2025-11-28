using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;
    public TextMeshProUGUI scoreText;
    public GameObject GameOverPanel;

    int score;
    bool gameOver;

    void Awake() { Instance = this;}
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score= 0;
        GameOverPanel.SetActive(false);
        UpdateUI();
        
    }
    public void AddScore(int value){
        if(gameOver) return;
        score += value;
        UpdateUI();
    }

    void UpdateUI(){
        scoreText.text = score.ToString();
    }

    public void GameOver(){
        gameOver = true;
        GameOverPanel.SetActive(true);

    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
           SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
