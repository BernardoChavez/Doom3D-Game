using UnityEngine;

public class ProyectilBala : MonoBehaviour
{
    public float velocidad = 25f;
    public int dano = 1;
    public bool disparoDelJugador = true;
    public float tiempoVida = 3f;

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Evitar colisionar con triggers (meta, botiquín) o con el propio tirador
        if (other.isTrigger) return;
        if (disparoDelJugador && other.CompareTag("Player")) return;

        Vida v = other.GetComponent<Vida>();
        if (v == null) v = other.GetComponentInParent<Vida>();

        if (v != null)
        {
            // Si el disparo es del enemigo hacia el jugador, aplicar daño
            if (!disparoDelJugador && v.esJugador)
            {
                v.RecibirDano(dano);
            }
            // Si el disparo es del jugador, el Raycast de Disparar.cs ya se encargó del daño instantáneo Hitscan
        }

        Destroy(gameObject);
    }
}
