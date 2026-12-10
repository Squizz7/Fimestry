using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Slot numerado del panel derecho.
/// Acepta tarjetas arrastradas mediante IDropHandler.
/// También permite intercambiar: si ya tiene una tarjeta y llega otra,
/// devuelve la anterior al panel izquierdo.
///
/// Estructura recomendada del prefab:
///   SlotReporte  [Image, SlotReporte]
///     ├── TextoNumero  [TextMeshProUGUI]  → "1."
///     ├── TextoVacio   [TextMeshProUGUI]  → "— Arrastrar aquí —"  (se oculta al llenarse)
///     └── (las tarjetas se reparentan aquí al soltarse)
/// </summary>
public class SlotReporte : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    // ── Referencias ─────────────────────────────────────────────────
    [Header("Componentes")]
    public TextMeshProUGUI textoNumero;
    public TextMeshProUGUI textoVacio;   // placeholder "Arrastrar aquí"

    [Header("Colores del slot")]
    public Color colorVacio    = new Color(0.12f, 0.12f, 0.18f, 0.85f);
    public Color colorHover    = new Color(0.20f, 0.50f, 0.90f, 0.50f);
    public Color colorOcupado  = new Color(0.10f, 0.28f, 0.55f, 0.85f);
    public Color colorCorrecto = new Color(0.00f, 0.75f, 0.35f, 0.80f);
    public Color colorError    = new Color(0.85f, 0.15f, 0.20f, 0.80f);

    // ── Estado ───────────────────────────────────────────────────────
    public bool   TieneSeccion  => tarjetaActual != null;
    public string SeccionActual => tarjetaActual?.NombreSeccion;

    private Image          imagen;
    private SeccionDraggable tarjetaActual;
    private int            numero;

    // ================================================================
    //  INICIALIZACIÓN (llamada desde Practica1Manager)
    // ================================================================
    public void Inicializar(int posicion)
    {
        numero = posicion;
        imagen = GetComponent<Image>();

        if (textoNumero) textoNumero.text = $"{posicion}.";
        if (textoVacio)  textoVacio.text  = "— Arrastra aquí —";

        ActualizarAspecto();
    }

    // ================================================================
    //  POINTER ENTER / EXIT (hover mientras se arrastra)
    // ================================================================
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Solo resaltar si se está arrastrando algo
        if (eventData.dragging && imagen)
            imagen.color = colorHover;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (imagen) imagen.color = TieneSeccion ? colorOcupado : colorVacio;
    }

    // ================================================================
    //  DROP — llega una tarjeta
    // ================================================================
    public void OnDrop(PointerEventData eventData)
    {
        SeccionDraggable tarjetaEntrante =
            eventData.pointerDrag?.GetComponent<SeccionDraggable>();

        if (tarjetaEntrante == null) return;

        // Si ya hay una tarjeta en este slot → devolverla al origen
        if (tarjetaActual != null)
        {
            tarjetaActual.NotificarLiberado();
            tarjetaActual = null;
        }

        // Aceptar la nueva tarjeta
        tarjetaActual = tarjetaEntrante;
        tarjetaEntrante.ColocarEnSlot(this);

        ActualizarAspecto();
        Practica1Manager.Instancia.NotificarCambio();
    }

    // ================================================================
    //  LIBERAR (tarjeta se va a otro slot o vuelve al origen)
    // ================================================================
    public void LiberarSeccion()
    {
        tarjetaActual = null;
        ActualizarAspecto();
        Practica1Manager.Instancia.NotificarCambio();
    }

    // ================================================================
    //  MOSTRAR VEREDICTO (llamado por Practica1Manager tras Verificar)
    // ================================================================
    public void MostrarVeredicto(bool correcto)
    {
        if (imagen) imagen.color = correcto ? colorCorrecto : colorError;

        // Texto indicador encima del slot
        if (textoVacio)
        {
            textoVacio.gameObject.SetActive(true);
            textoVacio.text = correcto ? "✓ Correcto" : "✗ Incorrecto";
            textoVacio.color = correcto
                ? new Color(0.85f, 1f, 0.85f)
                : new Color(1f,   0.85f, 0.85f);
        }
    }

    // ================================================================
    //  ASPECTO INTERNO
    // ================================================================
    void ActualizarAspecto()
    {
        if (imagen) imagen.color = TieneSeccion ? colorOcupado : colorVacio;
        if (textoVacio) textoVacio.gameObject.SetActive(!TieneSeccion);
    }
}
