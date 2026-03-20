using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateDropsScript : MonoBehaviour
{
    public GameObject[] gameObjects; // Array de Game Objects a activar
    public float activationInterval = 10f; // Intervalo de activación en segundos
    private int currentIndex = 0; // Índice actual en el array
    private bool isActive = true;
    void Start()
    {
        if (gameObjects.Length > 0)
        {
            StartCoroutine(ActivateNextRoutine());
        }
        else
        {
            Debug.LogWarning("El array de Game Objects está vacío en el objeto: " + gameObject.name);
        }
    }

    IEnumerator ActivateNextRoutine()
    {
        while (isActive)
        {   
            
            yield return new WaitForSeconds(activationInterval);
            if (currentIndex+1 == gameObjects.Length)
            {
                isActive = false;
            }      
            gameObjects[currentIndex].SetActive(true);
            currentIndex++;
        }
    }
}