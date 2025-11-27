using UnityEngine;

public class FlipperController : MonoBehaviour
{
    // 1. VARIABLES PÚBLICAS (Las ajustas en el Inspector)

    // La tecla que activará este flipper
    public KeyCode teclaActivar;

    // La fuerza con la que el flipper sube
    public float fuerzaFlipper;

    // La fuerza con la que el flipper baja (usamos una fuerza menor para que caiga suave)
    public float fuerzaRegreso;
    public bool esFlipperIzquierdo;
    // 2. VARIABLES PRIVADAS (Para uso interno del script)
    private HingeJoint2D miBisagra;
    private JointMotor2D miMotor; // El motor de la bisagra

    // Se llama UNA VEZ al iniciar el juego
    void Start()
    {
        // Obtenemos el componente Hinge Joint 2D que está en este MISMO objeto
        miBisagra = GetComponent<HingeJoint2D>();

        // Obtenemos la configuración actual del motor
        miMotor = miBisagra.motor;
    }

    // Se llama EN CADA FRAME
    void Update()
    {
        // 3. LÓGICA DE SUBIDA
        // Si el jugador PRESIONA la tecla...
        if (Input.GetKeyDown(teclaActivar))
        {
            // Le damos al motor la "fuerzaFlipper" (positiva para subir)
            miMotor.motorSpeed = esFlipperIzquierdo ? -fuerzaFlipper : fuerzaFlipper;
            miBisagra.motor = miMotor;
        }

        // 4. LÓGICA DE BAJADA
        // Si el jugador SUELTA la tecla...
        if (Input.GetKeyUp(teclaActivar))
        {
            // Le damos al motor la "fuerzaRegreso" (negativa para bajar)
            // Usamos negativo para que vaya en la dirección opuesta.
            miMotor.motorSpeed = esFlipperIzquierdo ? fuerzaRegreso : -fuerzaRegreso;
            miBisagra.motor = miMotor;
        }
    }
}

