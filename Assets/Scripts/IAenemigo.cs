using UnityEngine;

public class IAEnemigo : MonoBehaviour
{
    public enum Estado { Vigilando, Investigando, Combate }
    public Estado estadoActual = Estado.Vigilando;

    [Header("Sentidos")]
    public float distanciaVision = 9f;      // Qué tan lejos ve
    [Range(0, 360)]
    public float anguloVision = 110f;       // Amplitud de su cono de visión (110 grados)
    public LayerMask capaObstaculos;        // Aquí elegiremos "Obstaculos" (Paredes)
    public float memoriaCombate = 5f;       // Segundos que sigue persiguiéndote tras perderte de vista

    [Header("Icono de Alerta")]
    public GameObject objetoIconoAlerta;    // El objeto hijo "IconoAlerta" encima de su cabeza
    public SpriteRenderer spriteIcono;      // El SpriteRenderer de "IconoAlerta"
    public Sprite iconoDuda;                // Opcional: para cuando dibujes tu "?"
    public Sprite iconoPeligro;             // Opcional: para cuando dibujes tu "!"

    [HideInInspector] public Vector2 puntoDeInteres; // Último lugar donde te vio o te oyó
    private Transform objetivoJugador;
    private SistemaRuido ruidoJugador;
    private float tiempoBuscando = 0f;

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

        // 1. Si nos VE directamente, entra en Combate y reinicia los 5 segundos de persecución
        if (PuedeVerAlJugador())
        {
            estadoActual = Estado.Combate;
            puntoDeInteres = objetivoJugador.position;
            tiempoBuscando = memoriaCombate;
        }
        // 2. Si ya estaba en Combate, mantiene la persecución activa durante los 5 segundos aunque te alejes
        else if (estadoActual == Estado.Combate)
        {
            tiempoBuscando -= Time.deltaTime;
            puntoDeInteres = objetivoJugador.position; // Sigue rastreando tu posición mientras dura la alerta roja

            if (tiempoBuscando <= 0)
            {
                // Pasados los 5 segundos sin verte, baja a Investigar la última posición durante 3s
                estadoActual = Estado.Investigando;
                tiempoBuscando = 3f;
            }
        }
        // 3. Si NO estaba en Combate y nos OYE, pasa a Investigar el ruido
        else if (PuedeOirAlJugador())
        {
            estadoActual = Estado.Investigando;
            puntoDeInteres = objetivoJugador.position;
            tiempoBuscando = 4f;
        }
        // 4. Si estaba Investigando y ya no oye nada, agota el tiempo y vuelve a Vigilar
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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distanciaVision);

        Vector3 limiteIzq = Quaternion.Euler(0, 0, anguloVision / 2f) * transform.right * distanciaVision;
        Vector3 limiteDer = Quaternion.Euler(0, 0, -anguloVision / 2f) * transform.right * distanciaVision;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + limiteIzq);
        Gizmos.DrawLine(transform.position, transform.position + limiteDer);
    }
}
