using UnityEngine;
using System.Collections;

// ¡ACTUALIZA ESTE SCRIPT EN TU OBJETO BOLA!
public class BallState : MonoBehaviour
{
    // Variable oculta para la lógica interna
    [HideInInspector] public bool estaSiendoTeletransportada = false;

    private SpriteRenderer miSpriteRenderer;
    private TrailRenderer miTrailRenderer; // Opcional: por si tu bola tiene estela

    void Awake()
    {
        // Obtenemos las referencias a los componentes visuales de la bola
        miSpriteRenderer = GetComponent<SpriteRenderer>();
        miTrailRenderer = GetComponent<TrailRenderer>();

        if (miSpriteRenderer == null) Debug.LogWarning("La bola no tiene SpriteRenderer.");
    }

    // Nueva función para ocultar/mostrar la bola visualmente
    public void SetVisibilidad(bool visible)
    {
        if (miSpriteRenderer) miSpriteRenderer.enabled = visible;

        // Si tienes un TrailRenderer, es buena idea desactivarlo al entrar
        // y reactivarlo y limpiarlo al salir para evitar líneas raras.
        if (miTrailRenderer)
        {
            if (!visible)
            {
                miTrailRenderer.enabled = false;
            }
            else
            {
                miTrailRenderer.Clear(); // Limpia la estela vieja
                miTrailRenderer.enabled = true;
            }
        }
    }

    public void ActivarCooldownTeletransporte(float duracion)
    {
        StartCoroutine(RutinaCooldown(duracion));
    }

    private IEnumerator RutinaCooldown(float duracion)
    {
        estaSiendoTeletransportada = true;
        yield return new WaitForSeconds(duracion);
        estaSiendoTeletransportada = false;
    }
}