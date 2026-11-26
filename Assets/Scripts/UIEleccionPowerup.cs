using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIEleccionPowerup : MonoBehaviour
{
    public GameObject panelEleccion;
    public DatosPowerup[] todosLosPowerups; // Arrastraremos aquí tus 6 powerups

    [Header("Tarjeta 1 (Izquierda)")]
    public Button boton1;
    public TextMeshProUGUI textoTarjeta1;
    public Image fondoTarjeta1;

    [Header("Tarjeta 2 (Derecha)")]
    public Button boton2;
    public TextMeshProUGUI textoTarjeta2;
    public Image fondoTarjeta2;

    private DatosPowerup opcion1;
    private DatosPowerup opcion2;
    private GestorPowerupsJugador gestorJugador;
    private string nombreSiguienteEscena;

    void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null) gestorJugador = jugador.GetComponent<GestorPowerupsJugador>();
    }

    public void MostrarOpciones(string siguientePlanta)
    {
        nombreSiguienteEscena = siguientePlanta;
        if (todosLosPowerups.Length < 2) return;

        // Elegimos dos powerups distintos al azar
        int indice1 = Random.Range(0, todosLosPowerups.Length);
        int indice2 = Random.Range(0, todosLosPowerups.Length);
        while (indice2 == indice1)
        {
            indice2 = Random.Range(0, todosLosPowerups.Length);
        }

        opcion1 = todosLosPowerups[indice1];
        opcion2 = todosLosPowerups[indice2];

        // Rellenamos la Tarjeta 1
        textoTarjeta1.text = "<b>" + opcion1.nombrePowerup + "</b>\n\n" + opcion1.descripcion;
        if (fondoTarjeta1 != null) fondoTarjeta1.color = opcion1.colorFicha;

        // Rellenamos la Tarjeta 2
        textoTarjeta2.text = "<b>" + opcion2.nombrePowerup + "</b>\n\n" + opcion2.descripcion;
        if (fondoTarjeta2 != null) fondoTarjeta2.color = opcion2.colorFicha;

        // Pausamos el juego y mostramos el panel
        Time.timeScale = 0f;
        panelEleccion.SetActive(true);
    }

    public void ElegirOpcion1()
    {
        ConfirmarEleccion(opcion1);
    }

    public void ElegirOpcion2()
    {
        ConfirmarEleccion(opcion2);
    }

    void ConfirmarEleccion(DatosPowerup elegido)
    {
        if (gestorJugador != null)
        {
            gestorJugador.AplicarPowerup(elegido);
        }
        if (ProgresoJugador.instancia != null)
        {
            ProgresoJugador.instancia.GuardarEstadoActual();
        }


        panelEleccion.SetActive(false);
        Time.timeScale = 1f;

        // Si ya tenemos creada la escena de la siguiente planta, la cargamos; si no, recargamos esta para probar
        if (!string.IsNullOrEmpty(nombreSiguienteEscena) && Application.CanStreamedLevelBeLoaded(nombreSiguienteEscena))
        {
            SceneManager.LoadScene(nombreSiguienteEscena);
        }
        else
        {
            Debug.Log("¡Subiendo a la siguiente planta! (Aún no has creado la escena '" + nombreSiguienteEscena + "')");
        }
    }
}
