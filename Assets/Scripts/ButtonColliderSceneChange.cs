using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonColliderSceneChange : MonoBehaviour
{   
     public Animator animator;
    [SerializeField] private AnimationClip AnimacionFinal;
    [SerializeField] private Button ActionBtn;
    [SerializeField] private GameObject Player;
    private bool animacionFinalizada = false;

    public string Scene = "Zona1";
    public float X;
    public float Y;
    public bool IsPlayerInRange = false;

     void Start()
    {
        ActionBtn.onClick.AddListener(Entrar);
    }

    void OnDestroy()
    {
        ActionBtn.onClick.RemoveListener(Entrar);
    }


    public void Entrar()
    {
        if(IsPlayerInRange){
            if (!animacionFinalizada)
            {
                StartCoroutine(CambiarEscena());
            }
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

     private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsPlayerInRange = false;
        }
    }

    public bool CheckPlayerInRange()
    {
        return IsPlayerInRange;
    }
    void GuardarPosicion()
    {   
        PlayerPrefs.SetString("LastScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.SetFloat("LastPosX", Player.transform.position.x);
        PlayerPrefs.SetFloat("LastPosY", Player.transform.position.y);
    }
}
