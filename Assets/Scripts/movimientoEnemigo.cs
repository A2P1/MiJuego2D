using UnityEngine;
using UnityEngine.AI;

public class movimientoEnemigo : MonoBehaviour
{
    [Header("Velocidades y Distancias")]
    public float velocidadPatrulla = 1.6f;     // Camina despacio mientras vigila
    public float velocidadPersecucion = 3.2f;  // Corre rápido al investigar o combatir
    public float distanciaFrenado = 4.5f;      // Distancia a la que se detiene para disparar
    public float velocidadGiro = 8f;

    [Header("Patrulla")]
    public float radioPatrulla = 5f;
    public float pausaEntrePuntos = 2f;

    [Header("Empujón")]
    public float duracionEmpujon = 0.1f;       // Igual que el jugador

    private NavMeshAgent agente;
    private IAEnemigo ia;
    private Rigidbody2D rb;
    private float temporizadorPausa = 0f;
    private float tiempoEmpujon = 0f;
    private float radioCuerpo = 0.3f;
    private const float margenPared = 0.05f;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        ia = GetComponent<IAEnemigo>();

        // Mismo sistema que el jugador: un Rigidbody2D al que le damos velocidad
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.linearVelocity = Vector2.zero;
        // Radio aproximado del enemigo para detectar paredes con precisión
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) radioCuerpo = Mathf.Min(col.bounds.extents.x, col.bounds.extents.y) * 0.9f;

        agente.updateRotation = false;
        agente.updateUpAxis = false;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
        {
            agente.Warp(hit.position);
        }
        temporizadorPausa = Random.Range(0.5f, 2f);
    }

    void Update()
    {
        if (agente == null) return;

        // EMPUJÓN: mientras dura, el Rigidbody2D mueve al enemigo y el agente está apagado
        if (tiempoEmpujon > 0f)
        {
            tiempoEmpujon -= Time.deltaTime;
            if (tiempoEmpujon <= 0f) TerminarEmpujon();
            return;
        }

        if (!agente.isOnNavMesh) return;

        // 2. ESTADO VIGILANDO: Patrulla tranquila por la zona
        if (ia.estadoActual == IAEnemigo.Estado.Vigilando)
        {
            agente.speed = velocidadPatrulla;

            if (!agente.pathPending && agente.remainingDistance <= 0.4f)
            {
                agente.isStopped = true;
                temporizadorPausa -= Time.deltaTime;

                if (temporizadorPausa <= 0f)
                {
                    ElegirNuevoPuntoPatrulla();
                    temporizadorPausa = Random.Range(pausaEntrePuntos * 0.7f, pausaEntrePuntos * 1.4f);
                }
            }
            else
            {
                agente.isStopped = false;
                if (agente.velocity.sqrMagnitude > 0.1f)
                {
                    GirarHacia((Vector2)transform.position + (Vector2)agente.velocity);
                }
            }
            return;
        }

        // 3. ESTADOS INVESTIGANDO O COMBATE: Avanza hasta distancia de disparo y se detiene
        agente.speed = velocidadPersecucion;
        float distanciaAlObjetivo = Vector2.Distance(transform.position, ia.puntoDeInteres);

        if (distanciaAlObjetivo > distanciaFrenado || ia.estadoActual == IAEnemigo.Estado.Investigando)
        {
            agente.isStopped = false;
            agente.SetDestination(ia.puntoDeInteres);
        }
        else
        {
            agente.isStopped = true;
        }

        GirarHacia(ia.puntoDeInteres);
    }
    void FixedUpdate()
    {
        if (tiempoEmpujon <= 0f || ia == null) return;

        Vector2 velocidad = rb.linearVelocity;
        float distanciaPaso = velocidad.magnitude * Time.fixedDeltaTime;
        if (distanciaPaso <= 0f) return;

        // Miramos si hay una pared en el camino de este paso; si la hay, el empujón se corta
        RaycastHit2D choque = Physics2D.CircleCast(rb.position, radioCuerpo, velocidad.normalized, distanciaPaso + margenPared, ia.capaObstaculos);
        if (choque.collider != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    void ElegirNuevoPuntoPatrulla()
    {
        Vector2 puntoAleatorio = (Vector2)transform.position + Random.insideUnitCircle * radioPatrulla;
        if (NavMesh.SamplePosition(puntoAleatorio, out NavMeshHit hit, radioPatrulla, NavMesh.AllAreas))
        {
            agente.isStopped = false;
            agente.SetDestination(hit.position);
        }
    }

    void GirarHacia(Vector2 destino)
    {
        Vector2 direccion = destino - (Vector2)transform.position;
        if (direccion.sqrMagnitude > 0.01f)
        {
            float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
            Quaternion rotacionObjetivo = Quaternion.Euler(0, 0, angulo);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, velocidadGiro * Time.deltaTime);
        }
    }

    // Igual que MovimientoJugador.AplicarEmpujon: velocidad al Rigidbody2D durante un instante
    public void AplicarEmpujon(Vector2 direccionBala, float fuerza)
    {
        if (agente != null) agente.enabled = false;   // El agente no debe pelearse con el empujón
        tiempoEmpujon = duracionEmpujon;
        rb.linearVelocity = direccionBala.normalized * fuerza;
    }

    void TerminarEmpujon()
    {
        rb.linearVelocity = Vector2.zero;

        // Volvemos a encender el agente colocándolo sobre el NavMesh (también lo saca de las paredes)
        agente.enabled = true;
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
        {
            agente.Warp(hit.position);
        }
    }
}