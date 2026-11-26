using UnityEngine;

public class DisparoEnemigo : MonoBehaviour
{
    public GameObject balaEnemigoPrefab;
    public Transform puntoDisparo;
    public float cadenciaDisparo = 1.5f;
    public float rangoDisparo = 8f;

    private Transform objetivoJugador;
    private float siguienteDisparo = 0f;
    private IAEnemigo ia;

    void Start()
    {
        ia = GetComponent<IAEnemigo>();
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null) objetivoJugador = jugador.transform;
        siguienteDisparo = Time.time + 1f;
    }

    void Update()
    {
        // Solo dispara si la IA está en modo Combate (te tiene a la vista)
        if (objetivoJugador == null || ia == null || ia.estadoActual != IAEnemigo.Estado.Combate) return;

        float distancia = Vector2.Distance(transform.position, objetivoJugador.position);

        if (distancia <= rangoDisparo && Time.time >= siguienteDisparo)
        {
            Disparar();
            siguienteDisparo = Time.time + cadenciaDisparo;
        }
    }

    void Disparar()
    {
        Instantiate(balaEnemigoPrefab, puntoDisparo.position, puntoDisparo.rotation);
    }
}
