using UnityEngine;
using System.Collections;

public class TunelMission : MonoBehaviour
{
    [Header("Ruta del Túnel (Arrástralos en orden)")]
    // Aquí arrastraremos los puntos vacíos que creamos
    public Transform[] rutaWaypoints;

    [Header("Configuración")]
    [Tooltip("Tiempo que tarda en viajar entre cada par de puntos. Menor = más rápido")]
    public float duracionPorSegmento = 0.15f;
    public float fuerzaExpulsionFinal = 20f;

    [Header("Visuales")]
    public Sprite spriteApagado;
    public Sprite spriteIluminado;

    private SpriteRenderer spriteRenderer;
    private bool estaOcupado = false;
    private Collider2D bolaCollider; // Para desactivar colisiones mientras viaja

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer) spriteRenderer.sprite = spriteApagado;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Si entra la bola y el túnel no está en uso y tenemos una ruta definida
        if (other.CompareTag("Player") && !estaOcupado && rutaWaypoints.Length > 1)
        {
            StartCoroutine(ViajarPorTunel(other.gameObject));
        }
    }

    IEnumerator ViajarPorTunel(GameObject bola)
    {
        estaOcupado = true;
        Rigidbody2D rbBola = bola.GetComponent<Rigidbody2D>();
        bolaCollider = bola.GetComponent<Collider2D>();

        // --- FASE 1: TOMAR CONTROL DE LA BOLA ---
        if (rbBola)
        {
            rbBola.linearVelocity = Vector2.zero;
            // Hacemos la bola 'Kinematic' para que la física no interfiera mientras la movemos manualmente
            rbBola.bodyType = RigidbodyType2D.Kinematic;
        }
        // Opcional: Desactivar el collider de la bola para que no choque con paredes internas
        if (bolaCollider) bolaCollider.enabled = false;

        // Encender luces
        if (spriteRenderer && spriteIluminado) spriteRenderer.sprite = spriteIluminado;

        // Asegurar que la bola empiece exactamente en el primer punto
        bola.transform.position = rutaWaypoints[0].position;


        // --- FASE 2: EL VIAJE (Bucle por los puntos) ---
        // Recorremos todos los puntos desde el primero hasta el penúltimo
        for (int i = 0; i < rutaWaypoints.Length - 1; i++)
        {
            Vector3 inicio = rutaWaypoints[i].position;
            Vector3 fin = rutaWaypoints[i + 1].position;
            float tiempoTranscurrido = 0f;

            // Bucle pequeño para mover suavemente (Lerp) entre el punto actual y el siguiente
            while (tiempoTranscurrido < duracionPorSegmento)
            {
                // Movemos la bola un poquito cada frame
                bola.transform.position = Vector3.Lerp(inicio, fin, tiempoTranscurrido / duracionPorSegmento);
                tiempoTranscurrido += Time.deltaTime;
                yield return null; // Esperar al siguiente frame
            }
            // Asegurar que llegue al punto exacto al terminar el segmento
            bola.transform.position = fin;
        }


        // --- FASE 3: LA SALIDA ---

        // Reactivar física y colisiones
        if (bolaCollider) bolaCollider.enabled = true;
        if (rbBola)
        {
            rbBola.bodyType = RigidbodyType2D.Dynamic;

            // Calcular dirección de salida automáticamente:
            // Es la dirección desde el penúltimo punto hacia el último punto.
            Vector2 puntoFinal = rutaWaypoints[rutaWaypoints.Length - 1].position;
            Vector2 puntoAnterior = rutaWaypoints[rutaWaypoints.Length - 2].position;
            Vector2 direccionSalida = (puntoFinal - puntoAnterior).normalized;

            // ¡Disparo final!
            rbBola.AddForce(direccionSalida * fuerzaExpulsionFinal, ForceMode2D.Impulse);
        }

        // Esperar un momento y apagar luces
        yield return new WaitForSeconds(0.3f);
        if (spriteRenderer && spriteApagado) spriteRenderer.sprite = spriteApagado;

        estaOcupado = false;
    }
}