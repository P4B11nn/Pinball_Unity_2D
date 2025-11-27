using UnityEngine;

public class Bumper : MonoBehaviour
{
    [Header("Configuración")]
    public float popForce = 15f;
    public SpriteRenderer spriteRenderer;
    public Sprite hitSprite;
    public Sprite defaultSprite; // El sprite normal (rosado)
    public Sprite doneSprite;    // (Opcional) Sprite para indicar que este ya cumplió (ej. Amarillo)

    private bool yaContabilizado = false; // Para que solo cuente 1 vez para la misión

    void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = defaultSprite;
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