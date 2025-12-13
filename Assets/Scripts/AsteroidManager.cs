using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the creation and tracking of asteroids within the game scene.
/// </summary>
/// <remarks><para> <see cref="AsteroidManager"/> is responsible for spawning a random number of asteroids at the
/// start of the game and whenever all asteroids have been destroyed. Asteroids are instantiated at random positions
/// within defined bounds, ensuring they do not spawn too close to the center of the play area. </para> <para> This
/// class maintains the current asteroid count and provides configuration options for the minimum and maximum number of
/// asteroids, as well as the spawn area limits. It is intended to be attached to a Unity GameObject. </para></remarks>
public class AsteroidManager : MonoBehaviour
{
    [Tooltip("The base asteroid prefab to instantiate.")]
    public GameObject baseAsteroid;
    [Tooltip("Minimum number of asteroids to spawn.")]
    public int asteroidsMin = 2;
    [Tooltip("Maximum number of asteroids to spawn.")]
    public int asteroidsMax = 8;
    [Tooltip("Maximum X coordinate for asteroid spawn positions.")]
    public float spawnMaxX = 10;
    [Tooltip("Maximum Y coordinate for asteroid spawn positions.")]
    public float spawnMaxY = 6;
    [Tooltip("Current number of active asteroids in the scene.")]
    public int currentAsteroids = 0;

    /// <summary>
    /// Creates initial asteroids when the game starts.
    /// </summary>
    void Start()
    {
        CreateAsteroids();
    }

    /// <summary>
    /// Updates the asteroid count and creates new asteroids if none remain.
    /// </summary>
    void Update()
    {
        if(currentAsteroids <= 0)
        {
            currentAsteroids = 0;
            CreateAsteroids();
        }
    }
    /// <summary>
    /// Creates a random number of asteroids within specified bounds and positions them away from the center.
    /// </summary>
    public void CreateAsteroids()
    {
        // Determine a random number of asteroids to create
        int total = Random.Range(asteroidsMin, asteroidsMax);
        for (int i = 0; i < total; i++)
        {
            Debug.Log("Instantiated asteroid number: " + i);
            // Generate a random position for the asteroid
            Vector3 posicion = new Vector3(Random.Range(-spawnMaxX, spawnMaxX), Random.Range(-spawnMaxY, spawnMaxY));

            // Ensure the asteroid spawns at a safe distance from the center
            if (Vector3.Distance(posicion, new Vector3(0, 0, 0)) > 3)
            {
                // Instantiate the asteroid and link it to this manager
                GameObject temp = Instantiate(baseAsteroid, posicion, Quaternion.identity);
                temp.GetComponent<AsteroidController>().manager = this;
            }
        }
    }
}
