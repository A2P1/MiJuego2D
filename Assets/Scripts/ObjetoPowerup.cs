using UnityEngine;

public class ObjetoPowerup : MonoBehaviour
{
    public DatosPowerup[] posiblesPowerups;
    [Header("Separación entre objetos")]
    public float radioSeparacion = 0.7f; // Distancia mínima que respetan entre sí
    public float velocidadSeparacion = 3f;
    public LayerMask capaObstaculos;     // Para que al separarse no se metan dentro de una pared

    private DatosPowerup powerupAsignado;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (posiblesPowerups != null && posiblesPowerups.Length > 0)
        {
            int indiceAleatorio = Random.Range(0, posiblesPowerups.Length);
            powerupAsignado = posiblesPowerups[indiceAleatorio];

            if (sr != null)
            {
                sr.color = powerupAsignado.colorFicha;
                if (powerupAsignado.icono != null) sr.sprite = powerupAsignado.icono;
            }
        }
    }

    void Update()
    {
        // Buscamos todos los colliders cercanos dentro del radio de separación
        Collider2D[] cercanos = Physics2D.OverlapCircleAll(transform.position, radioSeparacion);

        foreach (Collider2D col in cercanos)
        {
            // Ignoramos nuestro propio collider y comprobamos si el otro objeto es también un powerup
            if (col.gameObject != gameObject && col.GetComponent<ObjetoPowerup>() != null)
            {
                Vector2 direccionEmpuje = (Vector2)(transform.position - col.transform.position);

                // Si cayeron exactamente en el mismo píxel (distancia 0), elegimos una dirección al azar
                if (direccionEmpuje.sqrMagnitude < 0.001f)
                {
                    direccionEmpuje = Random.insideUnitCircle.normalized;
                }

                Vector2 movimiento = direccionEmpuje.normalized * velocidadSeparacion * Time.deltaTime;

                // Antes de moverlo, comprobamos que no vaya a meterse dentro de una pared
                RaycastHit2D choquePared = Physics2D.Raycast(transform.position, direccionEmpuje.normalized, 0.4f, capaObstaculos);
                if (choquePared.collider == null)
                {
                    transform.position += (Vector3)movimiento;
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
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
