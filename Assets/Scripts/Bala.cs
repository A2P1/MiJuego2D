using UnityEngine;

public class Bala : MonoBehaviour
{
    public float velocidad = 15f;
    public float tiempoVida = 2f;
    public int dano = 1;
    public float fuerzaEmpujon = 6f;
    public GameObject efectoImpactoPrefab;
    public bool esBalaDeJugador = true;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * velocidad;
        Destroy(gameObject, tiempoVida);
    }

    void OnTriggerEnter2D(Collider2D objetoTocado)
    {
        // Dirección real de vuelo de la bala (no depende de cómo esté girado el prefab)
        Vector2 direccionImpacto = rb.linearVelocity.normalized;

        // Evitamos el fuego amigo
        if (esBalaDeJugador && objetoTocado.CompareTag("Player")) return;
        if (!esBalaDeJugador && objetoTocado.CompareTag("Enemy")) return;

        // Generamos las chispas al chocar
        if (efectoImpactoPrefab != null)
        {
            Instantiate(efectoImpactoPrefab, transform.position, Quaternion.identity);
        }

        // 1. Si es bala del jugador y toca a un enemigo
        if (esBalaDeJugador && objetoTocado.CompareTag("Enemy"))
        {
            Salud saludEnemigo = objetoTocado.GetComponent<Salud>();
            if (saludEnemigo != null) saludEnemigo.RecibirDano(dano);

            movimientoEnemigo movEnemigo = objetoTocado.GetComponent<movimientoEnemigo>();
            if (movEnemigo != null) movEnemigo.AplicarEmpujon(direccionImpacto, fuerzaEmpujon);
        }
        // 2. Si es bala del enemigo y toca al jugador
        else if (!esBalaDeJugador && objetoTocado.CompareTag("Player"))
        {
            Salud saludJugador = objetoTocado.GetComponent<Salud>();
            if (saludJugador != null) saludJugador.RecibirDano(dano);

            MovimientoJugador movJugador = objetoTocado.GetComponent<MovimientoJugador>();
            if (movJugador != null) movJugador.AplicarEmpujon(direccionImpacto, fuerzaEmpujon);
        }
        // 3. Tanto tus balas como las de los enemigos pueden romper muebles y cajas
        else if (objetoTocado.CompareTag("Destruible"))
        {
            Salud saludMueble = objetoTocado.GetComponent<Salud>();
            if (saludMueble != null) saludMueble.RecibirDano(dano);
        }

        Destroy(gameObject);
    }
}
