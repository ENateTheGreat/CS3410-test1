/* Author: E. Nathan Lee 
 * Date: 11/9/2025
 * Description: Handles the player operations such as movement, shooting, and collision. This also includes the loss condition.
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerController : MonoBehaviour
{
    // Internal variables
    private Rigidbody2D rb;
    public float shootTime = 0.25f;
    private float nextShotAt = 0f;
    // External variables
    public GameObject explodePrefab;
    public GameObject bulletPrefab;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // rb init 
    }

    // Update is called once per frame
    void Update()
    {
        float r = Input.GetAxisRaw("Horizontal") * -1; // Invert to match rotation direction
        Vector3 rotation = new Vector3(0, 0, r); // transform rotation vector
        rb.transform.Rotate(rotation); // Apply rotation to player

        if (Input.GetButton("Jump") && Time.time > nextShotAt) // Pacing function for shooting
        {
            Shoot();
            nextShotAt = Time.time + shootTime;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) // Collision detection and loss detection
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            gameObject.SetActive(false);
            Instantiate(explodePrefab, transform.position, Quaternion.identity);  // Show explosion animation
            lose();
        }
    }

    void Shoot() // Shooting method for instantiating bullets
    {
        Vector3 muzzle = transform.position + transform.up * 1f;
        var bullet = Instantiate(bulletPrefab, muzzle, transform.rotation);
        bullet.GetComponent<Rigidbody2D>().velocity = transform.up * 10f;
    }

    void lose() // loss method to call the game controller's game over method
    {
        var gc = FindObjectOfType<gameController>();
        gc.gameOver();
    }
}
