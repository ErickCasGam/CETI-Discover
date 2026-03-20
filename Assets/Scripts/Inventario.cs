using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuInventario : MonoBehaviour
{
    [SerializeField] private GameObject UI;
    [SerializeField] private GameObject UI2;
    
    public void AbrirInventario()
    {
        // Desactiva el canvas de UI
        UI.SetActive(false);
        // Activa el canvas de Inventario
        UI2.SetActive(true);
    }
     public void CerrarInventario()
    {
        // Activa el canvas de Inventario
        UI2.SetActive(false);
        // Desactiva el canvas de UI
        UI.SetActive(true); 
    }
}