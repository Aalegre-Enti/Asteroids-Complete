using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMover : MonoBehaviour
{
    public GameObject particulasMuerte;
    public GameObject bala;
    public float movement_speed = 1;
    public float movement_rotation = 1;
    Rigidbody2D rb;
    Animator anim;
    InputSystem_Actions actions;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        actions = new InputSystem_Actions();
        actions.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = actions.Player.Move.ReadValue<Vector2>();
        
        if (input.y > 0)
        {
            //transform.position = transform.position + transform.up * vertical * movement_speed * Time.deltaTime;
            rb.AddForce(transform.up * input.y * movement_speed * Time.deltaTime);
            anim.SetBool("Movimiento", true);
        }
        else
        {
            anim.SetBool("Movimiento", false);
        }
        transform.eulerAngles = transform.eulerAngles + new Vector3(0, 0, -input.x * movement_rotation * Time.deltaTime);

        if (actions.Player.Jump.WasPressedThisFrame())
        {
            GameObject objeto = Instantiate(bala, transform.position, transform.rotation);
            Destroy(objeto, 2);
        }
        
    }

    public void Muerte()
    {
        GameManager.instance.vidas = GameManager.instance.vidas - 1;
        Debug.Log("Player muerto");
        GameObject particulas = Instantiate(particulasMuerte, transform.position, transform.rotation);
        Destroy(particulas, 2);
        if (GameManager.instance.vidas > 0)
        {
            transform.position = new Vector3(0, 0);
            rb.linearVelocity = new Vector3(0, 0);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
