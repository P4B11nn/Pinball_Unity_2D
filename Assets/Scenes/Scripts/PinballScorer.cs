using UnityEngine;

public class PinballScorer : MonoBehaviour
{
    [Tooltip("Cantidad de puntos que da este objeto al ser golpeado")]
    public int points = 100;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica que lo que golpea sea la bola (asegúrate de que tu bola tenga el Tag "Player")
        if (collision.gameObject.CompareTag("Player"))
        {
            // Llamamos a tu instancia Singleton
            PinballGameManager.Instance.AddScore(points);
        }
    }
}