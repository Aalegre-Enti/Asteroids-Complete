using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Manages the user interface elements for the game, including score, time, life indicators, and game state messages.
/// </summary>
/// <remarks>The <see cref="UIManager"/> is responsible for updating UI components in response to game events,
/// such as starting or restarting the game and displaying the game over message. It interacts with other game systems,
/// such as the <c>GameManager</c>, to reflect the current game state in the UI.</remarks>
public class UIManager : MonoBehaviour
{
    [Tooltip("Text element displaying the player's score.")]
    public TextMeshProUGUI score;
    [Tooltip("Text element displaying the elapsed game time.")]
    public TextMeshProUGUI time;
    [Tooltip("Text element displaying the player's remaining lives.")]
    public TextMeshProUGUI lifes;
    [Tooltip("Text element displayed when the game is over.")]
    public TextMeshProUGUI gameover;
    [Tooltip("Button to start the game.")]
    public GameObject startButton;
    [Tooltip("This saves the time when the game starts to be able to count the time spent playing")]
    public float startTime;

    /// <summary>
    /// Starts or restarts the timer, recording the current time as the start point.
    /// </summary>
    void Start()
    {
        startTime = Time.time;
    }

    /// <summary>
    /// Updates the displayed score, elapsed time, and game over state in the user interface.
    /// </summary>
    void Update()
    {
        // Update the score, lives, and time display
        score.text = GameManager.instance.score.ToString();
        lifes.text = GameManager.instance.lifes.ToString();

        // Calculate and display the elapsed time since the game started
        time.text = (Time.time - startTime).ToString("00.00");

        // Show the game over message if the player has no lives left
        if (GameManager.instance.lifes <= 0)
        {
            gameover.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Initiates the game and transitions from the start state to active gameplay.
    /// </summary>
    /// <remarks>This method typically disables the start UI and triggers the main game logic. It should be
    /// called when the player is ready to begin playing, such as in response to a start button press.</remarks>
    public void StartGame()
    {
        Debug.Log("Game Started");
        startButton.SetActive(false);
        GameManager.instance.StartGame();
    }

    /// <summary>
    /// Restarts the current game by reloading the active scene.
    /// </summary>
    /// <remarks>Use this method to reset the game state and start over from the beginning of the current
    /// scene. All objects and state in the scene will be reinitialized.</remarks>
    public void RestartGame()
    {
        Debug.Log("Game Re-Started");
        // Reload the current active scene to restart the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
