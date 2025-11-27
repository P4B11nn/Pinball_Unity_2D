using UnityEngine;
using System.Collections;

public class PortalPinball : MonoBehaviour
{
    [Header("Conexiones")]
    public Transform portalDestino;

    [Header("Configuración Física")]
    public float fuerzaSalida = 20f;
    public float tiempoEnLimbo = 0.5f; // Tiempo que la bola desaparece

    [Header("Sprites de Estado (Arrastra tus imágenes aquí)")]
    [Tooltip("Estado 1: Portal desactivado (Gris/Apagado)")]
    public Sprite spriteApagado;

    [Tooltip("Estado 2: Portal listo para usarse (Neón/Idle)")]
    public Sprite spriteEncendido;

    [Tooltip("Estado 3: Animación cuando la bola entra o sale (Flash/Vórtice)")]
    public Sprite spriteAccion;

    // Variables internas
    private SpriteRenderer miSpriteRenderer;
    private PortalPinball scriptPortalDestino; // Referencia al script del otro portal
    private bool estaAbierto = false;

    void Awake()
    {
        miSpriteRenderer = GetComponent<SpriteRenderer>();

        // Intentamos obtener el script del portal de destino para controlarlo también
        if (portalDestino != null)
        {
            scriptPortalDestino = portalDestino.GetComponent<PortalPinball>();
        }
    }

    void Start()
    {
        // Por defecto: APAGADO
        DesactivarPortal();
    }

    // --- MÉTODOS DE CONTROL (Llamados por MissionManager) ---

    public void DesactivarPortal()
    {
        estaAbierto = false;
        if (miSpriteRenderer != null && spriteApagado != null)
            miSpriteRenderer.sprite = spriteApagado;
    }

    public void ActivarPortal()
    {
        estaAbierto = true;
        // Cambiamos al estado "Encendido" esperando la bola
        if (miSpriteRenderer != null && spriteEncendido != null)
            miSpriteRenderer.sprite = spriteEncendido;
    }

    // --- LÓGICA DE COLISIÓN ---

    private void OnTriggerEnter2D(Collider2D other)
    {
        // SI ESTÁ APAGADO: No hacemos nada. 
        // Como el collider es un Trigger, la bola pasará a través de él sin chocar.
        if (!estaAbierto) return;

        if (other.CompareTag("Player") && portalDestino != null)
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                StartCoroutine(SecuenciaTeletransporte(rb, other.transform));
            }
        }
    }

    // --- LA SECUENCIA DE TELETRANSPORTE (Aquí usamos el 3er Sprite) ---

    IEnumerator SecuenciaTeletransporte(Rigidbody2D rb, Transform bolaTransform)
    {
        // 1. FASE DE ENTRADA
        // Ponemos el sprite de ACCIÓN en este portal
        if (spriteAccion != null) miSpriteRenderer.sprite = spriteAccion;

        // Detenemos la bola
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;

        // Pequeña espera para ver el sprite de acción con la bola ahí
        yield return new WaitForSeconds(0.1f);

        // 2. FASE LIMBO (Bola invisible)
        bolaTransform.GetComponent<SpriteRenderer>().enabled = false;

        // Regresamos este portal a su estado "Encendido" (o apagado si prefieres)
        if (spriteEncendido != null) miSpriteRenderer.sprite = spriteEncendido;

        yield return new WaitForSeconds(tiempoEnLimbo);

        // 3. FASE DE SALIDA (En el otro portal)

        // Movemos la bola
        bolaTransform.position = portalDestino.position;

        // Le decimos al OTRO portal que ponga su sprite de acción
        if (scriptPortalDestino != null)
        {
            scriptPortalDestino.AnimacionSalida();
        }

        // Hacemos visible la bola y reactivamos física
        bolaTransform.GetComponent<SpriteRenderer>().enabled = true;
        rb.isKinematic = false;

        // Disparamos
        Vector2 direccion = portalDestino.up;
        rb.AddForce(direccion * fuerzaSalida, ForceMode2D.Impulse);
    }

    // Función auxiliar para que el portal de salida también haga el efecto visual
    public void AnimacionSalida()
    {
        StartCoroutine(RutinaAnimacionSalida());
    }

    IEnumerator RutinaAnimacionSalida()
    {
        // Ponemos sprite de acción
        if (spriteAccion != null) miSpriteRenderer.sprite = spriteAccion;

        yield return new WaitForSeconds(0.2f);

        // Volvemos al estado normal (Encendido)
        if (estaAbierto && spriteEncendido != null)
            miSpriteRenderer.sprite = spriteEncendido;
    }
}