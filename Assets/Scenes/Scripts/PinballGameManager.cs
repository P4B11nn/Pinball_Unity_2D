using UnityEngine;
using TMPro;

public class PinballGameManager : MonoBehaviour
{
    public static PinballGameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    [Header("Configuración de Vidas")]
    public int startingLives = 3;
    private int currentLives;

    // --- NUEVO: Variable para el puntaje ---
    [Header("Configuración de Puntaje")]
    private int currentScore = 0;

    [Header("Referencias (Arrastrar en el Inspector)")]
    public Rigidbody2D ballRigidbody;
    public Transform respawnPoint;

    [Header("Interfaz (UI)")]
    public TextMeshProUGUI livesText;
    // --- NUEVO: Referencia al texto grande ---
    public TextMeshProUGUI scoreText;

    private void Start()
    {
        StartGame();
    }

    void StartGame()
    {
        currentLives = startingLives;
        // --- NUEVO: Reiniciar score al empezar ---
        currentScore = 0;

        UpdateUI();
        ResetBallToStart();
    }

    // --- NUEVO: Función para sumar puntos desde otros objetos ---
    public void AddScore(int pointsToAdd)
    {
        currentScore += pointsToAdd;
        UpdateUI();
    }

    public void LoseLife()
    {
        currentLives--;
        UpdateUI();

        if (currentLives > 0)
        {
            ResetBallToStart();
            UnityEngine.Debug.Log("¡Vida perdida! Vidas restantes: " + currentLives);
        }
        else
        {
            GameOver();
        }
    }

    void ResetBallToStart()
    {
        if (ballRigidbody != null && respawnPoint != null)
        {
            // Nota: linearVelocity es correcto en Unity 6. 
            // Si usas una versión anterior y te da error, cambia 'linearVelocity' por 'velocity'
            ballRigidbody.linearVelocity = Vector2.zero;
            ballRigidbody.angularVelocity = 0f;
            ballRigidbody.transform.position = respawnPoint.position;
        }
        else
        {
            UnityEngine.Debug.LogWarning("¡Falta asignar la Bola o el RespawnPoint en el GameManager!");
        }
    }

    void UpdateUI()
    {
        if (livesText != null)
        {
            // Puedes dejarlo simple o ponerle un icono
            livesText.text = currentLives.ToString();
        }

        // --- NUEVO: Actualizar el texto del Score ---
        if (scoreText != null)
        {
            scoreText.text = currentScore.ToString("0000000");
        }
    }

    void GameOver()
    {
        UnityEngine.Debug.Log("--- GAME OVER ---");
        if (ballRigidbody != null) ballRigidbody.gameObject.SetActive(false);

        if (livesText != null) livesText.text = "FIN";
        // Opcional: Mostrar puntaje final o guardar highscore aquí
    }
}