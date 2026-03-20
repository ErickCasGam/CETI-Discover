using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NubeMovement : MonoBehaviour
{
    public float velocidad = 600.0f;
    public Vector3 posicionInicial = new Vector3(900f, 0f, 0f);
    public Vector3 posicionFinal = new Vector3(-900f, 0f, 0f);
    public float rangoPosicionYMin = -200f;
    public float rangoPosicionYMax = 200f;

    private bool cruzando = false;

    void Start()
    {
        StartCoroutine(EsperarYComenzar());
    }

    void Update()
    {
        // Movimiento horizontal inverso
        transform.Translate(Vector3.left * velocidad * Time.deltaTime);

        // Verificar si la nube ha cruzado la pantalla
        if (!cruzando && transform.position.x < posicionFinal.x)
        {
            cruzando = true;
            ReiniciarNube();
        }
    }

    void ReiniciarNube()
    {
        cruzando = false;
        float yAleatorio = Random.Range(rangoPosicionYMin, rangoPosicionYMax);
        transform.position = new Vector3(posicionInicial.x, yAleatorio, transform.position.z);
        StartCoroutine(EsperarYComenzar());
    }

    IEnumerator EsperarYComenzar()
    {
        float tiempoDeEspera = Random.Range(0f, 5f);
        yield return new WaitForSeconds(tiempoDeEspera);
    }
}