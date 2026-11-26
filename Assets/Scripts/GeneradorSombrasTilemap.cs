using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(CompositeCollider2D))]
public class GeneradorSombrasTilemap : MonoBehaviour
{
    public bool sombreadoPropio = true; // Si las paredes también se oscurecen por dentro

    void Start()
    {
        GenerarSombras();
    }

    public void GenerarSombras()
    {
        // Limpiamos sombras antiguas si existieran
        foreach (Transform hijo in transform)
        {
            if (hijo.name.StartsWith("SombraPared_"))
            {
                Destroy(hijo.gameObject);
            }
        }

        CompositeCollider2D composite = GetComponent<CompositeCollider2D>();

        // Recorremos cada bloque continuo de paredes del Tilemap
        for (int i = 0; i < composite.pathCount; i++)
        {
            Vector2[] puntos2D = new Vector2[composite.GetPathPointCount(i)];
            composite.GetPath(i, puntos2D);

            // Convertimos los puntos 2D a Vector3 para el ShadowCaster2D
            Vector3[] puntos3D = new Vector3[puntos2D.Length];
            for (int j = 0; j < puntos2D.Length; j++)
            {
                puntos3D[j] = puntos2D[j];
            }

            // Creamos un objeto hijo para este bloque de muro
            GameObject objetoSombra = new GameObject("SombraPared_" + i);
            objetoSombra.transform.SetParent(transform, false);

            ShadowCaster2D caster = objetoSombra.AddComponent<ShadowCaster2D>();
            caster.selfShadows = sombreadoPropio;

            // Asignamos la silueta exacta del muro mediante reflexión (compatible con Unity 6)
            var campoShape = typeof(ShadowCaster2D).GetField("m_ShapePath", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (campoShape != null)
            {
                campoShape.SetValue(caster, puntos3D);
            }

            var metodoUpdate = typeof(ShadowCaster2D).GetMethod("OnEnable", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (metodoUpdate != null)
            {
                metodoUpdate.Invoke(caster, null);
            }
        }
    }
}
