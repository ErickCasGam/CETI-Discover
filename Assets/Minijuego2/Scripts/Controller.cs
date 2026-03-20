using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller2 : MonoBehaviour
{   

    public Joystick joystick; // Asigna el joystick desde el editor de Unity
    public float speed = 6f; // Velocidad de movimiento del personaje

    void Start()
    {
        GameObject player = GameObject.Find("Player");
       
        if (player != null)
        {
            player.transform.position = new Vector3(0, 0, 1);
        }
    }

   void Update()
    {
        Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);
        // Calcula la velocidad actual del personaje
        float currentSpeed = input.magnitude * speed;
                if (currentSpeed >= 0.1f)
        {
            Vector3 direction = new Vector3(input.x, input.y, 0f);
            transform.Translate(direction.normalized * currentSpeed * Time.deltaTime);
        }
    } 
}
