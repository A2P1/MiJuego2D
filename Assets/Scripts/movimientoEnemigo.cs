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

    [Header("Salto al recibir disparo")]
    public float distanciaSalto = 1.0f;   // Cuánto se desplaza en total
    public float duracionSalto = 0.15f;   // Lo rápido que lo hace

    private NavMeshAgent agente;
    private IAEnemigo ia;
    private float temporizadorPausa = 0f;

    // Estado del salto
    private Vector2 direccionSalto;
    private float tiempoSalto = 0f;
    private bool saltando = false;
    [Range(0f, 180f)]
    public float anguloMaximo = 120f;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        ia = GetComponent<IAEnemigo>();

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
        if (agente == null || !agente.isOnNavMesh) return;

        // 1. SALTO CORTO con duración y distancia fijas
        if (saltando)
        {
            float tAnterior = Mathf.Clamp01(tiempoSalto / duracionSalto);
            tiempoSalto += Time.deltaTime;
            float tActual = Mathf.Clamp01(tiempoSalto / duracionSalto);

            // Ease-out: sale rápido y frena suave (sensación de "brinquito")
            float progreso = EaseOut(tActual) - EaseOut(tAnterior);
            agente.Move((Vector3)(direccionSalto * distanciaSalto * progreso));

            if (ia.estadoActual != IAEnemigo.Estado.Vigilando)
                GirarHacia(ia.puntoDeInteres);

            if (tActual >= 1f)
            {
                saltando = false;
                agente.ResetPath();
                agente.isStopped = false;
            }
            return;
        }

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

    float EaseOut(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }

    // Se mantiene la misma firma para no romper el script que lo llama.
    // 'fuerza' ya no se usa; la distancia se controla con distanciaSalto.
    public void AplicarEmpujon(Vector2 direccionBala, float fuerza)
    {
        bool encontrada = false;

        // Probamos varias direcciones al azar y nos quedamos con la primera que no choque con una pared
        for (int i = 0; i < 6; i++)
        {
            float angulo = Random.Range(-anguloMaximo, anguloMaximo);
            Vector2 candidata = Quaternion.Euler(0, 0, angulo) * direccionBala.normalized;

            Vector3 destino = transform.position + (Vector3)(candidata * distanciaSalto);

            // NavMesh.Raycast devuelve true si hay un borde del NavMesh en medio
            if (!NavMesh.Raycast(transform.position, destino, out NavMeshHit _, NavMesh.AllAreas))
            {
                direccionSalto = candidata;
                encontrada = true;
                break;
            }
        }

        if (!encontrada) return; // Sin hueco libre para saltar, se queda donde está

        tiempoSalto = 0f;
        saltando = true;

        agente.isStopped = true;
        agente.velocity = Vector3.zero;
    }
}