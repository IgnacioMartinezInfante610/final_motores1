using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sonidos_Ambiente_Controlador : MonoBehaviour
{
    public AudioSource LoboAudioSource;   // AudioSource para el sonido del lobo

    void Start()
    {
        // Inicia la Corrutina para reproducir el sonido del lobo
        StartCoroutine(PlayWolfSound());
    }

    IEnumerator PlayWolfSound()
    {
        while (true)
        {
            yield return new WaitForSeconds(40f);  // Espera 40 segundos
            if (LoboAudioSource != null)
            {
                LoboAudioSource.Play();
            }
        }
    }
}
