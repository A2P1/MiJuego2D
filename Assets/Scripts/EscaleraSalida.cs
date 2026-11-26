using UnityEngine;

public class EscaleraSalida : MonoBehaviour
{
    public string nombreSiguientePlanta = "Planta2"; // Nombre de la escena del siguiente piso
    public UIEleccionPowerup uiEleccion;

    private SpriteRenderer sr;
    private bool estaAbierta = false;
    private bool yaUsada = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.red; // Empieza roja (bloqueada)
    }

    void Update()
    {
        if (estaAbierta) return;

        // Contamos cuántos objetos con el Tag "Enemy" quedan vivos en la escena
        GameObject[] enemigosVivos = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemigosVivos.Length == 0)
        {
            AbrirEscalera();
        }
    }

    void AbrirEscalera()
    {
        estaAbierta = true;
        if (sr != null) sr.color = Color.green; // Se pone verde al despejar el piso
        Debug.Log("¡Planta despejada! Escalera desbloqueada.");
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (estaAbierta && !yaUsada && otro.CompareTag("Player"))
        {
            yaUsada = true;
            if (uiEleccion != null)
            {
                uiEleccion.MostrarOpciones(nombreSiguientePlanta);
            }
        }
    }
}
