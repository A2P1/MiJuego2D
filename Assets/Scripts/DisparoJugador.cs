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
    private float multiplicadorDanoArma = 1f;

    [Header("Visuales de Armas")]
    public SpriteRenderer spriteRendererArma;
    public Sprite spritePistola;
    public Vector3 escalaPistola = new Vector3(0.6f, 0.15f, 1f); // La escala actual de tu palito
    public Sprite spriteMetralleta;
    public Vector3 escalaMetralleta = new Vector3(1f, 1f, 1f);
    public Sprite spriteEscopeta;
    public Vector3 escalaEscopeta = new Vector3(1f, 1f, 1f);     // Proporción 1:1 sin estirar
    public Vector2 offsetPuntaPistola = new Vector2(0.8f, -0.2f);
    public Vector2 offsetPuntaLarga = new Vector2(1.1f, -0.2f);

    [Header("Mejoras Acumuladas")]
    public int bonusDano = 0;
    public float multiplicadorCadencia = 1f;
    private float cadenciaBaseArma = 0.25f;

    [Header("Sonidos")]
    public AudioClip sonidoPistola;
    [Range(0f, 1f)] public float volumenPistola = 0.4f;
    public AudioClip sonidoEscopeta;
    [Range(0f, 1f)] public float volumenEscopeta = 0.5f;
    private AudioSource audioSource;

    [Header("Configuración Escopeta")]
    public int perdigonesEscopeta = 5;
    public float dispersionEscopeta = 25f;

    private float siguienteDisparo = 0f;
    private SistemaRuido sistemaRuido;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        sistemaRuido = GetComponent<SistemaRuido>();
        cadenciaBaseArma = cadenciaDisparo;
        RecalcularCadencia();
        ActualizarVisualArma();
    }

    void Update()
    {
        if (Time.time < siguienteDisparo) return;

        bool quiereDisparar = false;

        if (armaActual == TipoArma.Metralleta)
        {
            quiereDisparar = Mouse.current.leftButton.isPressed;
        }
        else
        {
            quiereDisparar = Mouse.current.leftButton.wasPressedThisFrame;
        }

        if (quiereDisparar)
        {
            if (audioSource != null) audioSource.pitch = Random.Range(0.92f, 1.08f);

            if (armaActual == TipoArma.Escopeta)
            {
                DispararEscopeta();
                if (audioSource != null && sonidoEscopeta != null)
                    audioSource.PlayOneShot(sonidoEscopeta, volumenEscopeta);
            }
            else
            {
                DispararUnaBala(puntoDisparo.rotation);
                if (audioSource != null && sonidoPistola != null)
                    audioSource.PlayOneShot(sonidoPistola, volumenPistola);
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
            scriptBala.dano = Mathf.Max(1, danoCalculado);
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
        ActualizarVisualArma();
    }

    public void EquiparEscopeta(float nuevaCadencia)
    {
        armaActual = TipoArma.Escopeta;
        cadenciaBaseArma = nuevaCadencia;
        multiplicadorDanoArma = 0.5f;
        RecalcularCadencia();
        ActualizarVisualArma();
    }

    public void ActualizarVisualArma()
    {
        if (spriteRendererArma == null) return;

        spriteRendererArma.color = Color.white;

        if (armaActual == TipoArma.Escopeta)
        {
            if (spriteEscopeta != null) spriteRendererArma.sprite = spriteEscopeta;
            spriteRendererArma.transform.localScale = escalaEscopeta;
            if (puntoDisparo != null) puntoDisparo.localPosition = offsetPuntaLarga;
        }
        else if (armaActual == TipoArma.Metralleta)
        {
            if (spriteMetralleta != null) spriteRendererArma.sprite = spriteMetralleta;
            spriteRendererArma.transform.localScale = escalaMetralleta;
            if (puntoDisparo != null) puntoDisparo.localPosition = offsetPuntaLarga;
        }
        else
        {
            if (spritePistola != null) spriteRendererArma.sprite = spritePistola;
            spriteRendererArma.transform.localScale = escalaPistola;
            if (puntoDisparo != null) puntoDisparo.localPosition = offsetPuntaPistola;
        }
    }

}
