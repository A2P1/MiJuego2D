using UnityEngine;

public class SistemaRuido : MonoBehaviour
{
    [Header("Radios VISUALES (el círculo que ve el jugador)")]
    public float radioCaminar = 1.5f;
    public float radioCorrer = 3.5f;
    public float radioDisparo = 6f;

    [Header("Radios REALES (distancia a la que oyen los enemigos)")]
    public float radioCaminarReal = 3f;
    public float radioCorrerReal = 9f;
    public float radioDisparoReal = 18f;

    [Header("Feedback Visual")]
    public Transform indicadorVisualRuido;

    public float radioRuidoActual { get; private set; }      // Lo que leen los enemigos
    public float radioRuidoActualFalso { get; private set; } // Lo que dibuja el círculo
    private float temporizadorDisparo = 0f;

    void Update()
    {
        if (temporizadorDisparo > 0)
        {
            temporizadorDisparo -= Time.deltaTime;
        }

        if (indicadorVisualRuido != null)
        {
            float diametro = radioRuidoActualFalso * 2f;
            Vector3 escalaObjetivo = new Vector3(diametro, diametro, 1f);
            indicadorVisualRuido.localScale = Vector3.Lerp(indicadorVisualRuido.localScale, escalaObjetivo, Time.deltaTime * 10f);
        }
    }

    // Este único método actualiza tanto el ruido REAL como el VISUAL a la vez
    public void ActualizarRuidoMovimiento(bool seEstaMoviendo, bool estaCorriendo)
    {
        float ruidoReal = 0f;
        float ruidoVisual = 0f;

        if (seEstaMoviendo)
        {
            ruidoReal = estaCorriendo ? radioCorrerReal : radioCaminarReal;
            ruidoVisual = estaCorriendo ? radioCorrer : radioCaminar;
        }

        if (temporizadorDisparo > 0)
        {
            radioRuidoActual = Mathf.Max(ruidoReal, radioDisparoReal);
            radioRuidoActualFalso = Mathf.Max(ruidoVisual, radioDisparo);
        }
        else
        {
            radioRuidoActual = ruidoReal;
            radioRuidoActualFalso = ruidoVisual;
        }
    }

    // Este único método dispara tanto el estruendo REAL como el VISUAL
    public void EmitirRuidoDisparo()
    {
        temporizadorDisparo = 0.35f;
        radioRuidoActual = radioDisparoReal;
        radioRuidoActualFalso = radioDisparo;
    }

    void OnDrawGizmosSelected()
    {
        // Amarillo: alcance real de oído de los enemigos
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioRuidoActual);

        // Cian: tamaño del círculo visual en pantalla
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radioRuidoActualFalso);
    }
}

