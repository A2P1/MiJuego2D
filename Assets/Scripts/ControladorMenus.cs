using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorMenus : MonoBehaviour
{
    public void PasarInstrucciones()
    {
        // Si quedaba alguna mochila de una partida anterior, la limpiamos para empezar de cero
        if (ProgresoJugador.instancia != null)
        {
            Destroy(ProgresoJugador.instancia.gameObject);
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("Instrucciones");
    }
    public void EmpezarJuego()
    {
        // Si quedaba alguna mochila de una partida anterior, la limpiamos para empezar de cero
        if (ProgresoJugador.instancia != null)
        {
            Destroy(ProgresoJugador.instancia.gameObject);
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("Instrucciones");
    }

    public void VolverAlMenu()
    {
        if (ProgresoJugador.instancia != null)
        {
            Destroy(ProgresoJugador.instancia.gameObject);
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
