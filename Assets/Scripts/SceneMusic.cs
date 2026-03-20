using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMusic : MonoBehaviour
{
    [Header("------ Audio Source ------")]
    [SerializeField] AudioSource audioSource;


    [Header("------ Audio Source ------")]
    public AudioClip musicaFondo;
    private static ControladorMusica instance = null;
    
    private bool musicaSilenciada = false;
    public float volumen = 1.0f;

    void Start()
    {
        audioSource.clip = musicaFondo;
        audioSource.volume = volumen;
    }

    void Update()
    {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
    }
}