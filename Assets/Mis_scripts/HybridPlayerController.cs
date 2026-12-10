using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

/// <summary>
/// Controlador híbrido PC / VR.
///
/// MODO PC:
///   - WASD / Flechas para caminar.
///   - Mouse (clic derecho o cursor bloqueado) para rotar la cámara.
///   - Mando genérico: joystick izquierdo = caminar, joystick derecho = rotar cámara.
///
/// MODO VR:
///   - El headset rota la cámara automáticamente (giroscopio / sensor de movimiento).
///   - Joystick izquierdo del mando XR o mando genérico para caminar.
///   - La dirección de avance sigue hacia donde mira el headset.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class HybridPlayerController : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Arrastra aquí la Main Camera hija del Player")]
    public Transform playerCamera;

    [Header("Movimiento")]
    public float walkSpeed = 3f;
    public float gravity = -9.81f;

    [Header("Cámara PC — Mouse")]
    public float mouseSensitivity = 2f;
    [Tooltip("Bloquea el cursor al iniciar en modo PC")]
    public bool lockCursorOnStart = true;

    [Header("Mando Genérico de Consola")]
    public string gamepadMoveX       = "Horizontal";   // joystick izq. X
    public string gamepadMoveY       = "Vertical";     // joystick izq. Y
    public string gamepadLookX       = "RightStickX";  // joystick der. X (PC)
    public string gamepadLookY       = "RightStickY";  // joystick der. Y (PC)
    public float  gamepadLookSensitivity = 150f;

    // ── Privados ─────────────────────────────────────────────
    CharacterController _cc;
    float   _cameraPitch = 0f;
    Vector3 _velocity;
    bool    _isVR        = false;

    void Awake()
    {
        _cc = GetComponent<CharacterController>();

        // Detectar headset XR activo
        var displays = new List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(displays);
        foreach (var d in displays)
            if (d.running) { _isVR = true; break; }

        if (!_isVR && lockCursorOnStart)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible   = false;
        }

        if (playerCamera == null)
            playerCamera = Camera.main?.transform;
    }

    void Update()
    {
        HandleCursorLock();

        if (_isVR) UpdateVR();
        else       UpdatePC();

        ApplyGravity();
    }

    // ═══════════════════════════════════════════════════
    //  MODO PC
    // ═══════════════════════════════════════════════════
    void UpdatePC()
    {
        // — Rotación con mouse —
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // — Rotación con joystick derecho del mando —
        float stickX = GetAxisSafe(gamepadLookX) * gamepadLookSensitivity * Time.deltaTime;
        float stickY = GetAxisSafe(gamepadLookY) * gamepadLookSensitivity * Time.deltaTime;

        // Rotar cuerpo horizontalmente
        transform.Rotate(Vector3.up * (mouseX + stickX));

        // Rotar cámara verticalmente
        _cameraPitch -= (mouseY + stickY);
        _cameraPitch  = Mathf.Clamp(_cameraPitch, -85f, 85f);
        if (playerCamera != null)
            playerCamera.localEulerAngles = new Vector3(_cameraPitch, 0f, 0f);

        // — Movimiento —
        float h = Mathf.Clamp(Input.GetAxis("Horizontal") + GetAxisSafe(gamepadMoveX), -1f, 1f);
        float v = Mathf.Clamp(Input.GetAxis("Vertical")   + GetAxisSafe(gamepadMoveY), -1f, 1f);

        Vector3 move = transform.right * h + transform.forward * v;
        _cc.Move(move * walkSpeed * Time.deltaTime);
    }

    // ═══════════════════════════════════════════════════
    //  MODO VR
    // ═══════════════════════════════════════════════════
    void UpdateVR()
    {
        // El headset mueve la cámara solo. Aquí solo trasladamos al jugador.

        // 1. Intentar joystick XR (mando nativo de VR)
        Vector2 joystick = GetXRJoystick();

        // 2. Fallback: mando genérico de consola conectado al PC/teléfono
        if (joystick == Vector2.zero)
            joystick = new Vector2(GetAxisSafe(gamepadMoveX), GetAxisSafe(gamepadMoveY));

        // Dirección relativa a donde mira el headset
        Vector3 forward = playerCamera != null
            ? Vector3.ProjectOnPlane(playerCamera.forward, Vector3.up).normalized
            : transform.forward;
        Vector3 right = playerCamera != null
            ? Vector3.ProjectOnPlane(playerCamera.right, Vector3.up).normalized
            : transform.right;

        _cc.Move((right * joystick.x + forward * joystick.y) * walkSpeed * Time.deltaTime);
    }

    Vector2 GetXRJoystick()
    {
        var devices = new List<InputDevice>();

        InputDevices.GetDevicesWithCharacteristics(
            InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller, devices);

        if (devices.Count == 0)
            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Controller, devices);

        foreach (var dev in devices)
            if (dev.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
                return axis;

        return Vector2.zero;
    }

    // ═══════════════════════════════════════════════════
    //  UTILIDADES
    // ═══════════════════════════════════════════════════
    void ApplyGravity()
    {
        if (_cc.isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;

        _velocity.y += gravity * Time.deltaTime;
        _cc.Move(_velocity * Time.deltaTime);
    }

    void HandleCursorLock()
    {
        if (_isVR) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        { Cursor.lockState = CursorLockMode.None;   Cursor.visible = true; }
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
    }

    float GetAxisSafe(string axis)
    {
        try   { return Input.GetAxis(axis); }
        catch { return 0f; }
    }
}