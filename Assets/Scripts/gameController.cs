/* Author: E. Nathan Lee 
 * Date: 11/9/2025
 * Description: Handles core game functions: spawning asteroids, scoring, and game win/lose conditions
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class gameController : MonoBehaviour
{
    // Internal variables
    private float spawnTime = 1f;
    private float spawnDelay = 0f;
    private int score = 0;
    // External variables
    public Transform asteroidPrefab;
    public TMP_Text scoreText;
    public TMP_Text loseText;
    public Button restartButton;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("Spawn", spawnDelay, spawnTime); // Spawn asteroids at regular intervals - no delay
        // UI init
        scoreText.text = score.ToString(); 
        loseText.text = "";
        restartButton.gameObject.SetActive(false);
    }

    void Spawn() // Asteroid spawn method using random side selection and direction calculation
    {
        Vector2 x = GetRandomSide();
        Vector2 direction = (x).normalized;
        Transform asteroid = Instantiate(asteroidPrefab, x, Quaternion.identity);
        asteroid.up = direction;
        transform.position += (Vector3)(direction * 1 * Time.deltaTime);
    }

    Vector2 GetRandomSide() // Random side selection for asteroid spawn
    {
        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0: // Top
                return new Vector2(Random.Range(-12f, 12f), 6f);
            case 1: // Bottom
                return new Vector2(Random.Range(-12f, 12f), -6f);
            case 2: // Left
                return new Vector2(-12f, Random.Range(-6f, 6f));
            case 3: // Right
                return new Vector2(12f, Random.Range(-6f, 6f));
        }
        return Vector2.zero; // Fallback (should not reach here)
    }

    public void IncrementScore() // Score increment method 
    {
        score += 1;
        scoreText.text = score.ToString();
    }

    public void gameOver() // Game over method
    {
        restartButton.gameObject.SetActive(true);
        loseText.text = "Game Over! Final Score: " + score.ToString();
        scoreText.text = "";
    }

    public void RestartGame() // Restart button method 
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}

