using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls player character movement, shooting, and death behavior in a 2D game environment.
/// </summary>
/// <remarks>The <see cref="CharacterController"/> component manages player input for movement and shooting,
/// applies physics-based forces, and handles animation states. It also processes player death events, including life
/// management and visual effects. Attach this component to a player GameObject with a <see cref="Rigidbody2D"/> and
/// <see cref="Animator"/> for correct operation.</remarks>
public class CharacterController : MonoBehaviour
{
    [Tooltip("Particle system to spawn upon player death")]
    public GameObject deathParticles;
    [Tooltip("Bullet prefab to instantiate when shooting")]
    public GameObject bullet;
    [Tooltip("Thrust force applied for movement")]
    public float movementThrust = 1;
    [Tooltip("Rotation speed for movement")]
    public float movementRotation = 1;
    Rigidbody2D rb;
    Animator anim;
    InputSystem_Actions actions;
    /// <summary>
    /// Gets references to Rigidbody2D, Animator, and initializes input actions.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        actions = new InputSystem_Actions();
        actions.Enable();
    }

    /// <summary>
    /// Gets player input for movement and shooting, applies forces to the Rigidbody2D, and handles animation states.
    /// </summary>
    void Update()
    {
        // Get movement input from the player
        Vector2 input = actions.Player.Move.ReadValue<Vector2>();

        // Apply thrust if the vertical input is greater than 0
        if (input.y > 0)
        {
            //transform.position = transform.position + transform.up * vertical * movement_speed * Time.deltaTime;
            // Apply force to the Rigidbody2D in the direction the character is facing
            rb.AddForce(transform.up * input.y * movementThrust * Time.deltaTime);
            // Set the "Thrust" animation parameter to true
            anim.SetBool("Thrust", true);
        }
        else
        {
            // Set the "Thrust" animation parameter to false
            anim.SetBool("Thrust", false);
        }
        // Rotate the character based on horizontal input
        transform.eulerAngles = transform.eulerAngles + new Vector3(0, 0, -input.x * movementRotation * Time.deltaTime);

        // Shoot a bullet when the jump action is pressed
        if (actions.Player.Jump.WasPressedThisFrame())
        {
            // Instantiate a new bullet
            GameObject newBullet = Instantiate(bullet, transform.position, transform.rotation);
            // Destroy the bullet after 2 seconds to prevent memory leaks
            Destroy(newBullet, 2);
        }
        
    }
    /// <summary>
    /// Handles the player's death by decrementing the life count, triggering death effects, and resetting or destroying
    /// the player as appropriate.
    /// </summary>
    /// <remarks>If the player has remaining lives after being killed, the player's position and velocity are
    /// reset. If no lives remain, the player object is destroyed. This method also spawns death particle effects at the
    /// player's location.</remarks>
    public void Kill()
    {
        // Decrement the player's life count
        GameManager.instance.lifes = GameManager.instance.lifes - 1;
        Debug.Log("Player killed");
        // Instantiate death particles at the player's position and rotation
        GameObject particulas = Instantiate(deathParticles, transform.position, transform.rotation);
        // Destroy the death particles after 2 seconds
        Destroy(particulas, 2);
        // Check if the player has remaining lives
        if (GameManager.instance.lifes > 0)
        {
            // Reset the player's position and velocity
            transform.position = new Vector3(0, 0);
            rb.linearVelocity = new Vector3(0, 0);
        }
        else
        {
            // Destroy the player object if no lives remain
            Destroy(gameObject);
        }
    }
}
