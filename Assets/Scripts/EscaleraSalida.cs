using UnityEngine;
using UnityEngine.SceneManagement; // Añadido para cargar directo la victoria
using TMPro;

public class EscaleraSalida : MonoBehaviour
{
    public string nombreSiguientePlanta = "Planta2";
    public bool esEscaleraFinal = false; // Marcar solo en la Planta 4
    public UIEleccionPowerup uiEleccion;
    public TextMeshProUGUI textoContadorEnemigos;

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
        GameObject[] enemigosVivos = GameObject.FindGameObjectsWithTag("Enemy");
        int cantidad = enemigosVivos.Length;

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

            // Si es la última planta, saltamos directo a la Pantalla de Victoria
            if (esEscaleraFinal)
            {
                SceneManager.LoadScene(nombreSiguientePlanta);
            }
            else if (uiEleccion != null)
            {
                uiEleccion.MostrarOpciones(nombreSiguientePlanta);
            }
        }
    }
}
