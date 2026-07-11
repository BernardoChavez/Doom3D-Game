using UnityEngine;

public class Botiquin : MonoBehaviour
{
    public int cantidadCuracion = 1;
    public float velocidadRotacion = 60f;
    public AudioClip sonidoCurar;

    void Update()
    {
        transform.Rotate(0, velocidadRotacion * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        Vida vidaJugador = other.GetComponent<Vida>();
        if (vidaJugador == null) vidaJugador = other.GetComponentInParent<Vida>();

        if (vidaJugador != null && vidaJugador.esJugador)
        {
            if (vidaJugador.VidaActual() < vidaJugador.vidaMax)
            {
                vidaJugador.Curar(cantidadCuracion);

                if (sonidoCurar != null)
                {
                    AudioSource.PlayClipAtPoint(sonidoCurar, transform.position);
                }

                Destroy(gameObject);
            }
        }
    }
}
