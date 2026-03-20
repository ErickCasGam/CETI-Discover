using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    public Joystick joystick; // Asigna el joystick desde el editor de Unity
    public float speed = 5f; // Velocidad de movimiento del personaje
    private Animator animator;
    private Vector2 lastDirection = Vector2.zero;

    void Start()
    {
        float posX = PlayerPrefs.GetFloat("PosX");
        float posY = PlayerPrefs.GetFloat("PosY");

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            player.transform.position = new Vector3(posX, posY, player.transform.position.z);
        }
        animator = GetComponent<Animator>();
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
            animator.SetFloat("moveX", input.x);
            animator.SetFloat("moveY", input.y);
            lastDirection = input;
            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving", false);
            animator.SetFloat("moveX", lastDirection.x);
            animator.SetFloat("moveY", lastDirection.y);
        }
    }    
}