using System.Collections;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class DamageScript : MonoBehaviour
{   
    //Script de Score
    public ScoreScript script;
    public int maxLives = 3; // Número máximo de vidas
    public int currentLives; // Vidas actuales
    public Image[] lifeImages; // Array de imágenes de vidas en el UI
    public Canvas Menu; // Canvas que muestra el Game Over
    public Canvas UI; // Canvas de gameplay principal
    //Inmunidad
    public Collider2D playerCollider; // Referencia al collider del jugador
    public float immunityDuration = 3f; // Duración de la inmunidad en segundos
    public float blinkInterval = 0.1f; // Intervalo de parpadeo
    public int blinkCount = 10; // Cantidad de parpadeos

    private bool isImmune = false; // Bandera que indica si el jugador está en estado de inmunidad
    private SpriteRenderer playerSprite; 


    void Start()
    {   
        script = GetComponent<ScoreScript>();
        playerSprite = GetComponent<SpriteRenderer>();
        Menu.enabled = false;
        currentLives = maxLives; // Inicializar las vidas al máximo
        UpdateLifeUI(); // Actualizar el UI de vidas al inicio
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Verificar si el jugador ha tocado un objeto Trigger
        if (other.gameObject.CompareTag("DamageZone"))
        {
             if (!isImmune)
            {
                TakeDamage(); 
            } 
        }
    }

    void TakeDamage()
    {
        currentLives--; // Reducir una vida

        // Actualizar el UI de vidas
        UpdateLifeUI();

        // Verificar si el jugador ha perdido todas las vidas
         if (currentLives <= 0)
        {
            // Mostrar el Canvas de Game Over y ocultar el Canvas de gameplay
            Menu.enabled = true;
            UI.enabled = false;
            script.enabled = false;
            // Desactivar este script para evitar más daño
            enabled = false;
        }
        else
        {
            // Activar la inmunidad temporal
            StartCoroutine(ActivateImmunity());
        }
    }

    IEnumerator ActivateImmunity()
    {
        isImmune = true;// Desactivar el collider del jugador

        // Parpadear durante la inmunidad
        for (int i = 0; i < blinkCount; i++)
        {
            playerSprite.enabled = !playerSprite.enabled; // Alternar la visibilidad del jugador
            yield return new WaitForSeconds(blinkInterval);
        }

        playerSprite.enabled = true; // Asegurarse de que el jugador sea visible al finalizar 
        isImmune = false;
    }

    void UpdateLifeUI()
    {
        // Desactivar todas las imágenes de vida
        for (int i = 0; i < lifeImages.Length; i++)
        {
            lifeImages[i].gameObject.SetActive(false);
        }

        // Activar las imágenes de vida según las vidas actuales
        for (int i = 0; i < currentLives; i++)
        {
            lifeImages[i].gameObject.SetActive(true);
        }
    }

    public void Restart(){
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }
}
