using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Referencias UI")]
    public Text textoVida;
    public Text textoMunicion;
    public Text textoEnemigos;
    public Image imagenDano;
    public GameObject panelGameOver;
    public GameObject panelVictoria;

    [Header("Estado del Juego")]
    public int enemigosRestantes = 0;
    private bool juegoTerminado = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        juegoTerminado = false;

        if (panelGameOver != null) panelGameOver.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (imagenDano != null)
        {
            Color c = imagenDano.color;
            c.a = 0f;
            imagenDano.color = c;
        }

        // Contar automáticamente cuántos enemigos hay en la escena al iniciar el nivel
        EnemigoIA[] enemigos = FindObjectsByType<EnemigoIA>(FindObjectsSortMode.None);
        enemigosRestantes = enemigos.Length;

        ActualizarTextoEnemigos();
    }

    public void RegistrarEnemigo()
    {
        enemigosRestantes++;
        ActualizarTextoEnemigos();
    }

    public void EnemigoEliminado()
    {
        if (enemigosRestantes > 0)
        {
            enemigosRestantes--;
        }
        ActualizarTextoEnemigos();
    }

    public void ActualizarTextoEnemigos()
    {
        if (textoEnemigos != null)
        {
            textoEnemigos.text = "Enemigos: " + enemigosRestantes;
        }
    }

    public void ActualizarVida(int actual, int maximo)
    {
        if (textoVida != null)
        {
            textoVida.text = "Vida: " + actual + " / " + maximo;
        }
    }

    public void MostrarEfectoDano()
    {
        if (imagenDano != null)
        {
            StartCoroutine(EfectoDano());
        }
    }

    public void ActualizarMunicion(int actual, int maximo, bool recargando)
    {
        if (textoMunicion != null)
        {
            if (recargando)
            {
                textoMunicion.text = "Recargando...";
            }
            else
            {
                textoMunicion.text = "Balas: " + actual + " / " + maximo;
            }
        }
    }

    IEnumerator EfectoDano()
    {
        if (imagenDano != null)
        {
            Color c = imagenDano.color;
            c.a = 0.5f;
            imagenDano.color = c;

            yield return new WaitForSeconds(0.2f);

            c.a = 0f;
            imagenDano.color = c;
        }
    }

    public void MostrarGameOver()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;

        DesactivarControlesJugador();

        if (panelGameOver != null) panelGameOver.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void MostrarVictoria()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;

        DesactivarControlesJugador();

        if (panelVictoria != null) panelVictoria.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void DesactivarControlesJugador()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            PrimeraPersona mov = p.GetComponent<PrimeraPersona>();
            if (mov != null) mov.enabled = false;

            Disparar disp = p.GetComponentInChildren<Disparar>();
            if (disp != null) disp.enabled = false;
        }
    }

    public void ReintentarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
