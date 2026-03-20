using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandScript : MonoBehaviour
{
    public float velocidad = 1f; // Velocidad de movimiento
    private Vector3 puntoInicial = new Vector3(-7f, -3f, 0f);
    private Vector3 puntoFinal = new Vector3(-5f, -1f, 0f);
    private int vecesMovidas = 0; 


     void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, puntoFinal, velocidad * Time.deltaTime);
        if (transform.position == puntoFinal)
        {
            vecesMovidas++;
            if (vecesMovidas < 3)
            {
                transform.position = puntoInicial;
            } else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
