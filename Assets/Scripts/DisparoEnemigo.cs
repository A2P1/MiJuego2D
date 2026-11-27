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
    public float alcancePerdigon = 0.45f;

    [Header("Sonido")]
    public AudioClip sonidoDisparo;

    private Transform objetivoJugador;
    private float siguienteDisparo = 0f;
    private IAEnemigo ia;
    private AudioSource audioSource;

    void Start()
    {
        ia = GetComponent<IAEnemigo>();
        audioSource = GetComponent<AudioSource>();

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
            // Reproducimos el sonido del disparo con variación ligera de tono
            if (audioSource != null && sonidoDisparo != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(sonidoDisparo);
            }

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
