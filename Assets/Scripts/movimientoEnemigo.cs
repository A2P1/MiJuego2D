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
        temporizadorPausa = Random.Range(0.5f, 2f);
    }

    void Update()
    {
        if (agente == null || !agente.isOnNavMesh) return;

        // 1. Empujón suave sin que el NavMeshAgent pegue acelerones
        if (empujeActual.magnitude > 0.05f)
        {
            agente.isStopped = true;
            agente.velocity = Vector3.zero; // Anulamos cualquier aceleración interna del NavMeshAgent
            transform.position += (Vector3)(empujeActual * Time.deltaTime);
            empujeActual = Vector2.Lerp(empujeActual, Vector2.zero, 6f * Time.deltaTime);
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

    public void AplicarEmpujon(Vector2 direccionBala, float fuerza)
    {
        // Elegimos un ángulo al azar entre -75° (izquierda-atrás) y +75° (derecha-atrás)
        float anguloAleatorio = Random.Range(-180f, 180f);

        // Rotamos la dirección de la bala con ese ángulo para que nunca vaya hacia ti
        Vector2 direccionAleatoria = Quaternion.Euler(0, 0, anguloAleatorio) * direccionBala.normalized;

        empujeActual = direccionAleatoria * fuerza;
    }

}
