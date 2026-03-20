using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuntoScript : MonoBehaviour
{
    [SerializeField] private Transform objetivo;
    private Vector3 posicionInicial;
    private float tiempoEsperaMin = 5f;
    private float tiempoEsperaMax = 10f;

    void Start()
    {
        posicionInicial = transform.position;
        Invoke("MoverPosicionAleatoria", Random.Range(tiempoEsperaMin, tiempoEsperaMax));
    }

    void MoverPosicionAleatoria()
    {
        Vector3 nuevaPosicion = new Vector3(
            objetivo.position.x + Random.Range(-20f, 20f),
            objetivo.position.y + Random.Range(-20f, 20f),
            transform.position.z
        );
        transform.position = nuevaPosicion;
        Invoke("MoverPosicionAleatoria", Random.Range(tiempoEsperaMin, tiempoEsperaMax));
    }
}
