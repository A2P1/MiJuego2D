using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoJugador : MonoBehaviour
{
    [Header("Límites Máximos")]
    public float velocidadNormalMaxima = 12f;
    public float velocidadSprintMaxima = 16f;

    [Header("Velocidades Actuales")]
    public float velocidadNormal = 4.5f;
    public float velocidadSprint = 8f;

    private Rigidbody2D rb;
    private Vector2 direccion;
    private Camera camaraPrincipal;
    private float tiempoAturdido = 0f;
    private SistemaRuido sistemaRuido;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        camaraPrincipal = Camera.main;
        sistemaRuido = GetComponent<SistemaRuido>();
    }

    void Update()
    {
        // 1. Lectura de movimiento (WASD)
        direccion = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) direccion.y += 1;
        if (Keyboard.current.sKey.isPressed) direccion.y -= 1;
        if (Keyboard.current.aKey.isPressed) direccion.x -= 1;
        if (Keyboard.current.dKey.isPressed) direccion.x += 1;
        direccion = direccion.normalized;

        // 2. Comprobamos si está pulsando Shift y moviéndose
        bool seMueve = direccion.magnitude > 0.1f;
        bool estaCorriendo = seMueve && Keyboard.current.leftShiftKey.isPressed;

        if (sistemaRuido != null)
        {
            sistemaRuido.ActualizarRuidoMovimiento(seMueve, estaCorriendo);
        }

        // 3. Apuntado con el ratón
        Vector2 posicionRatonPantalla = Mouse.current.position.ReadValue();
        Vector3 posicionRatonMundo = camaraPrincipal.ScreenToWorldPoint(posicionRatonPantalla);
        Vector2 direccionMirada = (Vector2)posicionRatonMundo - rb.position;
        float angulo = Mathf.Atan2(direccionMirada.y, direccionMirada.x) * Mathf.Rad2Deg;
        rb.rotation = angulo;

        // 4. Reducimos el tiempo de empujón si nos han dado un tiro
        if (tiempoAturdido > 0)
        {
            tiempoAturdido -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (tiempoAturdido <= 0)
        {
            // Nos aseguramos de que las velocidades nunca superen el tope máximo
            velocidadNormal = Mathf.Min(velocidadNormal, velocidadNormalMaxima);
            velocidadSprint = Mathf.Min(velocidadSprint, velocidadSprintMaxima);

            float velocidadActual = Keyboard.current.leftShiftKey.isPressed ? velocidadSprint : velocidadNormal;
            rb.linearVelocity = direccion * velocidadActual;
        }
    }

    public void AplicarEmpujon(Vector2 direccionImpacto, float fuerza)
    {
        tiempoAturdido = 0.1f;
        rb.linearVelocity = direccionImpacto.normalized * fuerza;
    }
}
