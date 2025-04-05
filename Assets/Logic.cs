using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; //This is for the UI Compononts

public class Logic : MonoBehaviour {
    public int playerScore;
    public Text scoreText; //Works bercause of the reference
    public GameObject gameOverScreen;

    [ContextMenu("Increase Score")] //For testin in the three dots
    public void addScore(int scoreToAdd) {
        playerScore = playerScore + scoreToAdd;
        scoreText.text = playerScore.ToString();
    }

    public void restartGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver() {
        gameOverScreen.SetActive(true);
    }
}