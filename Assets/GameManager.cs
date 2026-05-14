using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int Score = 0;
    public int Misses = 0;
    public int MaxMisses = 3;
    public bool IsGameOver = false;
    public AudioClip catchSound;
    public AudioClip missSound;
    private AudioSource audioSource;
    void Awake()
    {
        instance = this;
        audioSource = GetComponent<AudioSource>();
    }
    public void StarCought()
    {
        if (IsGameOver) return;
        Score += 10;
        audioSource.PlayOneShot(catchSound);
        UIManager.instance.UpdateScore(Score);
    }
    public void StarMisses()
    { 
        if (IsGameOver) return;
        Misses++;
        audioSource.PlayOneShot(missSound);
        UIManager.instance.UpdateMisses(Misses, MaxMisses);
        if (Misses >= MaxMisses)
        {
            IsGameOver = true;
            EndGame();
        }
    }
    void EndGame()
    {
        IsGameOver = true;
        UIManager.instance.ShowGameOver(Score);
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}


