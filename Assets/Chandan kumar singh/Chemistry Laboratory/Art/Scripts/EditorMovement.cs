using UnityEngine;

/// <summary>
/// EditorMovement — Script temporal para probar el juego en el editor sin headset VR.
/// 
/// SETUP:
/// 1. Selecciona "Main Camera" en la Hierarchy (dentro de XR Origin → Camera Offset)
/// 2. Add Component → EditorMovement
/// 3. Dale Play ▶
///
/// CONTROLES:
///   Mouse           → Rotar la vista (mantén clic derecho)
///   W / Flecha ↑    → Avanzar
///   S / Flecha ↓    → Retroceder
///   A / Flecha ←    → Moverse a la izquierda
///   D / Flecha →    → Moverse a la derecha
///   E               → Subir
///   Q               → Bajar
///   Shift           → Moverse más rápido
///
/// QUITAR: Cuando tengas el headset físico, simplemente borra este componente.
/// </summary>
public class EditorMovement : MonoBehaviour
{
    [Header("Velocidad")]
    public float moveSpeed   = 3f;
    public float fastSpeed   = 6f;
    public float mouseSensitivity = 2f;

    private float rotX = 0f;
    private float rotY = 0f;

    void Start()
    {
        // Inicializar rotación con la actual de la cámara
        rotX = transform.eulerAngles.y;
        rotY = transform.eulerAngles.x;
    }

    void Update()
    {
        // ── Rotar con clic derecho del mouse ──────────────────
        if (Input.GetMouseButton(1))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible   = false;

            rotX += Input.GetAxis("Mouse X") * mouseSensitivity;
            rotY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            rotY  = Mathf.Clamp(rotY, -80f, 80f);

            transform.rotation = Quaternion.Euler(rotY, rotX, 0f);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible   = true;
        }

        // ── Mover con WASD / flechas ──────────────────────────
        float speed = Input.GetKey(KeyCode.LeftShift) ? fastSpeed : moveSpeed;

        float horizontal = Input.GetAxis("Horizontal"); // A/D o ←/→
        float vertical   = Input.GetAxis("Vertical");   // W/S o ↑/↓
        float upDown     = 0f;

        if (Input.GetKey(KeyCode.E)) upDown =  1f;
        if (Input.GetKey(KeyCode.Q)) upDown = -1f;

        Vector3 move = transform.right   * horizontal
                     + transform.forward * vertical
                     + transform.up      * upDown;

        transform.position += move * speed * Time.deltaTime;
    }
}
