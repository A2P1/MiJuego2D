using UnityEngine;

public class VisibilidadEnemigo : MonoBehaviour
{
    public LayerMask capaObstaculos; // Capa "Obstaculos" (Paredes y puertas ocultas)
    public float distanciaMaximaVista = 18f;
    public float duracionMemoria = 5f;

    [Tooltip("Márcalo en cofres, cajas y objetos para que no vuelvan a desaparecer tras descubrirlos")]
    public bool recordarParaSiempre = false;

    private Transform jugador;
    private SpriteRenderer[] todosLosSprites;
    private MeshRenderer[] todasLasMallas;
    private float temporizadorVisible = 0f;
    private bool yaDescubierto = false;

    void Start()
    {
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null) jugador = objJugador.transform;

        todosLosSprites = GetComponentsInChildren<SpriteRenderer>(true);
        todasLasMallas = GetComponentsInChildren<MeshRenderer>(true);
    }

    void LateUpdate()
    {
        if (jugador == null) return;

        // Si ya fue descubierto y es un objeto estático, se queda visible para siempre
        if (recordarParaSiempre && yaDescubierto)
        {
            AplicarVisibilidad(true);
            return;
        }

        Vector2 direccion = transform.position - jugador.position;
        float distancia = direccion.magnitude;

        if (distancia <= distanciaMaximaVista)
        {
            RaycastHit2D choque = Physics2D.Raycast(jugador.position, direccion.normalized, distancia, capaObstaculos);
            if (choque.collider == null)
            {
                temporizadorVisible = duracionMemoria;
                yaDescubierto = true;
            }
        }

        if (temporizadorVisible > 0)
        {
            temporizadorVisible -= Time.deltaTime;
        }

        bool esVisible = (temporizadorVisible > 0);
        AplicarVisibilidad(esVisible);
    }

    void AplicarVisibilidad(bool estado)
    {
        foreach (var sr in todosLosSprites)
        {
            if (sr.gameObject.name == "IconoAlerta" && !sr.gameObject.activeSelf) continue;
            sr.enabled = estado;
        }

        foreach (var mr in todasLasMallas)
        {
            mr.enabled = estado;
        }
    }
}
