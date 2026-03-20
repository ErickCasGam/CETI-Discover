using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetDiscovery : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Reiniciar el porcentaje total de descubrimiento
            PlayerPrefs.DeleteKey("TotalDiscoveryPercentage");

            // Reiniciar el estado de los colliders activados
            for (int i = 1; i <= 20; i++) // Suponiendo que tienes 20 colliders con uniqueID del 1 al 20
            {
                string key = i.ToString();
                PlayerPrefs.DeleteKey(key);
            }

            // Guardar los cambios en PlayerPrefs
            PlayerPrefs.Save();
        }
    }
}
