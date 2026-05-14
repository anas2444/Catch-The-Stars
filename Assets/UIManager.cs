using UnityEngine;
using TMPro; // needed to use TextMeshPro text in code
public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    // Drag your text objects into these slots in the Inspector
    public TMP_Text scoreText;
    public TMP_Text missesText;
    public TMP_Text finalScoreText;
    public GameObject gameOverPanel;
   
    void Awake()
    {
        instance = this;
    }
    // Called by GameManager when score changes
    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }
    // Called by GameManager when a star is missed
    public void UpdateMisses(int misses, int max)
    {
        missesText.text = "Misses: " + misses + "/" + max;
    }
    // Called by GameManager when the game ends
    public void ShowGameOver(int finalScore)
    {
        gameOverPanel.SetActive(true); // make it visible
        finalScoreText.text = "Final Score: " + finalScore;
    }
}