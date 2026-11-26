using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ConoVisionEnemigo : MonoBehaviour
{
    public int calidadCono = 40; // Cuántos rayos lanza (más alto = borde más suave)
    public Color colorVigilando = new Color(1f, 1f, 0.5f, 0.15f); // Amarillo muy suave
    public Color colorAlerta = new Color(1f, 0.2f, 0.2f, 0.25f);    // Rojo suave al verte

    private Mesh malla;
    private MeshRenderer renderizador;
    private IAEnemigo ia;

    void Start()
    {
        malla = new Mesh();
        GetComponent<MeshFilter>().mesh = malla;
        renderizador = GetComponent<MeshRenderer>();
        ia = GetComponentInParent<IAEnemigo>();
    }

    // Usamos LateUpdate para dibujarlo justo después de que el enemigo haya girado
    void LateUpdate()
    {
        if (ia == null) return;

        // Cambiamos el color del cono según si está tranquilo o en combate
        renderizador.material.color = (ia.estadoActual == IAEnemigo.Estado.Combate) ? colorAlerta : colorVigilando;

        DibujarCono();
    }

    void DibujarCono()
    {
        float anguloTotal = ia.anguloVision;
        float distancia = ia.distanciaVision;
        LayerMask capaParedes = ia.capaObstaculos;

        // Preparamos los vértices (puntos) y triángulos del abanico
        Vector3[] vertices = new Vector3[calidadCono + 2];
        int[] triangulos = new int[calidadCono * 3];

        // El primer punto es el centro (los ojos del enemigo)
        vertices[0] = Vector3.zero;

        float anguloActual = anguloTotal / 2f;
        float pasoAngulo = anguloTotal / calidadCono;

        for (int i = 0; i <= calidadCono; i++)
        {
            // Calculamos la dirección del rayo en el mundo real
            float anguloRad = (anguloActual + transform.eulerAngles.z) * Mathf.Deg2Rad;
            Vector2 direccionMundo = new Vector2(Mathf.Cos(anguloRad), Mathf.Sin(anguloRad));

            // Lanzamos el láser contra las paredes
            RaycastHit2D choque = Physics2D.Raycast(transform.position, direccionMundo, distancia, capaParedes);

            Vector3 puntoMundo;
            if (choque.collider == null)
            {
                puntoMundo = (Vector2)transform.position + direccionMundo * distancia;
            }
            else
            {
                puntoMundo = choque.point;
            }

            // Convertimos el punto del mundo a coordenadas locales del objeto ConoVision
            vertices[i + 1] = transform.InverseTransformPoint(puntoMundo);

            if (i > 0)
            {
                int idx = (i - 1) * 3;
                triangulos[idx] = 0;
                triangulos[idx + 1] = i;
                triangulos[idx + 2] = i + 1;
            }

            anguloActual -= pasoAngulo;
        }

        malla.Clear();
        malla.vertices = vertices;
        malla.triangles = triangulos;
        malla.RecalculateNormals();
    }
}
