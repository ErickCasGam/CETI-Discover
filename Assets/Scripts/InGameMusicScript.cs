using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameMusic : MonoBehaviour
{
    [Header("------ Audio Source ------")]
    [SerializeField] AudioSource MusicSource;


    [Header("------ Audio Source ------")]
    public AudioClip background;
     private static InGameMusic instance = null;
    private bool musicaSilenciada = true;
    public float volumen = 1.0f;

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
        MusicSource.clip = background;
        MusicSource.volume = volumen;
    }

    void Update()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (sceneIndex >= 5 && sceneIndex <= 15)
        {
            if (!MusicSource.isPlaying)
            {
                MusicSource.Play();
            }
        }
        else
        {
            if (MusicSource.isPlaying)
            {
                MusicSource.Pause();
            }
        }
    }
}