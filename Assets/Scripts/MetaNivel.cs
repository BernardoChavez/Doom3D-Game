using UnityEngine;

public class MetaNivel : MonoBehaviour
{
    public AudioClip sonidoVictoria;
    private AudioSource audioSource;
    private bool nivelTerminado = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (nivelTerminado) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<PrimeraPersona>() != null)
        {
            // Condición doble de victoria: haber llegado a la meta Y haber matado a todos los enemigos
            if (GameManager.Instance != null && GameManager.Instance.enemigosRestantes <= 0)
            {
                nivelTerminado = true;
                if (sonidoVictoria != null && audioSource != null)
                {
                    audioSource.PlayOneShot(sonidoVictoria);
                }

                GameManager.Instance.MostrarVictoria();
            }
            else
            {
                Debug.Log("¡Aún quedan enemigos por eliminar para completar el nivel!");
            }
        }
    }
}
