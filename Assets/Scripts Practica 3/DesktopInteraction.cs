using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DesktopInteraction : MonoBehaviour
{
    [Header("Raycast")]
    public float interactionDistance = 5f;
    public LayerMask interactableLayer;

    [Header("Posición de la botella en pantalla (estilo FPS)")]
    public Vector3 bottleHoldLocalPosition = new Vector3(0.3f, -0.3f, 0.6f);
    public Vector3 bottleHoldLocalRotation = new Vector3(0f, 0f, 0f);

    [Header("Posición de probeta agarrada")]
    public Vector3 tubeHoldLocalPosition = new Vector3(0f, -0.2f, 1.2f);

    [Header("Snap a la balanza")]
    public Transform snapPoint;          // arrastra aquí el centro del plato
    public float snapDistance = 0.4f;    // distancia para que haga snap

    [Header("UI")]
    public TextMeshProUGUI helpText;
    public GraphicRaycaster graphicRaycaster;  // arrastra el Canvas de la calculadora

    private Camera mainCamera;
    private GameObject heldObject;
    private Rigidbody heldRb;
    private LiquidContainer heldContainer;
    private WaterBottle heldBottle;
    private bool isSnapped = false;
    private GameObject objectInSight;

    void Start()
    {
        mainCamera = Camera.main;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCursorLock();
        DetectObjectInSight();

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null) TryPickUp();
            else Drop();
        }

        if (Input.GetKeyDown(KeyCode.Q) && heldBottle != null)
            TryPourWater();

        if (heldObject != null && !isSnapped)
            MoveHeldObject();

        // Click izquierdo sobre UI cuando el cursor está libre
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.None)
            HandleUIClick();

        UpdateHelpText();
        CheckSnap();
    }

    // ── CURSOR ──────────────────────────────────────────
    void HandleCursorLock()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // ── DETECCIÓN EN MIRA ────────────────────────────────
    void DetectObjectInSight()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            objectInSight = null;
            return;
        }

        Ray ray = new Ray(mainCamera.transform.position,
                          mainCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance,
                            interactableLayer, QueryTriggerInteraction.Ignore))
        {
            // Subir al padre si el componente no está en el hijo
            LiquidContainer lc = hit.collider.GetComponentInParent<LiquidContainer>();
            WaterBottle wb     = hit.collider.GetComponentInParent<WaterBottle>();
            Rigidbody rb       = hit.collider.GetComponentInParent<Rigidbody>();

            if (lc != null)       objectInSight = lc.gameObject;
            else if (wb != null)  objectInSight = wb.gameObject;
            else if (rb != null)  objectInSight = rb.gameObject;
            else                  objectInSight = hit.collider.gameObject;
        }
        else
        {
            objectInSight = null;
        }
    }

    // ── AGARRAR ─────────────────────────────────────────
    void TryPickUp()
    {
        if (objectInSight == null) return;

        Rigidbody rb = objectInSight.GetComponent<Rigidbody>()
                       ?? objectInSight.GetComponentInParent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogWarning($"{objectInSight.name} no tiene Rigidbody.");
            return;
        }

        heldObject = rb.gameObject;
        heldRb     = rb;
        heldRb.useGravity     = false;
        heldRb.linearDamping  = 20f;
        heldRb.angularDamping = 20f;
        heldRb.interpolation  = RigidbodyInterpolation.Interpolate;
        heldRb.angularVelocity = Vector3.zero;

        heldContainer = heldObject.GetComponentInChildren<LiquidContainer>()
                        ?? heldObject.GetComponent<LiquidContainer>();
        heldBottle    = heldObject.GetComponentInChildren<WaterBottle>()
                        ?? heldObject.GetComponent<WaterBottle>();

        isSnapped = false;
        Debug.Log($"Agarrado: {heldObject.name}");
    }

    // ── SOLTAR ──────────────────────────────────────────
    void Drop()
    {
        if (heldRb == null) return;

        heldRb.useGravity     = true;
        heldRb.linearDamping  = 0f;
        heldRb.angularDamping = 0.05f;
        heldRb.interpolation  = RigidbodyInterpolation.None;

        if (!isSnapped)
            heldRb.linearVelocity = mainCamera.transform.forward * 1f;

        heldRb.angularVelocity = Vector3.zero;

        Debug.Log($"Soltado: {heldObject.name}");
        heldObject    = null;
        heldRb        = null;
        heldContainer = null;
        heldBottle    = null;
        isSnapped     = false;
    }

    // ── MOVER OBJETO AGARRADO ───────────────────────────
    void MoveHeldObject()
    {
        Vector3 localPos = (heldBottle != null)
            ? bottleHoldLocalPosition
            : tubeHoldLocalPosition;

        Vector3 targetPos = mainCamera.transform.TransformPoint(localPos);
        heldRb.linearVelocity = (targetPos - heldObject.transform.position) * 20f;

        // Rotación estilo FPS para la botella
        if (heldBottle != null)
        {
            Quaternion targetRot = mainCamera.transform.rotation *
                                   Quaternion.Euler(bottleHoldLocalRotation);
            heldObject.transform.rotation = Quaternion.Slerp(
                heldObject.transform.rotation, targetRot, Time.deltaTime * 15f);
        }
        else
        {
            // Probeta se mantiene vertical
            Quaternion targetRot = Quaternion.Euler(
                0f, mainCamera.transform.eulerAngles.y, 0f);
            heldObject.transform.rotation = Quaternion.Slerp(
                heldObject.transform.rotation, targetRot, Time.deltaTime * 10f);
        }
    }

    // ── SNAP A LA BALANZA ───────────────────────────────
    void CheckSnap()
    {
        if (heldObject == null || snapPoint == null) return;
        if (heldBottle != null) return; // la botella no hace snap

        float dist = Vector3.Distance(heldObject.transform.position,
                                      snapPoint.position);

        if (dist < snapDistance && !isSnapped)
        {
            // Hacer snap
            isSnapped = true;
            heldRb.useGravity     = false;
            heldRb.linearVelocity = Vector3.zero;
            heldRb.angularVelocity = Vector3.zero;
            heldObject.transform.position = snapPoint.position;
            heldObject.transform.rotation = snapPoint.rotation;
            heldRb.isKinematic = true;

            Debug.Log($"Snap! {heldObject.name} fijado en la balanza.");

            // Actualizar la balanza si existe Scale en la escena
            Scale scale = FindFirstObjectByType<Scale>();
            if (scale != null) scale.UpdateDisplay();
        }
    }

    // ── VERTER AGUA ─────────────────────────────────────
    void TryPourWater()
    {
        Ray ray = new Ray(mainCamera.transform.position,
                          mainCamera.transform.forward);

        // Método 1: raycast apuntando a probeta
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            LiquidContainer lc = hit.collider.GetComponentInParent<LiquidContainer>();
            if (lc != null && lc.gameObject != heldObject)
            {
                lc.PourWater();
                Debug.Log($"Agua vertida en {lc.liquidData.liquidName}");
                return;
            }
        }

        // Método 2: por proximidad
        Collider[] nearby = Physics.OverlapSphere(
                                heldObject.transform.position, 0.5f);
        foreach (Collider col in nearby)
        {
            LiquidContainer lc = col.GetComponentInParent<LiquidContainer>();
            if (lc != null && lc.gameObject != heldObject)
            {
                lc.PourWater();
                Debug.Log($"Agua vertida por proximidad en {lc.liquidData.liquidName}");
                return;
            }
        }
    }

    // ── CLICK EN UI (botones calculadora) ───────────────
    void HandleUIClick()
    {
        if (graphicRaycaster == null) return;

        PointerEventData ped = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        var results = new System.Collections.Generic.List<RaycastResult>();
        graphicRaycaster.Raycast(ped, results);

        foreach (var result in results)
        {
            Button btn = result.gameObject.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.Invoke();
                return;
            }
        }
    }

    // ── TEXTO AYUDA ─────────────────────────────────────
    void UpdateHelpText()
    {
        if (helpText == null) return;

        if (isSnapped)
        {
            helpText.text = "Probeta en balanza  |  [E] Quitar";
            return;
        }

        if (heldObject != null)
        {
            string nombre = heldContainer != null
                ? heldContainer.liquidData.liquidName
                : heldObject.name;

            helpText.text = heldBottle != null
                ? $"Sosteniendo: {nombre}  |  [E] Soltar  |  [Q] Verter"
                : $"Sosteniendo: {nombre}  |  [E] Soltar  |  Acércala a la balanza";
            return;
        }

        if (objectInSight != null)
        {
            LiquidContainer lc = objectInSight.GetComponentInParent<LiquidContainer>()
                                 ?? objectInSight.GetComponent<LiquidContainer>();
            WaterBottle wb     = objectInSight.GetComponentInParent<WaterBottle>()
                                 ?? objectInSight.GetComponent<WaterBottle>();

            if (lc != null)
                helpText.text = $"[E] Agarrar {lc.liquidData.liquidName}";
            else if (wb != null)
                helpText.text = "[E] Agarrar bote de agua";
            else
                helpText.text = "[E] Agarrar";
            return;
        }

        // Hint para la UI cuando el cursor está libre
        if (Cursor.lockState == CursorLockMode.None)
            helpText.text = "Haz clic en los botones  |  [Tab] Volver";
        else
            helpText.text = "[Esc] Abrir calculadora";
    }

    void OnDrawGizmos()
    {
        if (mainCamera == null) return;
        Gizmos.color = objectInSight != null ? Color.green : Color.red;
        Gizmos.DrawRay(mainCamera.transform.position,
                       mainCamera.transform.forward * interactionDistance);

        if (snapPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(snapPoint.position, snapDistance);
        }
    }
}