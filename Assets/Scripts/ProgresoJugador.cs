using UnityEngine;
using UnityEngine.SceneManagement;

public class ProgresoJugador : MonoBehaviour
{
    public static ProgresoJugador instancia;

    // Datos que recordaremos entre plantas
    private bool hayDatosGuardados = false;
    private int vidaMaximaGuardada;
    private int vidaActualGuardada;
    private float velNormalGuardada;
    private float velSprintGuardada;
    private DisparoJugador.TipoArma armaGuardada;
    private float cadenciaGuardada;
    private int bonusDanoGuardado;
    private float ruidoCaminarGuardado;
    private float multiplicadorcadencia; // 1 = velocidad normal, 0.7 = 30% más rápido
    private float ruidoCorrerGuardado;
    private float ruidoDisparoGuardado;

    void Awake()
    {
        // Singleton: si ya existe una mochila viajando entre escenas, destruimos la duplicada
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject); // Hace que este objeto sobreviva al cambiar de planta
            SceneManager.sceneLoaded += AlCargarNuevaPlanta;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= AlCargarNuevaPlanta;
    }

    // Llamaremos a esto justo antes de subir por la escalera
    public void GuardarEstadoActual()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador == null) return;

        Salud salud = jugador.GetComponent<Salud>();
        MovimientoJugador mov = jugador.GetComponent<MovimientoJugador>();
        DisparoJugador disp = jugador.GetComponent<DisparoJugador>();
        SistemaRuido ruido = jugador.GetComponent<SistemaRuido>();

        if (salud != null)
        {
            vidaMaximaGuardada = salud.vidaMaxima;
            vidaActualGuardada = salud.vidaActual;
        }
        if (mov != null)
        {
            velNormalGuardada = mov.velocidadNormal;
            velSprintGuardada = mov.velocidadSprint;
        }
        if (disp != null)
        {
            armaGuardada = disp.armaActual;
            cadenciaGuardada = disp.cadenciaDisparo;
            bonusDanoGuardado = disp.bonusDano;
            multiplicadorcadencia = disp.multiplicadorCadencia;
        }
        if (ruido != null)
        {
            ruidoCaminarGuardado = ruido.radioCaminarReal;
            ruidoCorrerGuardado = ruido.radioCorrerReal;
            ruidoDisparoGuardado = ruido.radioDisparoReal;
        }

        hayDatosGuardados = true;
    }

    // Se ejecuta automáticamente en cuanto aparece la siguiente planta
    void AlCargarNuevaPlanta(Scene escena, LoadSceneMode modo)
    {
        if (!hayDatosGuardados) return;

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador == null) return;

        Salud salud = jugador.GetComponent<Salud>();
        MovimientoJugador mov = jugador.GetComponent<MovimientoJugador>();
        DisparoJugador disp = jugador.GetComponent<DisparoJugador>();
        SistemaRuido ruido = jugador.GetComponent<SistemaRuido>();

        if (salud != null)
        {
            salud.vidaMaxima = vidaMaximaGuardada;
            salud.vidaActual = vidaActualGuardada;
            if (salud.barraVidaUI != null)
            {
                salud.barraVidaUI.maxValue = vidaMaximaGuardada;
                salud.barraVidaUI.value = vidaActualGuardada;
            }
        }
        if (mov != null)
        {
            mov.velocidadNormal = velNormalGuardada;
            mov.velocidadSprint = velSprintGuardada;
        }
        if (disp != null)
        {
            disp.bonusDano = bonusDanoGuardado;
            disp.multiplicadorCadencia = multiplicadorcadencia;
            disp.armaActual = armaGuardada;

            // Si llevabas metralleta o escopeta, reaplicamos su modo para mantener el multiplicador de daño (0.5f)
            if (armaGuardada == DisparoJugador.TipoArma.Metralleta)
            {
                disp.EquiparMetralleta(cadenciaGuardada / multiplicadorcadencia);
            }
            else if (armaGuardada == DisparoJugador.TipoArma.Escopeta)
            {
                disp.EquiparEscopeta(cadenciaGuardada / multiplicadorcadencia);
            }
            else
            {
                disp.cadenciaDisparo = cadenciaGuardada;
            }
        }

        if (ruido != null)
        {
            ruido.radioCaminarReal = ruidoCaminarGuardado;
            ruido.radioCorrerReal = ruidoCorrerGuardado;
            ruido.radioDisparoReal = ruidoDisparoGuardado;
        }
    }
}
