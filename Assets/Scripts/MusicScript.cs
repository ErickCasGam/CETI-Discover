using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorMusica : MonoBehaviour
{
    [Header("------ Audio Source ------")]
    [SerializeField] AudioSource audioSource;


    [Header("------ Audio Source ------")]
    public AudioClip musicaFondo;
    private static ControladorMusica instance = null;
    
    private bool musicaSilenciada = false;
    private float volumen = 1.0f;

     private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        audioSource.clip = musicaFondo;
        audioSource.volume = volumen;
    }

    void Update()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (sceneIndex >= 0 && sceneIndex <= 2)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }
    }
}