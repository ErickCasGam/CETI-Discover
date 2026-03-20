using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonChangeScene : MonoBehaviour
{
    public Animator animator;
    [SerializeField] private AnimationClip AnimacionFinal;
    [SerializeField] private GameObject Player;
    private bool animacionFinalizada = false;

    public string Scene = "Zona1";
    public float X;
    public float Y;
    public float XLast;
    public float YLast;

    public void PlayGame()
    {
        if (!animacionFinalizada)
        {
            StartCoroutine(CambiarEscena());
        }
    }

    public void PlayLastScene()
    {
        if (!animacionFinalizada)
        {
            StartCoroutine(CambiarLastScene());
        }
    }

        IEnumerator CambiarEscena()
    {
        GuardarPosicion();

        animator.SetTrigger("Iniciar");
        yield return new WaitForSeconds(AnimacionFinal.length);

        PlayerPrefs.SetFloat("PosX", X);
        PlayerPrefs.SetFloat("PosY", Y);

        SceneManager.LoadScene(Scene);
    }

    IEnumerator CambiarLastScene()
    {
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

    void GuardarPosicion()
    {   
        PlayerPrefs.SetString("LastScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.SetFloat("LastPosX", Player.transform.position.x);
        PlayerPrefs.SetFloat("LastPosY", Player.transform.position.y);
    }

}
    