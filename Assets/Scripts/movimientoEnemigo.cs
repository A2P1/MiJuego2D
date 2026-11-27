using UnityEngine;
using UnityEngine.AI; // Necesario para usar NavMeshAgent

public class movimientoEnemigo : MonoBehaviour
{
    public float velocidadPatrulla = 2.2f;
    public float velocidadCombate = 3.8f;
    public float distanciaFrenado = 4f;

    private NavMeshAgent agente;
    private IAEnemigo ia;
    private float tiempoAturdido = 0f;
    private Vector2 velocidadEmpujon;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        ia = GetComponent<IAEnemigo>();

        agente.updateRotation = false;
        agente.updateUpAxis = false;

        // Si nace unos milímetros fuera del NavMesh azul, lo enganchamos al suelo caminable más cercano
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
        {
            agente.Warp(hit.position);
        }
    }

    void Update()
    {
        if (agente == null || !agente.isOnNavMesh) return;
        // 1. Si acaba de recibir el empujón de una bala
        if (tiempoAturdido > 0)
        {
            tiempoAturdido -= Time.deltaTime;
            agente.isStopped = true;
            transform.position += (Vector3)velocidadEmpujon * Time.deltaTime;
            return;
        }

        // 2. Si está vigilando sin saber nada de ti, se queda quieto
        if (ia == null || ia.estadoActual == IAEnemigo.Estado.Vigilando)
        {
            agente.isStopped = true;
            return;
        }

        agente.isStopped = false;

        // 3. Ajustamos velocidad y distancia de frenado según si investiga un ruido o te dispara
        if (ia.estadoActual == IAEnemigo.Estado.Combate)
        {
            agente.speed = velocidadCombate;
            agente.stoppingDistance = distanciaFrenado;
        }
        else
        {
            agente.speed = velocidadPatrulla;
            agente.stoppingDistance = 0.4f;
        }

        // 4. Le decimos al navegador que calcule la ruta rodeando paredes hasta el punto de interés
        agente.SetDestination(ia.puntoDeInteres);

        // 5. Rotamos el sprite del enemigo hacia donde está caminando (o hacia ti si está en combate)
        Vector2 direccionMirada;
        if (ia.estadoActual == IAEnemigo.Estado.Combate)
        {
            direccionMirada = ia.puntoDeInteres - (Vector2)transform.position;
        }
        else
        {
            // Mira hacia el siguiente pasillo/esquina por donde va caminando
            direccionMirada = (Vector2)agente.velocity;
        }

        if (direccionMirada.sqrMagnitude > 0.01f)
        {
            float angulo = Mathf.Atan2(direccionMirada.y, direccionMirada.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angulo);
        }
    }

    public void AplicarEmpujon(Vector2 direccionImpacto, float fuerza)
    {
        tiempoAturdido = 0.1f;
        velocidadEmpujon = direccionImpacto.normalized * fuerza;
    }
}
