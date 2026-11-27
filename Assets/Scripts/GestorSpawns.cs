using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class GestorSpawns : MonoBehaviour
{
    [System.Serializable]
    public struct TipoEnemigoSpawn
    {
        public string nombre;
        public GameObject prefabEnemigo;
        [Range(0, 100)]
        public int pesoAparicion;
    }

    [Header("Configuración de Enemigos")]
    public TipoEnemigoSpawn[] listaEnemigos;
    public int minimoEnemigos = 50;
    public int maximoEnemigos = 60;

    [Header("Configuración de Zonas de Spawn")]
    public Transform contenedorPuntos;
    public float radioPorZona = 3.5f;   // Tamaño de la habitación/zona alrededor de cada punto
    public LayerMask capaObstaculos;    // Marca "Obstaculos" para que no nazcan dentro de muros
    public bool rotacionAleatoria = true;

    void Start()
    {
        GenerarEnemigosPorZonas();
    }

    void GenerarEnemigosPorZonas()
    {
        if (contenedorPuntos == null || listaEnemigos.Length == 0 || contenedorPuntos.childCount == 0) return;

        List<Transform> zonas = new List<Transform>();
        foreach (Transform punto in contenedorPuntos)
        {
            zonas.Add(punto);
        }

        int totalDeseado = Random.Range(minimoEnemigos, maximoEnemigos + 1);
        int enemigosCreados = 0;
        int intentosMaximos = totalDeseado * 10; // Seguridad para evitar bucles infinitos
        int intentos = 0;

        while (enemigosCreados < totalDeseado && intentos < intentosMaximos)
        {
            intentos++;

            // Elegimos una de tus zonas (habitaciones) al azar
            Transform zonaElegida = zonas[Random.Range(0, zonas.Count)];

            // Buscamos una posición aleatoria dentro del círculo de esa habitación
            Vector2 offsetAleatorio = Random.insideUnitCircle * radioPorZona;
            Vector2 posicionPrueba = (Vector2)zonaElegida.position + offsetAleatorio;

            // Comprobamos que no haya pared/caja Y que esté sobre la malla azul caminable (NavMesh)
            Collider2D choque = Physics2D.OverlapCircle(posicionPrueba, 0.5f, capaObstaculos);
            NavMeshHit hitNavMesh;
            bool esSueloCaminable = NavMesh.SamplePosition(posicionPrueba, out hitNavMesh, 0.3f, NavMesh.AllAreas);

            if (choque == null && esSueloCaminable)
            {
                GameObject prefabElegido = ElegirEnemigoPorPeso();
                if (prefabElegido != null)
                {
                    Quaternion rotacion = rotacionAleatoria
                        ? Quaternion.Euler(0, 0, Random.Range(0f, 360f))
                        : zonaElegida.rotation;

                    Instantiate(prefabElegido, hitNavMesh.position, rotacion);
                    enemigosCreados++;
                }
            }

        }
    }

    GameObject ElegirEnemigoPorPeso()
    {
        int sumaTotalPesos = 0;
        foreach (var item in listaEnemigos) sumaTotalPesos += item.pesoAparicion;

        int numeroAleatorio = Random.Range(0, sumaTotalPesos);
        int acumulado = 0;

        foreach (var item in listaEnemigos)
        {
            acumulado += item.pesoAparicion;
            if (numeroAleatorio < acumulado)
            {
                return item.prefabEnemigo;
            }
        }
        return listaEnemigos[0].prefabEnemigo;
    }

    // Dibuja un círculo verde alrededor de cada zona en la ventana Scene para que veas qué área cubre
    void OnDrawGizmos()
    {
        if (contenedorPuntos == null) return;
        Gizmos.color = new Color(0f, 1f, 0.5f, 0.4f);
        foreach (Transform punto in contenedorPuntos)
        {
            Gizmos.DrawWireSphere(punto.position, radioPorZona);
        }
    }
}
