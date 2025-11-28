using UnityEngine;

// Esto asegura que el objeto tenga un AudioSource
[RequireComponent(typeof(AudioSource))]
public class Bumper : MonoBehaviour
{
    [Header("Configuración de Física")]
    public float popForce = 15f;

    [Header("Configuración Visual")]
    public SpriteRenderer spriteRenderer;
    public Sprite hitSprite;
    public Sprite defaultSprite; // El sprite normal (rosado)
    public Sprite doneSprite;    // (Opcional) Sprite para indicar que este ya cumplió

    // --- NUEVO: Audio ---
    [Header("Efectos de Sonido")]
    public AudioClip hitSound; // Arrastra aquí tu sonido de "Pop" o "Ding"
    [Range(0, 0.5f)] public float pitchVariation = 0.1f; // Pequeña variación para que no suene robótico
    // --------------------

    private bool yaContabilizado = false;
    private AudioSource audioSource; // Referencia al componente de audio

    void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = defaultSprite;

        // Obtenemos el componente de audio automáticamente
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 1. Lógica de Rebote (Física)
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 dir = collision.contacts[0].normal;
                rb.AddForce(-dir * popForce, ForceMode2D.Impulse);
            }

            // 2. Lógica de la Misión
            if (!yaContabilizado)
            {
                yaContabilizado = true;
                if (MissionManager.Instance != null)
                {
                    MissionManager.Instance.RegistrarGolpe();
                }
            }

            // --- NUEVO: Reproducir Sonido ---
            if (audioSource != null && hitSound != null)
            {
                // Cambiamos el tono aleatoriamente entre 0.9 y 1.1 (aprox)
                audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
                audioSource.PlayOneShot(hitSound);
            }
            // -------------------------------

            // 3. Efectos Visuales
            StartCoroutine(EfectoGolpe());
        }
    }

    System.Collections.IEnumerator EfectoGolpe()
    {
        spriteRenderer.sprite = hitSprite; // Flash al golpear
        yield return new WaitForSeconds(0.1f);

        // Si ya fue contabilizado, ponemos el sprite de "Listo", si no, el normal
        if (yaContabilizado && doneSprite != null)
            spriteRenderer.sprite = doneSprite;
        else
            spriteRenderer.sprite = defaultSprite;
    }
}