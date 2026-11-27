using UnityEngine;

public class GestorPowerupsJugador : MonoBehaviour
{
    private Salud salud;
    public GameObject prefabTextoFlotante; // Aquí arrastraremos el Prefab TextoFlotante
    public AudioClip sonidoPowerup;
    private AudioSource audioSource;


    private MovimientoJugador movimiento;
    private DisparoJugador disparo;
    private SistemaRuido ruido;

    void Start()
    {
        salud = GetComponent<Salud>();
        movimiento = GetComponent<MovimientoJugador>();
        disparo = GetComponent<DisparoJugador>();
        ruido = GetComponent<SistemaRuido>();
        audioSource = GetComponent<AudioSource>();
    }

    public void AplicarPowerup(DatosPowerup powerup)
    {
        if (powerup == null) return;

        switch (powerup.tipo)
        {
            case DatosPowerup.TipoMejora.CurarVida:
                if (salud != null) salud.Curar(Mathf.RoundToInt(powerup.valor));
                break;

            case DatosPowerup.TipoMejora.AumentarVidaMaxima:
                if (salud != null) salud.AumentarVidaMaxima(Mathf.RoundToInt(powerup.valor));
                break;

            case DatosPowerup.TipoMejora.VelocidadMovimiento:
                if (movimiento != null)
                {
                    movimiento.velocidadNormal += powerup.valor;
                    movimiento.velocidadSprint += powerup.valor;
                }
                break;

            case DatosPowerup.TipoMejora.CadenciaDisparo:
                if (disparo != null)
                {
                    // Reducimos el tiempo entre balas (con un mínimo de 0.05s para no romperlo)
                    disparo.cadenciaDisparo = Mathf.Max(0.05f, disparo.cadenciaDisparo - powerup.valor);
                }
                break;

            case DatosPowerup.TipoMejora.DanoBala:
                if (disparo != null) disparo.bonusDano += Mathf.RoundToInt(powerup.valor);
                break;

            case DatosPowerup.TipoMejora.SigiloSilenciador:
                if (ruido != null)
                {
                    ruido.radioCaminarReal = Mathf.Max(0.5f, ruido.radioCaminarReal - powerup.valor);
                    ruido.radioCorrerReal = Mathf.Max(1f, ruido.radioCorrerReal - powerup.valor);
                    ruido.radioDisparoReal = Mathf.Max(2f, ruido.radioDisparoReal - (powerup.valor * 2f));
                }
                break;
            case DatosPowerup.TipoMejora.ArmaMetralleta:
                if (disparo != null) disparo.EquiparMetralleta(powerup.valor);
                break;

            case DatosPowerup.TipoMejora.ArmaEscopeta:
                if (disparo != null) disparo.EquiparEscopeta(powerup.valor);
                break;

        }
        // Mostramos el nombre del powerup flotando encima del jugador
        if (prefabTextoFlotante != null)
        {
            Vector3 posicionSpawn = transform.position + new Vector3(0f, 0.7f, 0f);
            GameObject instanciaTexto = Instantiate(prefabTextoFlotante, posicionSpawn, Quaternion.identity);

            TextoFlotante scriptTexto = instanciaTexto.GetComponent<TextoFlotante>();
            if (scriptTexto != null)
            {
                scriptTexto.ConfigurarTexto(powerup.nombrePowerup, powerup.colorFicha);
            }
        }
        if (audioSource != null && sonidoPowerup != null)
        {
            audioSource.PlayOneShot(sonidoPowerup);
        }



        Debug.Log("¡Powerup equipado!: " + powerup.nombrePowerup);
    }
}
