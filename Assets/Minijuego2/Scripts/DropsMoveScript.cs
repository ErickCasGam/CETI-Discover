using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropTeleport : MonoBehaviour
{
    public float limitY = -9f;
    public float teleportY = 9f; // La posición Y a la que se teletransportará la gota
    public float minX = -10f; // La posición mínima en X
    public float maxX = 10f; // La posición máxima en X
    public float decelerationFactor = 0.5f; // Factor de desaceleración

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Comprueba si la gota ha llegado a la posición Y = -9
        if (transform.position.y <= limitY)
        {
            // Genera una nueva posición aleatoria en X
            float randomX = Random.Range(minX, maxX);
            
            // Teletransporta la gota a la nueva posición
            transform.position = new Vector3(randomX, teleportY, transform.position.z);
            
            // Desacelera la velocidad de la gota
            rb.velocity *= decelerationFactor;
        }
    }
}
