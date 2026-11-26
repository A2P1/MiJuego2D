using UnityEngine;

public class DisparoEnemigo : MonoBehaviour
{
    public GameObject balaEnemigoPrefab;
    public Transform puntoDisparo;
    public float cadenciaDisparo = 1.5f;
    public float rangoDisparo = 8f;

    [Header("Configuración Escopeta (Opcional)")]
    public bool usaEscopeta = false;
    public int perdigones = 5;
    public float dispersion = 25f;
    public float alcancePerdigon = 0.45f; // Tiempo de vida de los perdigones para que no crucen todo el mapa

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
        if (objetivoJugador == null || ia == null || ia.estadoActual != IAEnemigo.Estado.Combate) return;

        float distancia = Vector2.Distance(transform.position, objetivoJugador.position);

        if (distancia <= rangoDisparo && Time.time >= siguienteDisparo)
        {
            if (usaEscopeta)
            {
                DispararEscopeta();
            }
            else
            {
                Instantiate(balaEnemigoPrefab, puntoDisparo.position, puntoDisparo.rotation);
            }
            siguienteDisparo = Time.time + cadenciaDisparo;
        }
    }

    void DispararEscopeta()
    {
        float anguloInicial = -dispersion / 2f;
        float pasoAngulo = (perdigones > 1) ? dispersion / (perdigones - 1) : 0f;

        for (int i = 0; i < perdigones; i++)
        {
            float anguloActual = anguloInicial + (pasoAngulo * i) + Random.Range(-3f, 3f);
            Quaternion rotacionPerdigon = puntoDisparo.rotation * Quaternion.Euler(0, 0, anguloActual);

            GameObject perdigon = Instantiate(balaEnemigoPrefab, puntoDisparo.position, rotacionPerdigon);
            Bala scriptBala = perdigon.GetComponent<Bala>();
            if (scriptBala != null)
            {
                scriptBala.tiempoVida = alcancePerdigon;
            }
        }
    }
}
