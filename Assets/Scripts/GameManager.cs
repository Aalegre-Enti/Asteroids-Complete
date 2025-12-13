using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the overall state and flow of the game, including starting the game and tracking player lives and score.
/// </summary>
/// <remarks><para> <see cref="GameManager"/> provides a central point of control for game state management. It
/// exposes static access via the <see cref="instance"/> field, allowing other components to interact with the game
/// manager globally. </para> <para> This class is typically attached to a persistent GameObject in the scene to
/// maintain game state across gameplay sessions. </para></remarks>
public class GameManager : MonoBehaviour
{
    [Tooltip("Singleton instance of the GameManager for global access.")]
    public static GameManager instance;

    [Tooltip("Reference to the main game object to activate when the game starts.")]
    public GameObject game;

    [Tooltip("Number of lives the player starts with.")]
    public int lifes = 3;
    [Tooltip("Player's current score.")]
    public int score = 0;

    /// <summary>
    /// Initializes the GameManager instance and pauses the game at startup.
    /// </summary>
    void Awake()
    {
        // Set the singleton instance
        instance = this;
        // Pause the game initially
        Time.timeScale = 0;
    }
    /// <summary>
    /// Starts the game by activating the game object and resuming time progression.
    /// </summary>
    /// <remarks>Call this method to begin gameplay or resume the game after it has been paused. This method
    /// ensures that the game object is active and that the game's time scale is set to normal speed.</remarks>
    public void StartGame()
    {
        // Activate the game object
        game.SetActive(true);
        // Resume the game time
        Time.timeScale = 1;
    }
}
