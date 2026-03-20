using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoNubeINV : MonoBehaviour
{
    public float velocidad = 600.0f;
    private RectTransform rectTransform;
    private bool cruzando = false;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        StartCoroutine(EsperarYComenzar());
    }

    void Update()
    {
        // Movimiento horizontal inverso
        rectTransform.Translate(Vector3.left * velocidad * Time.deltaTime);

        // Verificar si la nube ha cruzado la pantalla
        if (!cruzando && rectTransform.anchoredPosition.x < -900)
        {
            cruzando = true;
            ReiniciarNube();
        }
    }

    void ReiniciarNube()
    {
        cruzando = false;
        float yAleatorio = Random.Range(-200f, 200f);
        rectTransform.anchoredPosition = new Vector2(900f, yAleatorio);
        StartCoroutine(EsperarYComenzar());
    }

    IEnumerator EsperarYComenzar()
    {
        float tiempoDeEspera = Random.Range(0f, 5f);
        yield return new WaitForSeconds(tiempoDeEspera);
    }
}