using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Applies a random initial force, torque, and rotation to the attached <see cref="Rigidbody2D"/> when the object is
/// created.
/// </summary>
/// <remarks>This component is intended to be attached to a GameObject with a <see cref="Rigidbody2D"/>. On
/// startup, it randomizes the object's movement and orientation, which can be useful for simulating unpredictable or
/// dynamic behaviors in 2D physics-based games.</remarks>
public class RandomMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    /// <summary>
    /// Initializes the object's physics state with random force, rotation, and torque.
    /// </summary>
    /// <remarks>This method applies a random force and torque to the attached <see cref="Rigidbody2D"/>, and
    /// sets a random local rotation. It should be called when the object is first created or reset to ensure varied
    /// initial motion.</remarks>
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Apply a random force in a random direction with a random magnitude
        rb.AddForce(Random.onUnitSphere * Random.Range(1, 100));
        // Set a random local rotation
        transform.localEulerAngles = new Vector3(0, 0, Random.Range(0, 360));
        // Apply a random rotational speed
        rb.AddTorque(Random.Range(-10, 10));
    }
}
