using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoveButtonOnTrigger : MonoBehaviour
{
    [SerializeField] private Button button;
    public float escalaMaxima = 1.1f; // Escala máxima que alcanzará el botón durante la animación
    public float velocidadAnimacion = 1f; // Velocidad de la animación

    private Vector3 escalaInicial; 
    private bool enColision; 

    private void Start()
    {
        escalaInicial = button.gameObject.transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
            enColision = true;
            StartCoroutine(LatidoButton());
    }

    private void OnTriggerExit2D(Collider2D other)
    {
            enColision = false;
    }

    private IEnumerator LatidoButton()
    {
        while (enColision)
        {
            // Aumenta la escala del botón
            button.gameObject.transform.localScale = new Vector2 (1.2f,1.2f) ;
            yield return new WaitForSeconds(velocidadAnimacion / 2f);
            
            // Reduce la escala del botón
            button.gameObject.transform.localScale = new Vector2 (1f,1f) ;
            yield return new WaitForSeconds(velocidadAnimacion / 2f);
        } 
    }
}
