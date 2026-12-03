using UnityEngine;
using UnityEngine.InputSystem;

public class DisparoJugador : MonoBehaviour
{
    public enum TipoArma { Pistola, Metralleta, Escopeta }
    public TipoArma armaActual = TipoArma.Pistola;

    [Header("Configuración General")]
    public GameObject balaPrefab;
    public Transform puntoDisparo;
    public float cadenciaDisparo = 0.25f;
    private float multiplicadorDanoArma = 1f; // 1 = daño normal, 0.5 = mitad de daño

    [Header("Mejoras Acumuladas")]
    public int bonusDano = 0;
    public float multiplicadorCadencia = 1f; // 1 = velocidad normal, 0.7 = 30% más rápido
    private float cadenciaBaseArma = 0.25f;

    [Header("Sonidos")]
    public AudioClip sonidoPistola;
    [Range(0f, 1f)] public float volumenPistola = 0.4f;
    public AudioClip sonidoEscopeta;
    [Range(0f, 1f)] public float volumenEscopeta = 0.5f;
    private AudioSource audioSource;


    [Header("Configuración Escopeta")]
    public int perdigonesEscopeta = 5;    // Cuántas balas dispara de golpe
    public float dispersionEscopeta = 25f; // Ángulo total del abanico en grados

    private float siguienteDisparo = 0f;
    private SistemaRuido sistemaRuido;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        sistemaRuido = GetComponent<SistemaRuido>();
        cadenciaBaseArma = cadenciaDisparo;
        RecalcularCadencia();
    }

    void Update()
    {
        if (Time.time < siguienteDisparo) return;

        bool quiereDisparar = false;

        // Si es Metralleta, dispara mientras mantienes pulsado el clic izquierdo
        if (armaActual == TipoArma.Metralleta)
        {
            quiereDisparar = Mouse.current.leftButton.isPressed;
        }
        // Si es Pistola o Escopeta, obliga a hacer clic por cada disparo
        else
        {
            quiereDisparar = Mouse.current.leftButton.wasPressedThisFrame;
        }

        if (quiereDisparar)
        {
            // Variamos ligeramente el tono de forma segura antes de disparar
            if (audioSource != null) audioSource.pitch = Random.Range(0.92f, 1.08f);

            if (armaActual == TipoArma.Escopeta)
            {
                DispararEscopeta();
                if (audioSource != null && sonidoEscopeta != null) audioSource.PlayOneShot(sonidoEscopeta, volumenEscopeta);
            }
            else
            {
                DispararUnaBala(puntoDisparo.rotation);
                if (audioSource != null && sonidoPistola != null) audioSource.PlayOneShot(sonidoPistola, volumenPistola);
            }

            siguienteDisparo = Time.time + cadenciaDisparo;

            if (sistemaRuido != null)
            {
                sistemaRuido.EmitirRuidoDisparo();
            }
        }
    }

    void DispararUnaBala(Quaternion rotacionBala)
    {
        GameObject nuevaBala = Instantiate(balaPrefab, puntoDisparo.position, rotacionBala);
        Bala scriptBala = nuevaBala.GetComponent<Bala>();
        if (scriptBala != null)
        {
            int danoCalculado = Mathf.RoundToInt((scriptBala.dano + bonusDano) * multiplicadorDanoArma);
            scriptBala.dano = Mathf.Max(1, danoCalculado); // Nunca hace menos de 1 de daño
        }
    }

    void DispararEscopeta()
    {
        float anguloInicial = -dispersionEscopeta / 2f;
        float pasoAngulo = dispersionEscopeta / (perdigonesEscopeta - 1);

        for (int i = 0; i < perdigonesEscopeta; i++)
        {
            float anguloActual = anguloInicial + (pasoAngulo * i);
            anguloActual += Random.Range(-3f, 3f);

            Quaternion rotacionPerdigon = puntoDisparo.rotation * Quaternion.Euler(0, 0, anguloActual);

            GameObject perdigon = Instantiate(balaPrefab, puntoDisparo.position, rotacionPerdigon);
            Bala scriptBala = perdigon.GetComponent<Bala>();
            if (scriptBala != null)
            {
                int danoCalculado = Mathf.RoundToInt((scriptBala.dano + bonusDano) * multiplicadorDanoArma);
                scriptBala.dano = Mathf.Max(1, danoCalculado);
                scriptBala.tiempoVida = 1f;
            }
        }
    }

    public void MejorarCadencia(float porcentajeReduccion)
    {
        // Ejemplo: si valor es 0.3, multiplica por 0.7 (hace que todas las armas disparen un 30% más rápido)
        multiplicadorCadencia *= (1f - Mathf.Clamp(porcentajeReduccion, 0.05f, 0.8f));
        RecalcularCadencia();
    }

    public void RecalcularCadencia()
    {
        cadenciaDisparo = Mathf.Max(0.05f, cadenciaBaseArma * multiplicadorCadencia);
    }

    public void EquiparMetralleta(float nuevaCadencia)
    {
        armaActual = TipoArma.Metralleta;
        cadenciaBaseArma = nuevaCadencia;
        multiplicadorDanoArma = 0.5f;
        RecalcularCadencia();
    }

    public void EquiparEscopeta(float nuevaCadencia)
    {
        armaActual = TipoArma.Escopeta;
        cadenciaBaseArma = nuevaCadencia;
        multiplicadorDanoArma = 0.5f;
        RecalcularCadencia();
    }
}
