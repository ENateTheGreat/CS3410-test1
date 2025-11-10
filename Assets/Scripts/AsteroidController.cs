/* Author: E. Nathan Lee 
 * Date: 11/9/2025
 * Description: Handles the asteroid movement, explosion, and scoring when destroyed
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidController : MonoBehaviour
{
    // interal variables
    public float speed = 1f;
    // external variables
    public GameObject explodePrefab;
    public gameController gc;

    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, 12f); // Cleanup to save memory
        gc = FindObjectOfType<gameController>(); // Assign gamecontroller
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(0, -1f, 0) * Time.deltaTime * speed); // Move downwards
    }

    public void DestroyAsteroid()
    {
        gc.IncrementScore(); // calling the score increment method in the game controller
        Destroy(gameObject); // Destroy the asteroid
        Instantiate(explodePrefab, transform.position, Quaternion.identity); // Show explosion animation
    }
}

