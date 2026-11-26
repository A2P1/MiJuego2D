using UnityEngine;

public class ObjetoPowerup : MonoBehaviour
{
    public DatosPowerup[] posiblesPowerups; // Lista de powerups que pueden salir
    private DatosPowerup powerupAsignado;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        // Elegimos uno al azar de la lista configurada
        if (posiblesPowerups != null && posiblesPowerups.Length > 0)
        {
            int indiceAleatorio = Random.Range(0, posiblesPowerups.Length);
            powerupAsignado = posiblesPowerups[indiceAleatorio];

            // Pintamos el objeto del color configurado en su ficha (o ponemos su icono)
            if (sr != null)
            {
                sr.color = powerupAsignado.colorFicha;
                if (powerupAsignado.icono != null) sr.sprite = powerupAsignado.icono;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        // Cuando el jugador pasa por encima, le aplicamos la mejora y desaparece del suelo
        if (otro.CompareTag("Player"))
        {
            GestorPowerupsJugador gestor = otro.GetComponent<GestorPowerupsJugador>();
            if (gestor != null)
            {
                gestor.AplicarPowerup(powerupAsignado);
            }
            Destroy(gameObject);
        }
    }
}
