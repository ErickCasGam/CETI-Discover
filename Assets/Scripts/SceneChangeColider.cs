using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioEscena : MonoBehaviour
{
    public Animator animator;
    [SerializeField] private AnimationClip AnimacionFinal;
    private bool animacionFinalizada = false;
    // Nombre de la escena a cargar
    public string Scene;
    public float X;
    public float Y;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!animacionFinalizada && other.CompareTag("Player"))
        {
            StartCoroutine(CambiarEscena());
        }
    }
    IEnumerator CambiarEscena()
    {   //Animacion
        animator.SetTrigger("Iniciar");
        yield return new WaitForSeconds(AnimacionFinal.length);
        //Posicion de Inicio
        PlayerPrefs.SetFloat("PosX", X);
        PlayerPrefs.SetFloat("PosY", Y);

        SceneManager.LoadScene(Scene);
    }    
}