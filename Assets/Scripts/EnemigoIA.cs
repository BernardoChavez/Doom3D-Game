using UnityEngine;
using UnityEngine.AI;

public class EnemigoIA : MonoBehaviour
{
    public enum TipoEnemigo
    {
        Normal,
        CorredorRapido,
        VenenosoSlow
    }

    [Header("Tipo de Enemigo")]
    public TipoEnemigo tipo = TipoEnemigo.Normal;
    public float velocidadMovimiento = 3.5f;

    [Header("Combate")]
    public float distanciaAtaque = 15f;
    public float cadenciaAtaque = 1.5f;
    public int danoAtaque = 1;

    [Header("Efecto Veneno / Slow")]
    public bool aplicaRalentizacion = false;
    public float velocidadRalentizada = 2f;
    public float duracionRalentizacion = 3f;

    [Header("Efectos Visuales/Sonoros")]
    public AudioClip sonidoDisparo;
    public GameObject muzzle;
    public GameObject prefabBala;

    private Transform jugador;
    private NavMeshAgent agente;
    private float proximoAtaque = 0f;
    private AudioSource audioSource;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            jugador = p.transform;
        }

        agente = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();

        if (muzzle != null) muzzle.SetActive(false);

        // Configurar automáticamente las estadísticas según el tipo de enemigo
        if (tipo == TipoEnemigo.CorredorRapido)
        {
            velocidadMovimiento = 10f; // Doble de rápido
            cadenciaAtaque = 1.0f;
        }
        else if (tipo == TipoEnemigo.VenenosoSlow)
        {
            velocidadMovimiento = 3.0f;
            aplicaRalentizacion = true;
        }

        if (agente != null)
        {
            agente.speed = velocidadMovimiento;
        }
    }

    void Update()
    {
        if (jugador == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        Vector3 direccion = (jugador.position - transform.position).normalized;
        direccion.y = 0;
        if (direccion != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direccion);
        }

        if (distancia > distanciaAtaque)
        {
            if (agente != null && agente.isOnNavMesh)
            {
                agente.isStopped = false;
                agente.SetDestination(jugador.position);
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, jugador.position, velocidadMovimiento * Time.deltaTime);
            }
        }
        else
        {
            if (agente != null && agente.isOnNavMesh)
            {
                agente.isStopped = true;
            }

            AtacarJugador();
        }
    }

    void AtacarJugador()
    {
        if (Time.time >= proximoAtaque)
        {
            proximoAtaque = Time.time + cadenciaAtaque;

            Vector3 origen = transform.position + Vector3.up * 1f;
            Vector3 destino = jugador.position + Vector3.up * 1f;
            Vector3 direccion = (destino - origen).normalized;
            float distAlJugador = Vector3.Distance(origen, destino);

            // Verificar si hay una pared entre el enemigo y el jugador
            if (Physics.Raycast(origen, direccion, out RaycastHit hit, distAlJugador))
            {
                if (hit.collider.CompareTag("Pared") || hit.collider.name.Contains("Pared"))
                {
                    return; // Hay una pared interpuesta, no disparar
                }
            }

            // Instanciar bala visible 3D si se asignó en el Inspector
            if (prefabBala != null)
            {
                GameObject bala = Instantiate(prefabBala, origen + transform.forward * 0.8f, transform.rotation);
                ProyectilBala pb = bala.GetComponent<ProyectilBala>();
                if (pb != null) pb.disparoDelJugador = false;
            }

            Vida vidaJugador = jugador.GetComponent<Vida>();
            if (vidaJugador != null)
            {
                if (audioSource != null && sonidoDisparo != null)
                {
                    audioSource.PlayOneShot(sonidoDisparo);
                }

                if (muzzle != null)
                {
                    muzzle.SetActive(true);
                    Invoke("ApagarMuzzle", 0.05f);
                }

                vidaJugador.RecibirDano(danoAtaque);

                // Aplicar efecto de veneno / ralentización al jugador si corresponde
                if (aplicaRalentizacion || tipo == TipoEnemigo.VenenosoSlow)
                {
                    PrimeraPersona movJugador = jugador.GetComponent<PrimeraPersona>();
                    if (movJugador != null)
                    {
                        movJugador.AplicarRalentizacion(velocidadRalentizada, duracionRalentizacion);
                    }
                }
            }
        }
    }

    void ApagarMuzzle()
    {
        if (muzzle != null)
        {
            muzzle.SetActive(false);
        }
    }
}
