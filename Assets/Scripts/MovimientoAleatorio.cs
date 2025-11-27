using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoAleatorio : MonoBehaviour
{
    public Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(Random.onUnitSphere * Random.Range(1, 100));
        transform.localEulerAngles = new Vector3(0, 0, Random.Range(0, 360));
        rb.AddTorque(Random.Range(-10, 10));
    }
}
