using UnityEngine;
using UnityEngine.UI;  // UI Text を使う場合

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Text scoreText;    // 今のスコア表示用
    public Text bestText;     // ベストスコア表示用

    int score = 0;
    int bestScore = 0;

    const string BestScoreKey = "BestScore";

    void Awake()
    {
        // シーン内に1個だけにする
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // ベストスコアを読み込み（なければ0）
        bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        score = 0;
        UpdateUI();
    }

    public void AddScore(int add)
    {
        score += add;

        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt(BestScoreKey, bestScore);
            PlayerPrefs.Save();
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score.ToString();
        if (bestText != null)  bestText.text  = "Best: " + bestScore.ToString();
    }
}
