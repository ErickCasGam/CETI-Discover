using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TotalDiscoveryDisplay : MonoBehaviour
{
    private TextMeshProUGUI percentageText;

    private void Awake()
    {
        // Obtiene el componente TextMeshProUGUI adjunto al mismo GameObject
        percentageText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        UpdatePercentageText();
    }

    private void UpdatePercentageText()
    {
        float totalPercentage = PlayerPrefs.GetFloat("TotalDiscoveryPercentage", 0f);
        percentageText.text = "Conoces el: " + totalPercentage.ToString("F1") + "% del Plantel!";
    }
}