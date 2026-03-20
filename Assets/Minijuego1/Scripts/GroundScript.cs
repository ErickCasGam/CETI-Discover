using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class GroundScript : MonoBehaviour
{   
    public Vector2 playerStartPosition;
    public GameObject player;
    public Canvas UI;
    public Canvas Menu;
    public float delay = 2f; 

    private void Start(){
        Menu.enabled = false;
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
       if (other.gameObject == player)
        {       
              gameObject.SetActive(false);  
              Invoke("GroundTrigger", delay);
        }
    }

     private void GroundTrigger()
    {   
        Menu.enabled = true;
        player.SetActive(false);
        UI.enabled = false;     
    }

    public void Restart(){
        player.SetActive(true);
        UI.enabled = true;
        Menu.enabled = false;
        PlayerPrefs.SetInt("Score",0);
        player.transform.position = playerStartPosition;
        gameObject.SetActive(true);
    }

}
