using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DropShadow : MonoBehaviour
{
    public Material shadowMaterial; // Asigna el material con el Shader Unlit en el Inspector
    public Vector3 shadowOffset = new Vector3(-0.1f, -0.1f); // Cambia el offset para controlar la posición de la sombra
    public float shadowAngle= -35f;
 
    private GameObject shadow;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer shadowSpriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        shadow = new GameObject("Shadow");
        shadow.transform.SetParent(transform);
        shadow.transform.localPosition = shadowOffset;
        shadow.transform.localRotation = Quaternion.identity;

        // Aplica la rotación a la sombra
        shadow.transform.localRotation = Quaternion.Euler(0, 0, shadowAngle);        


        // Agrega un componente SpriteRenderer al GameObject de la sombra
        shadowSpriteRenderer = shadow.AddComponent<SpriteRenderer>();

        // Establece el material, color, orden de clasificación y capa de la sombra
        shadowSpriteRenderer.material = shadowMaterial;
        shadowSpriteRenderer.sortingLayerName = spriteRenderer.sortingLayerName;
        //Capa de la sombra
        shadowSpriteRenderer.sortingOrder = spriteRenderer.sortingOrder;
        shadowSpriteRenderer.spriteSortPoint = spriteRenderer.spriteSortPoint;

        // Actualiza el sprite de la sombra inicialmente
        UpdateShadowSprite();
    }

    void LateUpdate()
    {
        // Actualiza la posición de la sombra para seguir al GameObject principal
        shadow.transform.position = transform.position + shadowOffset;
        // Actualiza el sprite de la sombra si el sprite del GameObject principal ha cambiado
        if (spriteRenderer.sprite != shadowSpriteRenderer.sprite)
        {
            UpdateShadowSprite();
        }
    }

    // Método para actualizar el sprite de la sombra
    void UpdateShadowSprite()
    {
        shadowSpriteRenderer.sprite = spriteRenderer.sprite;
    }
}


