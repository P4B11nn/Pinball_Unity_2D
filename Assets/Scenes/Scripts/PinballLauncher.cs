using UnityEngine;
using UnityEngine.UI; // Si quieres una barra de carga

public class PinballLauncher : MonoBehaviour
{
    [Header("Configuración")]
    public float maxForce = 1000f;     // Fuerza máxima del disparo
    public float chargeSpeed = 20f;    // Qué tan rápido se carga la fuerza
    public KeyCode launchKey = KeyCode.Space;

    [Header("Referencias Visuales")]
    public Transform plungerGraphic;   // El objeto visual del resorte
    public float maxRetractDistance = 1.0f; // Cuánto baja visualmente el resorte

    private float currentForce = 0f;
    private bool isBallReady = false;
    private Rigidbody2D ballRb;
    private Vector3 initialPosition;

    void Start()
    {
        if (plungerGraphic != null)
            initialPosition = plungerGraphic.position;
    }

    void Update()
    {
        // 1. Cargar el resorte
        if (Input.GetKey(launchKey))
        {
            ChargeSpring();
        }

        // 2. Soltar el resorte (Disparar)
        if (Input.GetKeyUp(launchKey))
        {
            ReleaseSpring();
        }
    }

    void ChargeSpring()
    {
        // Aumentar fuerza gradualmente
        currentForce += chargeSpeed * Time.deltaTime * 100f; // Multiplicador para ajuste rápido
        currentForce = Mathf.Clamp(currentForce, 0, maxForce);

        // Mover visualmente el resorte hacia abajo (efecto visual)
        if (plungerGraphic != null)
        {
            float retractionPercent = currentForce / maxForce;
            // Mueve el gráfico hacia abajo en el eje Y local
            plungerGraphic.position = initialPosition - (transform.up * (retractionPercent * maxRetractDistance));
        }
    }

    void ReleaseSpring()
    {
        // Si la bola está tocando el resorte, aplica la fuerza
        if (isBallReady && ballRb != null)
        {
            // Aplicamos fuerza hacia ARRIBA (transform.up asume que el objeto mira hacia arriba)
            ballRb.AddForce(transform.up * currentForce);
        }

        // Resetear valores
        currentForce = 0f;
        if (plungerGraphic != null) plungerGraphic.position = initialPosition;
    }

    // Detección de la bola
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Asegúrate que tu bola tenga el tag "Player"
        {
            isBallReady = true;
            ballRb = collision.GetComponent<Rigidbody2D>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isBallReady = false;
            ballRb = null;
        }
    }
}