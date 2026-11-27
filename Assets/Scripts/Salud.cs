using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Salud : MonoBehaviour
{
    [Header("Botín al morir (Solo Enemigos)")]
    public GameObject prefabDropPowerup;
    [Range(0f, 100f)]
    public float probabilidadDrop = 25f; // 25% de probabilidad de soltar mejora
    public AudioClip sonidoDano;
    public int vidaMaxima = 3;
    [HideInInspector] public int vidaActual;


    [Header("Efectos al morir / romperse")]
    public GameObject efectoMuertePrefab; // Arrastraremos aquí las partículas de explosión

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


    public void RecibirDanio(int cantidad)
    {
        if (sonidoDano != null) AudioSource.PlayClipAtPoint(sonidoDano, transform.position);

        vidaActual -= cantidad;

        if (barraVidaUI != null)
        {
            barraVidaUI.value = vidaActual;
        }

        if (vidaActual <= 0)
        {
            Morir();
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
        // Si tiene un efecto de partículas asignado, lo soltamos justo donde muere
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
            Time.timeScale = 0f;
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
        SceneManager.LoadScene("Planta1"); // Siempre reinicia desde el piso 1
    }

}
