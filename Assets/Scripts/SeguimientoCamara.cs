using UnityEngine;

public class SeguimientoCamara : MonoBehaviour
{
    public Transform objetivo; // Aquí arrastraremos al Jugador
    public float suavizado = 5f; // Qué tan suave te sigue la cámara (más alto = más pegada)

    void LateUpdate()
    {
        if (objetivo != null)
        {
            // Mantenemos siempre la Z de la cámara en -10 para que no deje de ver el mapa
            Vector3 posicionDeseada = new Vector3(objetivo.position.x, objetivo.position.y, -10f);

            // Movemos la cámara suavemente desde donde está hasta donde va el jugador
            transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);
        }
    }
}
