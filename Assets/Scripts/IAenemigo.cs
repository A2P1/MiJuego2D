using UnityEngine;

public class IAEnemigo : MonoBehaviour
{
    public enum Estado { Vigilando, Investigando, Combate }
    public Estado estadoActual = Estado.Vigilando;

    [Header("Sentidos y Táctica")]
    public float distanciaVision = 9f;
    [Range(0, 360)]
    public float anguloVision = 110f;
    public LayerMask capaObstaculos;
    public float memoriaCombate = 5f;
    public float radioLlamadaRefuerzos = 10f; // Distancia a la que avisa a sus compañeros por radio

    [Header("Icono de Alerta")]
    public GameObject objetoIconoAlerta;
    public SpriteRenderer spriteIcono;
    public Sprite iconoDuda;
    public Sprite iconoPeligro;

    [HideInInspector] public Vector2 puntoDeInteres;
    private Transform objetivoJugador;
    private SistemaRuido ruidoJugador;
    private float tiempoBuscando = 0f;
    private float siguienteLlamadaRadio = 0f;

    void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            objetivoJugador = jugador.transform;
            ruidoJugador = jugador.GetComponent<SistemaRuido>();
        }
    }

    void Update()
    {
        if (objetivoJugador == null) return;

        // 1. Si nos VE directamente, entra en Combate, reinicia memoria y pide refuerzos por radio
        if (PuedeVerAlJugador())
        {
            estadoActual = Estado.Combate;
            puntoDeInteres = objetivoJugador.position;
            tiempoBuscando = memoriaCombate;

            if (Time.time >= siguienteLlamadaRadio)
            {
                PedirRefuerzos();
                siguienteLlamadaRadio = Time.time + 3f; // Avisa cada 3 segundos mientras te ve
            }
        }
        // 2. Si estaba en Combate, mantiene la persecución durante 5 segundos aunque te pierdas de vista
        else if (estadoActual == Estado.Combate)
        {
            tiempoBuscando -= Time.deltaTime;
            puntoDeInteres = objetivoJugador.position;

            if (tiempoBuscando <= 0)
            {
                estadoActual = Estado.Investigando;
                tiempoBuscando = 3f;
            }
        }
        // 3. Si NO estaba en Combate y nos OYE, pasa a Investigar
        else if (PuedeOirAlJugador())
        {
            estadoActual = Estado.Investigando;
            puntoDeInteres = objetivoJugador.position;
            tiempoBuscando = 4f;
        }
        // 4. Si estaba Investigando y agota el tiempo, vuelve a Patrullar (Vigilando)
        else if (estadoActual == Estado.Investigando)
        {
            tiempoBuscando -= Time.deltaTime;
            if (tiempoBuscando <= 0)
            {
                estadoActual = Estado.Vigilando;
            }
        }

        ActualizarIconoAlerta();
    }

    // Avisa a los enemigos cercanos para que vengan a apoyar al tiroteo
    void PedirRefuerzos()
    {
        Collider2D[] cercanos = Physics2D.OverlapCircleAll(transform.position, radioLlamadaRefuerzos);
        foreach (Collider2D col in cercanos)
        {
            if (col.gameObject == gameObject) continue;

            IAEnemigo aliado = col.GetComponent<IAEnemigo>();
            // Si el compañero estaba tranquilo o investigando otra cosa, acude hacia el jugador
            if (aliado != null && aliado.estadoActual != Estado.Combate)
            {
                aliado.RecibirAvisoRadio(objetivoJugador.position);
            }
        }
    }

    public void RecibirAvisoRadio(Vector2 posicionAmenaza)
    {
        estadoActual = Estado.Investigando;
        puntoDeInteres = posicionAmenaza;
        tiempoBuscando = 5f;
    }

    bool PuedeVerAlJugador()
    {
        Vector2 direccionAlJugador = (objetivoJugador.position - transform.position);
        float distancia = direccionAlJugador.magnitude;

        if (distancia > distanciaVision) return false;

        float angulo = Vector2.Angle(transform.right, direccionAlJugador.normalized);
        if (angulo > anguloVision / 2f) return false;

        RaycastHit2D choque = Physics2D.Raycast(transform.position, direccionAlJugador.normalized, distancia, capaObstaculos);
        return choque.collider == null;
    }

    bool PuedeOirAlJugador()
    {
        if (ruidoJugador == null) return false;
        float distancia = Vector2.Distance(transform.position, objetivoJugador.position);
        return distancia <= ruidoJugador.radioRuidoActual;
    }

    void ActualizarIconoAlerta()
    {
        if (objetoIconoAlerta == null) return;

        if (estadoActual == Estado.Vigilando)
        {
            objetoIconoAlerta.SetActive(false);
        }
        else
        {
            objetoIconoAlerta.SetActive(true);
            objetoIconoAlerta.transform.rotation = Quaternion.identity;
            objetoIconoAlerta.transform.position = transform.position + new Vector3(0f, 0.8f, 0f);

            if (estadoActual == Estado.Investigando)
            {
                if (iconoDuda != null) spriteIcono.sprite = iconoDuda;
                else if (spriteIcono != null) spriteIcono.color = Color.yellow;
            }
            else if (estadoActual == Estado.Combate)
            {
                if (iconoPeligro != null) spriteIcono.sprite = iconoPeligro;
                else if (spriteIcono != null) spriteIcono.color = Color.red;
            }
        }
    }
}

