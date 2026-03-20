using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiscoveryCollider : MonoBehaviour
{
    public string uniqueID; 
    public float discoveryPercentage = 1f;

    private void Start()
    {
        // Check if this collider has already been activated
        if (PlayerPrefs.HasKey(uniqueID))
        {
            // If it has, disable the collider
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Perform the discovery action
            Discover();
        }
    }

    private void Discover()
    {
        // Add the discovery percentage to the total
        float currentPercentage = PlayerPrefs.GetFloat("TotalDiscoveryPercentage", 0f);
        float newPercentage = currentPercentage + discoveryPercentage; // Add the specific discovery percentage
        PlayerPrefs.SetFloat("TotalDiscoveryPercentage", newPercentage);
        PlayerPrefs.SetInt(uniqueID, 1); // Mark this collider as activated
        PlayerPrefs.Save();

        // Disable the collider
        gameObject.SetActive(false);
    }
}