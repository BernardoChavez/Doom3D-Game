using System.Collections;
using UnityEngine;

public class Disparar : MonoBehaviour
{
    public float dano = 1f;
    public float alcance = 100f;
    public float cadencia = 0.5f;

    public int municionMaxima = 10;
    public int municionActual = 10;
    public float tiempoRecarga = 1.5f;

    public Camera camara;
    public AudioClip sonidoDisparo;
    public GameObject muzzle;

    [Header("Bala Visible 3D (Opcional)")]
    public GameObject prefabBala;

    private float proximo = 0f;
    private AudioSource fuente;
    private bool recargando = false;

    void Start()
    {
        fuente = GetComponent<AudioSource>();
        if (fuente == null) fuente = gameObject.AddComponent<AudioSource>();

        if (camara == null) camara = Camera.main;
        if (muzzle != null) muzzle.SetActive(false);

        municionActual = municionMaxima;
        ActualizarUIMunicion();
    }

    void Update()
    {
        if (recargando) return;

        if (Input.GetKeyDown(KeyCode.R) && municionActual < municionMaxima)
        {
            StartCoroutine(Recargar());
            return;
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= proximo)
        {
            if (municionActual <= 0)
            {
                StartCoroutine(Recargar());
                return;
            }

            proximo = Time.time + cadencia;
            Disparo();
        }
    }

    IEnumerator Recargar()
    {
        recargando = true;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ActualizarMunicion(municionActual, municionMaxima, true);
        }

        yield return new WaitForSeconds(tiempoRecarga);

        municionActual = municionMaxima;
        recargando = false;
        ActualizarUIMunicion();
    }

    void Disparo()
    {
        municionActual--;
        ActualizarUIMunicion();

        if (sonidoDisparo != null && fuente != null) fuente.PlayOneShot(sonidoDisparo);
        if (muzzle != null)
        {
            muzzle.SetActive(true);
            Invoke("ApagarMuzzle", 0.05f);
        }

        if (camara == null) camara = Camera.main;
        if (camara == null) return;

        // 1. PRIMERO disparar el Raycast instantáneo para garantizar que le dé al enemigo
        Ray ray = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, alcance))
        {
            Vida v = hit.collider.GetComponent<Vida>();
            if (v == null) v = hit.collider.GetComponentInParent<Vida>();

            if (v != null)
            {
                v.RecibirDano((int)dano);
            }
        }

        // 2. DESPUÉS instanciar la bala 3D visible para que vuele por el aire sin bloquear el Raycast
        if (prefabBala != null)
        {
            GameObject bala = Instantiate(prefabBala, camara.transform.position + camara.transform.forward * 0.8f, camara.transform.rotation);
            ProyectilBala pb = bala.GetComponent<ProyectilBala>();
            if (pb != null)
            {
                pb.disparoDelJugador = true;
            }
        }
    }

    void ActualizarUIMunicion()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ActualizarMunicion(municionActual, municionMaxima, false);
        }
    }

    void ApagarMuzzle()
    {
        if (muzzle != null) muzzle.SetActive(false);
    }
}
