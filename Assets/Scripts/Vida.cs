using UnityEngine;
using UnityEngine.SceneManagement;

public class Vida : MonoBehaviour
{
    public int vidaMax = 3;
    public bool esJugador = false;
    public AudioClip sonidoDano;

    private int vidaActual;
    private AudioSource audioSource;

    void Start()
    {
        vidaActual = vidaMax;
        audioSource = GetComponent<AudioSource>();

        if (esJugador)
        {
            ActualizarUIVida();
        }
    }

    public void RecibirDano(int cantidad)
    {
        vidaActual -= cantidad;

        if (esJugador)
        {
            ActualizarUIVida();

            if (audioSource != null && sonidoDano != null)
            {
                audioSource.PlayOneShot(sonidoDano);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.MostrarEfectoDano();
            }
        }

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    public void Curar(int cantidad)
    {
        vidaActual += cantidad;
        if (vidaActual > vidaMax)
        {
            vidaActual = vidaMax;
        }

        if (esJugador)
        {
            ActualizarUIVida();
        }
    }

    void Morir()
    {
        if (esJugador)
        {
            ActualizarUIVida();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.MostrarGameOver();
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
        else
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EnemigoEliminado();
            }
            Destroy(gameObject);
        }
    }

    public int VidaActual()
    {
        return vidaActual;
    }

    void ActualizarUIVida()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ActualizarVida(vidaActual, vidaMax);
        }
    }
}
