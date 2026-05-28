using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaterControllerAnimation : MonoBehaviour
{
    public Animator animator; // Arrastra aquí el componente Animator desde el inspector.
    public string triggerName = "beagle"; // Nombre del trigger en el Animator


    public GameObject videoPlayer; 

     public GameObject cube; // Asigna aquí el objeto del cubo desde el inspector
    private MeshRenderer cubeMeshRenderer;
    
    
      void Start()
    {
        // Obtén el MeshRenderer del cubo y desactívalo al inicio
        if (cube != null)
        {
            cubeMeshRenderer = cube.GetComponent<MeshRenderer>();
            if (cubeMeshRenderer != null)
            {
                cubeMeshRenderer.enabled = false;
            }
        }

        // Asegúrate de que el video player esté desactivado al inicio
        if (videoPlayer != null)
        {
            videoPlayer.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {

        // Verifica si el objeto que entra en el trigger es el jugador
        if (other.CompareTag("dog"))
        {

            animator.SetTrigger(triggerName);
        }

           if (other.CompareTag("scene"))
        {
            StartCoroutine(ActivateVideoAfterDelay(10f)); // Espera 5 segundos antes de activar el video
        }
    }

    
   IEnumerator ActivateVideoAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
         if (cubeMeshRenderer != null)
        {
            cubeMeshRenderer.enabled = true; // Activa el MeshRenderer del cubo
        }
        yield return new WaitForSeconds(delay-8);

        if (videoPlayer != null)
        {
            videoPlayer.SetActive(true); // Activa el video player
        }
       
    }
}