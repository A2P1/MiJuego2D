using UnityEngine;
using UnityEngine.AI;

public class movimientoEnemigo : MonoBehaviour
{
    [Header("Velocidades y Distancias")]
    public float velocidadPatrulla = 1.6f;     // Camina despacio mientras vigila
    public float velocidadPersecucion = 3.2f;  // Corre rápido al investigar o combatir
    public float distanciaFrenado = 4.5f;      // Distancia ideal para disparar
    public float distanciaRetroceso = 2.5f;    // Si te acercas más de esto, retrocede disparando
    public float velocidadGiro = 8f;

    [Header("Patrulla")]
    public float radioPatrulla = 5f;
    public float pausaEntrePuntos = 2f;

    private NavMeshAgent agente;
    private IAEnemigo ia;
    private Vector2 empujeActual;
    private float temporizadorPausa = 0f;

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
        temporizadorPausa = Random.Range(0.5f, 2f); // Desfasamos las pausas para que no se muevan todos a la vez
    }

    void Update()
    {
        if (agente == null || !agente.isOnNavMesh) return;

        // 1. Si recibe el impacto de una bala, aplicamos el retroceso físico
        if (empujeActual.magnitude > 0.2f)
        {
            agente.Move(empujeActual * Time.deltaTime);
            empujeActual = Vector2.Lerp(empujeActual, Vector2.zero, 10f * Time.deltaTime);
            return;
        }

        // 2. ESTADO VIGILANDO: Patrulla tranquila por la zona
        if (ia.estadoActual == IAEnemigo.Estado.Vigilando)
        {
            agente.speed = velocidadPatrulla;

            // Si ya llegó a su punto de patrulla (o no tiene camino), espera un poco y elige otro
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
                // Mira hacia donde camina
                if (agente.velocity.sqrMagnitude > 0.1f)
                {
                    GirarHacia((Vector2)transform.position + (Vector2)agente.velocity);
                }
            }
            return;
        }

        // 3. ESTADOS INVESTIGANDO O COMBATE
        agente.speed = velocidadPersecucion;
        float distanciaAlObjetivo = Vector2.Distance(transform.position, ia.puntoDeInteres);

        // En Combate, si te pegas mucho a él (ej. vas con escopeta), intenta retroceder un poco
        if (ia.estadoActual == IAEnemigo.Estado.Combate && distanciaAlObjetivo < distanciaRetroceso)
        {
            agente.isStopped = false;
            Vector2 direccionOpuesta = ((Vector2)transform.position - ia.puntoDeInteres).normalized;
            Vector2 puntoRetroceso = (Vector2)transform.position + direccionOpuesta * 2f;

            if (NavMesh.SamplePosition(puntoRetroceso, out NavMeshHit hitRetro, 1.5f, NavMesh.AllAreas))
            {
                agente.SetDestination(hitRetro.position);
            }
        }
        // Si está lejos, avanza hacia ti o hacia el ruido
        else if (distanciaAlObjetivo > distanciaFrenado || ia.estadoActual == IAEnemigo.Estado.Investigando)
        {
            agente.isStopped = false;
            agente.SetDestination(ia.puntoDeInteres);
        }
        // Si está a distancia óptima de disparo, se detiene y apunta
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

    public void AplicarEmpujon(Vector2 direccion, float fuerza)
    {
        empujeActual = direccion.normalized * fuerza;
    }
}

