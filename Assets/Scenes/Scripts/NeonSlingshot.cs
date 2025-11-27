using UnityEngine;
using System.Collections;

public class NeonSlingshot : MonoBehaviour
{
    [Header("Configuración de Física")]
    [Tooltip("La fuerza con la que el slingshot empuja la bola.")]
    public float explosionForce = 15f;

    [Header("Configuración Visual")]
    public SpriteRenderer spriteRenderer;
    public Color restingColor = Color.magenta;
    public Color activeColor = Color.white;

    // --- NUEVO: Control de Intensidad para el Bloom ---
    [Tooltip("Multiplicador de brillo. Valores > 1 activan el efecto Neón (Bloom).")]
    [Range(1f, 10f)]
    public float neonIntensity = 4f;
    // ------------------------------------------------

    public float flashDuration = 0.1f;

    [Header("Audio")]
    public AudioSource audioSource;

    // Semáforo para controlar el parpadeo
    private bool isFlashing = false;

    private void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        // Aseguramos que empiece con el color de reposo
        spriteRenderer.color = restingColor;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica que tu bola tenga el tag "Player"
        if (collision.gameObject.CompareTag("Player"))
        {
            // Lógica de física (Empuje)
            KickBall(collision);

            // Lógica Visual: Solo iniciamos si no está ya parpadeando
            if (!isFlashing)
            {
                StartCoroutine(PulseEffect());
            }

            // Audio
            if (audioSource) audioSource.Play();
        }
    }

    void KickBall(Collision2D collision)
    {
        Rigidbody2D ballRb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (ballRb != null)
        {
            // Usamos la normal del contacto para empujar en la dirección correcta
            Vector2 direction = collision.contacts[0].normal;
            ballRb.AddForce(-direction * explosionForce, ForceMode2D.Impulse);
        }
    }

    IEnumerator PulseEffect()
    {
        isFlashing = true;

        // --- LA MAGIA DEL NEÓN ESTÁ AQUÍ ---
        // Multiplicamos el color blanco por la intensidad (ej. 1 * 4 = 4)
        // Esto crea un color HDR que el Post Processing detecta como "Luz brillante"
        Color hdrActiveColor = activeColor * neonIntensity;

        spriteRenderer.color = hdrActiveColor;
        // ----------------------------------

        yield return new WaitForSeconds(flashDuration);

        // Regresamos al color original (sin intensidad extra, o normal)
        spriteRenderer.color = restingColor;

        isFlashing = false;
    }
}