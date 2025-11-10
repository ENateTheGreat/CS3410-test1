/* Author: E. Nathan Lee 
 * Date: 11/9/2025
 * Description: Handles the bullet cleanup and collision detection with asteroids
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulletController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, 3f); // Cleanup to save memory
    }

    private void OnTriggerEnter2D(Collider2D collision) // collision detection with asteroids, calls asteroid destroy method
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            collision.GetComponent<AsteroidController>().DestroyAsteroid();
        }
    }
}
