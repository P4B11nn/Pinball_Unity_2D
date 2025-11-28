using UnityEngine;

// Esto asegura que si se te olvida poner el AudioSource, Unity lo ponga por ti
[RequireComponent(typeof(HingeJoint2D))]
[RequireComponent(typeof(AudioSource))]
public class FlipperController : MonoBehaviour
{
    // 1. VARIABLES PÚBLICAS (Las ajustas en el Inspector)

    [Header("Configuración de Input")]
    public KeyCode teclaActivar;

    [Header("Física del Flipper")]
    // La fuerza con la que el flipper sube
    public float fuerzaFlipper = 10000f; // Valor sugerido

    // La fuerza con la que el flipper baja
    public float fuerzaRegreso = 1000f;
    public bool esFlipperIzquierdo;

    // --- NUEVO: Variables de Audio ---
    [Header("Efectos de Sonido")]
    [Tooltip("Arrastra aquí el archivo de audio del golpe (clack)")]
    public AudioClip sonidoFlipper;
    [Range(0, 1)] public float volumen = 1f;
    // -------------------------------

    // 2. VARIABLES PRIVADAS
    private HingeJoint2D miBisagra;
    private JointMotor2D miMotor;
    private AudioSource miAudioSource; // Referencia al componente que emite el sonido

    void Start()
    {
        miBisagra = GetComponent<HingeJoint2D>();
        miMotor = miBisagra.motor;

        // --- NUEVO: Obtenemos el componente AudioSource ---
        miAudioSource = GetComponent<AudioSource>();
        // Configuramos para que no suene al iniciar el juego por error
        miAudioSource.playOnAwake = false;
    }

    void Update()
    {
        // 3. LÓGICA DE SUBIDA (Y SONIDO)
        if (Input.GetKeyDown(teclaActivar))
        {
            // --- NUEVO: Reproducir sonido ---
            // Usamos PlayOneShot para que se puedan solapar sonidos si spameas la tecla
            if (miAudioSource != null && sonidoFlipper != null)
            {
                // Variamos un pelín el tono (Pitch) para que no suene robótico
                miAudioSource.pitch = Random.Range(0.95f, 1.05f);
                miAudioSource.PlayOneShot(sonidoFlipper, volumen);
            }
            // -------------------------------

            // Movimiento físico
            miMotor.motorSpeed = esFlipperIzquierdo ? -fuerzaFlipper : fuerzaFlipper;
            miBisagra.motor = miMotor;
        }

        // 4. LÓGICA DE BAJADA
        if (Input.GetKeyUp(teclaActivar))
        {
            miMotor.motorSpeed = esFlipperIzquierdo ? fuerzaRegreso : -fuerzaRegreso;
            miBisagra.motor = miMotor;
        }
    }
}