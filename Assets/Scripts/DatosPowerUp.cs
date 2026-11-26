using UnityEngine;

// Esto añade una opción en el menú clic derecho de Unity para crear powerups como si fueran archivos
[CreateAssetMenu(fileName = "NuevoPowerup", menuName = "Roguelike/Powerup")]
public class DatosPowerup : ScriptableObject
{
    public string nombrePowerup = "Mejora";
    [TextArea]
    public string descripcion = "Aumenta una estadística del agente.";
    public Sprite icono;
    public Color colorFicha = Color.cyan;

    public enum TipoMejora
    {
        CurarVida,
        AumentarVidaMaxima,
        VelocidadMovimiento,
        CadenciaDisparo,
        DanoBala,
        ArmaMetralleta, // ¡NUEVO!
        ArmaEscopeta,    // ¡NUEVO!
        SigiloSilenciador
    }

    public TipoMejora tipo;
    public float valor = 1f; // Cuánto mejora (ej: +2 de vida, +1.5 de velocidad, +1 de daño...)
}
