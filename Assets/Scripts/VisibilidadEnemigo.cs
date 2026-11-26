using UnityEngine;

public class VisibilidadEnemigo : MonoBehaviour
{
    public LayerMask capaObstaculos; // Capa "Obstaculos" (Paredes)
    public float distanciaMaximaVista = 12f;

    private Transform jugador;
    private SpriteRenderer[] todosLosSprites;
    private MeshRenderer[] todasLasMallas; // Para ocultar también su cono de visión

    void Start()
    {
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null) jugador = objJugador.transform;

        // Recogemos todos los dibujos del enemigo (cuerpo, arma, icono y cono)
        todosLosSprites = GetComponentsInChildren<SpriteRenderer>(true);
        todasLasMallas = GetComponentsInChildren<MeshRenderer>(true);
    }

    void LateUpdate()
    {
        if (jugador == null) return;

        Vector2 direccion = transform.position - jugador.position;
        float distancia = direccion.magnitude;

        bool esVisible = false;

        if (distancia <= distanciaMaximaVista)
        {
            // Lanzamos un rayo desde el jugador hacia el enemigo; si no hay pared, es visible
            RaycastHit2D choque = Physics2D.Raycast(jugador.position, direccion.normalized, distancia, capaObstaculos);
            if (choque.collider == null)
            {
                esVisible = true;
            }
        }

        // Encendemos o apagamos sus gráficos según si hay línea de visión directa
        foreach (var sr in todosLosSprites)
        {
            // No reactivamos el IconoAlerta si el enemigo está vigilando
            if (sr.gameObject.name == "IconoAlerta" && !sr.gameObject.activeSelf) continue;
            sr.enabled = esVisible;
        }

        foreach (var mr in todasLasMallas)
        {
            mr.enabled = esVisible;
        }
    }
}
