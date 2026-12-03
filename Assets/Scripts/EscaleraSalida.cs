using UnityEngine;
using TMPro; // Necesario para actualizar el texto en pantalla

public class EscaleraSalida : MonoBehaviour
{
    public string nombreSiguientePlanta = "Planta2";
    public UIEleccionPowerup uiEleccion;
    public TextMeshProUGUI textoContadorEnemigos; // Arrastraremos aquí TextoEnemigosRestantes

    private SpriteRenderer sr;
    private bool estaAbierta = false;
    private bool yaUsada = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.red;
    }

    void Update()
    {
        // Contamos cuántos enemigos siguen vivos en la escena
        GameObject[] enemigosVivos = GameObject.FindGameObjectsWithTag("Enemy");
        int cantidad = enemigosVivos.Length;

        // Actualizamos el texto en pantalla
        if (textoContadorEnemigos != null)
        {
            if (cantidad > 0)
            {
                textoContadorEnemigos.text = "Enemigos: " + cantidad;
                textoContadorEnemigos.color = Color.white;
            }
            else
            {
                textoContadorEnemigos.text = "¡Planta despejada! Ve a la escalera";
                textoContadorEnemigos.color = Color.green;
            }
        }

        if (!estaAbierta && cantidad == 0)
        {
            AbrirEscalera();
        }
    }

    void AbrirEscalera()
    {
        estaAbierta = true;
        if (sr != null) sr.color = Color.green;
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
