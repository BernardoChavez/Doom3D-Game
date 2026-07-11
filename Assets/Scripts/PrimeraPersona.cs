using System.Collections;
using UnityEngine;

public class PrimeraPersona : MonoBehaviour
{
    public float velocidad = 5f;
    public float sensibilidad = 2f;
    public float gravedad = -9.81f;
    public Transform camara;

    private CharacterController cc;
    private float pitch = 0f;
    private Vector3 velY;
    private float velocidadOriginal = 5f;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        velocidadOriginal = velocidad;
    }

    void Update()
    {
        // Mirar con el raton
        float mx = Input.GetAxis("Mouse X") * sensibilidad;
        float my = Input.GetAxis("Mouse Y") * sensibilidad;
        transform.Rotate(0, mx, 0); // girar el cuerpo
        pitch = Mathf.Clamp(pitch - my, -80f, 80f); // mirar arriba y abajo
        camara.localEulerAngles = new Vector3(pitch, 0, 0);

        // Caminar (WASD o Flechas)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 mov = (transform.right * h + transform.forward * v).normalized * velocidad;

        // Gravedad simple
        if (cc.isGrounded && velY.y < 0) velY.y = -2f;
        velY.y += gravedad * Time.deltaTime;

        cc.Move((mov + velY) * Time.deltaTime);
    }

    public void AplicarRalentizacion(float velocidadLenta, float duracion)
    {
        StopCoroutine("EfectoRalentizar");
        StartCoroutine(EfectoRalentizar(velocidadLenta, duracion));
    }

    private IEnumerator EfectoRalentizar(float velLenta, float dur)
    {
        velocidad = velLenta;
        Debug.Log("¡IMPACTO VENENOSO / SLOW! Velocidad del jugador reducida a: " + velLenta);
        yield return new WaitForSeconds(dur);
        velocidad = velocidadOriginal;
        Debug.Log("¡Efecto de veneno terminado! Velocidad restaurada a: " + velocidadOriginal);
    }
}
