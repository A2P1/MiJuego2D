using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Salud : MonoBehaviour
{
    public int vidaMaxima = 3;
    [HideInInspector] public int vidaActual;
    private bool yaMuerto = false;


    [Header("Efectos y Sonidos")]
    public GameObject efectoMuertePrefab;
    public AudioClip sonidoDano;
    public AudioClip sonidoMuerte;
    [Range(0f, 1f)] public float volumenSonidos = 0.5f;
    private static float ultimoSonidoDano = 0f; // Evita que varios perdigones saturen el audio


    [Header("Botín al morir (Solo Enemigos)")]
    public GameObject prefabDropPowerup;
    [Range(0f, 100f)]
    public float probabilidadDrop = 25f;

    [Header("Solo para el Jugador (dejar vacío en enemigos)")]
    public Slider barraVidaUI;
    public GameObject panelGameOver;

    void Start()
    {
        if (vidaActual <= 0) vidaActual = vidaMaxima;
        Time.timeScale = 1f;

        if (barraVidaUI != null)
        {
            barraVidaUI.maxValue = vidaMaxima;
            barraVidaUI.value = vidaActual;
        }
    }

    public void RecibirDano(int cantidad)
    {
        if (yaMuerto) return; // Si ya murió en este mismo fotograma por otro perdigón, ignoramos el resto

        vidaActual -= cantidad;

        if (barraVidaUI != null)
        {
            barraVidaUI.value = vidaActual;
        }

        if (vidaActual <= 0)
        {
            Morir();
        }
        else
        {
            // Dentro de RecibirDano(), en el bloque else:
            if (sonidoDano != null && Time.time - ultimoSonidoDano > 0.08f)
            {
                AudioSource.PlayClipAtPoint(sonidoDano, Camera.main.transform.position, volumenSonidos);
                ultimoSonidoDano = Time.time;
            }

        }
    }

    public void Curar(int cantidad)
    {
        vidaActual = Mathf.Min(vidaActual + cantidad, vidaMaxima);
        if (barraVidaUI != null) barraVidaUI.value = vidaActual;
    }

    public void AumentarVidaMaxima(int extra)
    {
        vidaMaxima += extra;
        vidaActual += extra;
        if (barraVidaUI != null)
        {
            barraVidaUI.maxValue = vidaMaxima;
            barraVidaUI.value = vidaActual;
        }
    }

    void Morir()
    {
        yaMuerto = true;
        if (sonidoMuerte != null) AudioSource.PlayClipAtPoint(sonidoMuerte, Camera.main.transform.position, volumenSonidos);

        if (efectoMuertePrefab != null)
        {
            Instantiate(efectoMuertePrefab, transform.position, Quaternion.identity);
        }

        if (CompareTag("Player"))
        {
            if (panelGameOver != null)
            {
                panelGameOver.SetActive(true);
            }
            gameObject.SetActive(false);
        }
        else
        {
            if (prefabDropPowerup != null && Random.Range(0f, 100f) <= probabilidadDrop)
            {
                Instantiate(prefabDropPowerup, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }

    public void ReiniciarPartida()
    {
        if (ProgresoJugador.instancia != null) Destroy(ProgresoJugador.instancia.gameObject);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Planta1");
    }
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

}

