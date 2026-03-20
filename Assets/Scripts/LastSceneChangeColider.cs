using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioUltimaEscena : MonoBehaviour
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

        if (PlayerPrefs.HasKey("LastScene"))
        {
            string lastScene = PlayerPrefs.GetString("LastScene");

            PlayerPrefs.SetFloat("PosX", PlayerPrefs.GetFloat("LastPosX"));
            PlayerPrefs.SetFloat("PosY", PlayerPrefs.GetFloat("LastPosY"));

            SceneManager.LoadScene(lastScene);
        }
        else
        {
            SceneManager.LoadScene(Scene);
        }
    } 
       
}
