using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles automatic teleportation of a GameObject when it moves beyond specified horizontal or vertical boundaries.
/// </summary>
/// <remarks>Attach this component to a GameObject to enable seamless wrapping of its position across the defined
/// boundaries. When the GameObject's position exceeds the <see cref="vertical"/> or <see cref="horizontal"/> limits on
/// the Y or X axis, respectively, its position is reset to the opposite side, creating a wraparound effect. This
/// behavior is commonly used in games to allow objects to reappear on the opposite edge of the play area.</remarks>
public class Teleporter : MonoBehaviour
{
    [Tooltip("The vertical boundary limit for teleportation.")]
    public float vertical = 6;
    [Tooltip("The horizontal boundary limit for teleportation.")]
    public float horizontal = 10;
    /// <summary>
    /// Updates the object's position, wrapping it to the opposite edge if it moves beyond the defined horizontal or
    /// vertical boundaries.
    /// </summary>
    /// <remarks>This method enables screen-wrapping behavior, commonly used in games to allow objects to
    /// seamlessly reappear on the opposite side when they exit the visible area. The object's position is adjusted if
    /// it exceeds the specified horizontal or vertical limits.</remarks>
    void Update()
    {
        // Check and wrap the position on the Y axis
        if (transform.position.y > vertical)
        {
            // Teleport to the opposite side on the Y axis
            transform.position = new Vector3(transform.position.x, -vertical, transform.position.z);
        }
        if (transform.position.y < -vertical)
        {
            transform.position = new Vector3(transform.position.x, vertical, transform.position.z);
        }

        // Check and wrap the position on the X axis
        if (transform.position.x > horizontal)
        {
            // Teleport to the opposite side on the X axis
            transform.position = new Vector3(-horizontal, transform.position.y, transform.position.z);
        }
        if (transform.position.x < -horizontal)
        {
            transform.position = new Vector3(horizontal, transform.position.y, transform.position.z);
        }

    }
}
