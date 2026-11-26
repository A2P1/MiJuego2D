using UnityEngine;
using TMPro; // Necesario para controlar TextMeshPro

public class TextoFlotante : MonoBehaviour
{
    public float velocidadSubida = 1.5f;
    public float tiempoVida = 1.2f;
    private TextMeshPro textoMesh;
    private Color colorInicial;
    private float temporizador = 0f;

    void Awake()
    {
        textoMesh = GetComponent<TextMeshPro>();
        if (textoMesh != null) colorInicial = textoMesh.color;
    }

    public void ConfigurarTexto(string mensaje, Color color)
    {
        if (textoMesh != null)
        {
            textoMesh.text = mensaje;
            textoMesh.color = Color.white;
            colorInicial = color;
        }
    }

    void Update()
    {
        // El texto sube suavemente hacia arriba en el mundo
        transform.position += Vector3.up * velocidadSubida * Time.deltaTime;

        // Se va volviendo transparente poco a poco antes de desaparecer
        temporizador += Time.deltaTime;
        if (textoMesh != null)
        {
            float alpha = Mathf.Lerp(1f, 0f, temporizador / tiempoVida);
            textoMesh.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
        }

        if (temporizador >= tiempoVida)
        {
            Destroy(gameObject);
        }
    }
}
