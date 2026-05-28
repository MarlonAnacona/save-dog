using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class activeVideo : MonoBehaviour
{
    public GameObject videoPlayer; // Asigna el objeto del video player en el inspector

    void OnTriggerEnter(Collider other)
    {
        // Verifica si el objeto que entra en el trigger es el jugador
        if (other.CompareTag("scene"))
        {
            Debug.Log("Trigger activado, espera 5 segundos para iniciar el video.");
            StartCoroutine(ActivateVideoAfterDelay(5f)); // Espera 5 segundos antes de activar el video
        }
    }

    IEnumerator ActivateVideoAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Debug.Log("Iniciando video.");
        videoPlayer.SetActive(true); // Activa el video player
    }
}
