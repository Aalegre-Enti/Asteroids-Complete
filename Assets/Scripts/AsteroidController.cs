using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior and lifecycle of an asteroid within the game, including initialization, collision handling,
/// and destruction logic.
/// </summary>
/// <remarks>The <see cref="AsteroidController"/> is responsible for assigning a random appearance to each
/// asteroid, managing its interactions with the player, and handling splitting and scoring when the asteroid is
/// destroyed. It interacts with the <see cref="AsteroidManager"/> to update the active asteroid count and with the game
/// manager to update the player's score. Attach this component to asteroid GameObjects to enable standard asteroid
/// behavior in the game.</remarks>
public class AsteroidController : MonoBehaviour
{
    public SpriteRenderer sr;
    [Tooltip("List of possible sprites for the asteroid.")]
    public List<Sprite> spriteOptions;
    [Tooltip("Reference to the AsteroidManager that manages this asteroid.")]
    public AsteroidManager manager;
    /// <summary>
    /// Initializes the asteroid by selecting a random sprite and updating the active asteroid count.
    /// </summary>
    /// <remarks>— This method increments the current asteroid count and assigns a randomly chosen sprite from
    /// the available options to the asteroid.</remarks>
    void Start()
    {
        // Increment the active asteroid count
        manager.currentAsteroids = manager.currentAsteroids + 1;

        // Select a random sprite for the asteroid
        sr = GetComponent<SpriteRenderer>();
        int chosen = Random.Range(0, spriteOptions.Count);
        sr.sprite = spriteOptions[chosen];
    }

    /// <summary>
    /// Destroys the asteroid and updates the game state accordingly.
    /// </summary>
    /// <remarks>If the asteroid's size is greater than a threshold, splits it into two smaller asteroids at
    /// the same position and orientation.  Decrements the active asteroid count and increases the player's score.
    /// </remarks>
    public void Kill()
    {
        // Check if the asteroid is large enough to split
        if (transform.localScale.x > 0.25f)
        {
            // Create two smaller asteroids
            GameObject asteroid1 = Instantiate(manager.baseAsteroid, transform.position, transform.rotation);
            // Link the manager to the new asteroid
            asteroid1.GetComponent<AsteroidController>().manager = manager;
            // Scale down the new asteroid
            asteroid1.transform.localScale = transform.localScale * 0.5f;

            GameObject asteroid2 = Instantiate(manager.baseAsteroid, transform.position, transform.rotation);
            asteroid2.GetComponent<AsteroidController>().manager = manager;
            asteroid2.transform.localScale = transform.localScale * 0.5f;
        }
        // Update the asteroid count and player score
        manager.currentAsteroids = manager.currentAsteroids - 1;
        GameManager.instance.score = GameManager.instance.score + 100;
        // Destroy this asteroid
        Destroy(gameObject);
    }
    /// <summary>
    /// Kill the player on collision with the asteroid.
    /// </summary>
    /// <param name="collision">The Collider2D that triggered the event.</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            collision.GetComponent<CharacterController>().Kill();
        }
    }
}
