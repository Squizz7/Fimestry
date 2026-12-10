using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Tarjeta arrastrable del panel izquierdo.
/// Implementa los tres handlers de Unity UI para drag & drop en Canvas (Screen Space / World Space).
///
/// Estructura recomendada del prefab:
///   TarjetaSeccion  [Image, CanvasGroup, SeccionDraggable]
///     └── TextoNombre  [TextMeshProUGUI]
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class SeccionDraggable : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    // ── Referencias ─────────────────────────────────────────────────
    [Header("Componentes")]
    public TextMeshProUGUI textoNombre;

    [Header("Colores")]
    public Color colorNormal    = new Color(0.15f, 0.45f, 0.85f, 1f);
    public Color colorHover     = new Color(0.25f, 0.60f, 1.00f, 1f);
    public Color colorArrastrando = new Color(0.10f, 0.30f, 0.65f, 1f);

    // ── Estado ───────────────────────────────────────────────────────
    public string NombreSeccion { get; private set; }
    public bool   EstaEnSlot    => slotActual != null;

    private CanvasGroup    canvasGroup;
    private Image          imagen;
    private Canvas         canvas;
    private RectTransform  rectTransform;

    private Transform  padreOriginal;   // Contenedor del panel izquierdo
    private Vector3    posicionOriginal; // Por si el drop falla → regresar
    private SlotReporte slotActual;     // Slot donde está alojada (null = libre)

    // ================================================================
    //  INICIALIZACIÓN (llamada desde Practica1Manager)
    // ================================================================
    public void Inicializar(string nombre)
    {
        NombreSeccion = nombre;
        if (textoNombre) textoNombre.text = nombre;
    }

    void Awake()
    {
        canvasGroup   = GetComponent<CanvasGroup>();
        imagen        = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();

        // Buscar el Canvas raíz para el cálculo de posición
        canvas = GetComponentInParent<Canvas>();
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            canvas = canvas.rootCanvas;

        padreOriginal = transform.parent;
        if (imagen) imagen.color = colorNormal;
    }

    // ================================================================
    //  POINTER ENTER / EXIT  (hover visual)
    // ================================================================
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!EstaEnSlot && imagen) imagen.color = colorHover;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!EstaEnSlot && imagen) imagen.color = colorNormal;
    }

    // ================================================================
    //  BEGIN DRAG
    // ================================================================
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Si ya estaba en un slot, liberarlo
        if (slotActual != null)
        {
            slotActual.LiberarSeccion();
            slotActual = null;
        }

        posicionOriginal = rectTransform.position;

        // Mover al Canvas raíz para que quede por encima de todo
        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();   // renderizado al frente

        // Durante el arrastre: no bloquear raycasts (dejar pasar al slot debajo)
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha          = 0.85f;
        if (imagen) imagen.color   = colorArrastrando;
    }

    // ================================================================
    //  DRAG (seguir al ratón)
    // ================================================================
    public void OnDrag(PointerEventData eventData)
    {
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            rectTransform.position = eventData.position;
        }
        else
        {
            // World Space / Screen Space Camera — necesita conversión
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    canvas.GetComponent<RectTransform>(),
                    eventData.position,
                    canvas.worldCamera,
                    out Vector3 worldPoint))
            {
                rectTransform.position = worldPoint;
            }
        }
    }

    // ================================================================
    //  END DRAG
    // ================================================================
    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha          = 1f;

        // Si NO cayó en un slot (SlotReporte.OnDrop lo gestiona),
        // regresar al panel izquierdo
        if (slotActual == null)
            RegresarAlOrigen();
    }

    // ================================================================
    //  LLAMADO POR SlotReporte cuando acepta esta tarjeta
    // ================================================================
    public void ColocarEnSlot(SlotReporte slot)
    {
        slotActual = slot;

        // Reparentar dentro del slot y centrar
        transform.SetParent(slot.transform, false);
        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.anchorMin        = Vector2.zero;
        rectTransform.anchorMax        = Vector2.one;
        rectTransform.sizeDelta        = Vector2.zero;

        if (imagen) imagen.color = colorNormal;
    }

    // ================================================================
    //  REGRESAR AL PANEL IZQUIERDO (drop fallido)
    // ================================================================
    public void RegresarAlOrigen()
    {
        transform.SetParent(padreOriginal, true);
        rectTransform.position = posicionOriginal;
        if (imagen) imagen.color = colorNormal;
    }

    // ================================================================
    //  LLAMADO POR SlotReporte cuando libera esta tarjeta
    // ================================================================
    public void NotificarLiberado()
    {
        slotActual = null;
        RegresarAlOrigen();
    }
}
