using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BasketScript : MonoBehaviour
{
    public TextMeshProUGUI scoreText; // Referencia al componente de texto para la puntuación actual
    public TextMeshProUGUI highScoreText;

    public int score = 0;
    public int highScore = 0;
    public Vector2 playerStartPosition;
    public GameObject player;
    public float delayBeforeReset = 3f; // Delay in seconds
    public Collider2D AntiCheat;
    public Collider2D Counter;
    public GameObject Ground;

    //Movimiento
    public float velocidadMovimiento = 1f;
    public float minY = -3f;
    public float maxY = 0f; 
    private bool subiendo = false;

    private void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore1", 0);
        PlayerPrefs.SetInt("Score",0);
    }

    private void Update(){
        Movimiento();
        scoreText.text = "Score: " + PlayerPrefs.GetInt("Score", 0);
        highScoreText.text = "HighScore: " + highScore;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player (ball) entered the trigger
       if (other.gameObject == player)
        {
                CounterTrigger();       
        }
    }

     private void CounterTrigger()
    {
        // Increase the score
        PlayerPrefs.SetInt("Score", (PlayerPrefs.GetInt("Score", 0)+1));
        // Update the high score if necessary
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore1", highScore);
            PlayerPrefs.Save();
        }

        // Disable the colliders temporarily
        if (AntiCheat != null && Counter != null && Ground != null)
        {
            Counter.enabled = false;
            AntiCheat.enabled = false;
            Ground.SetActive(false); 
        }
        // Call the method to reset the player's position after a delay
        Invoke("ResetPlayerPosition", delayBeforeReset);
    }

    private void ResetPlayerPosition()
    {
        if (AntiCheat != null && Counter != null && Ground != null)
        {   
            player.transform.position = playerStartPosition;
            Counter.enabled = true;
            AntiCheat.enabled = true;
            Ground.SetActive(true); 
        }
    }

    private void Movimiento()
    {
        float nuevaPosY = transform.position.y + (subiendo ? velocidadMovimiento : -velocidadMovimiento) * Time.deltaTime;
        nuevaPosY = Mathf.Clamp(nuevaPosY, minY, maxY);
        transform.position = new Vector3(transform.position.x, nuevaPosY, transform.position.z);
        if (transform.position.y <= minY || transform.position.y >= maxY)
        {
            subiendo = !subiendo;
        }
    }
}