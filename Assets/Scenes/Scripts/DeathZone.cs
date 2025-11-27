using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // --- CORRECCIÓN AQUÍ ABAJO ---
            UnityEngine.Debug.Log("La bola ha caído en la zona de muerte.");

            PinballGameManager.Instance.LoseLife();
        }
    }
}