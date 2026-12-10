using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.XR;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// ControlesAuto — Pantalla de controles del juego.
///
/// Misma arquitectura que Practica2Auto:
///   • Canvas World Space generado por código (sin prefabs, sin Canvas en escena).
///   • Reticle de 14 px: sigue el mouse en PC, sigue la vista en VR.
///   • Clic en PC / dwell + gatillo en VR para presionar el botón "Regresar".
///   • Detecta automáticamente si está en VR o PC y resalta la columna activa.
///   • SalirAlSelector() restaura el cursor antes de cambiar de escena.
///
/// SETUP: Crea un GameObject vacío, adjunta este script y arrastra el Main Camera
///        al campo "Camara OVR". No se necesita nada más.
/// </summary>
public class ControlesAuto : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────
    [Header("Camara (arrastra el Main Camera aqui)")]
    public Transform camaraOVR;

    [Header("Canvas flotante")]
    public float distanciaAlFrente = 3.0f;
    public float alturaPanel       = 0.0f;
    public float anchoMetros       = 4.2f;

    [Header("Gaze VR — segundos mirando para activar")]
    public float dwellTime = 1.5f;

    [Header("Escenas de navegacion")]
    public string escenaMenuPrincipal     = "MainMenu";   // ← escena del menu principal
    public string escenaSelectorPracticas = "MisPracticas"; // por si necesitas navegar al selector

    // ================================================================
    //  DATOS DE CONTROLES
    // ================================================================

    // Cada control: (icono/tecla, descripcion)
    struct Control { public string icono; public string descripcion; }

    static readonly Control[] CONTROLES_PC = new Control[]
    {
        new Control { icono = "W A S D",   descripcion = "Mover al jugador (adelante, izquierda, atras, derecha)" },
        new Control { icono = "MOUSE",     descripcion = "Mover el mouse para rotar la camara y apuntar" },
        new Control { icono = "CLIC IZQ",  descripcion = "Seleccionar elementos e interactuar con la actividad" },
        new Control { icono = "ESC",       descripcion = "Liberar el cursor del juego para mover el mouse libremente" },
        new Control { icono = "CLIC IZQ\n(canvas)",descripcion = "Volver a bloquear el cursor dentro del juego" },
    };

    static readonly Control[] CONTROLES_VR = new Control[]
    {
        new Control { icono = "JOY IZQ",   descripcion = "Joystick izquierdo: caminar y desplazarse por el laboratorio" },
        new Control { icono = "CABEZA",    descripcion = "Girar la cabeza: rotar la camara y apuntar con la vista" },
        new Control { icono = "TRIGGER",   descripcion = "Gatillo principal (indice): seleccionar e interactuar de inmediato" },
        new Control { icono = "GAZE",      descripcion = "Mirar un elemento 1.5 s seguidos: lo activa automaticamente (sin gatillo)" },
        new Control { icono = "BTN A / X", descripcion = "Boton primario del mando: accion secundaria o confirmacion" },
        new Control { icono = "BTN B / Y", descripcion = "Boton secundario del mando: cancelar o regresar" },
        new Control { icono = "JOY DER",   descripcion = "Joystick derecho: rotacion rapida (snap-turn) en algunos entornos VR" },
        new Control { icono = "GRIP",      descripcion = "Gatillo lateral (agarre): mantener para agarrar objetos fisicos del lab" },
    };

    // ================================================================
    //  PALETA (identica a Practica2Auto)
    // ================================================================
    static readonly Color C_FONDO       = new Color(0.04f, 0.08f, 0.16f, 0.96f);
    static readonly Color C_TITULO      = new Color(0.55f, 0.82f, 1.00f, 1.00f);
    static readonly Color C_BORDE       = new Color(0.25f, 0.55f, 1.00f, 0.50f);
    static readonly Color C_BTN_AZUL    = new Color(0.08f, 0.40f, 0.65f, 1.00f);
    static readonly Color C_BTN_ROJO    = new Color(0.68f, 0.12f, 0.12f, 1.00f);

    // Columna activa (modo detectado)
    static readonly Color C_COL_ACTIVA  = new Color(0.05f, 0.14f, 0.30f, 0.98f);
    // Columna inactiva (otro modo)
    static readonly Color C_COL_INACT   = new Color(0.03f, 0.07f, 0.14f, 0.70f);

    // Filas alternas dentro de cada columna
    static readonly Color C_FILA_PAR    = new Color(0.08f, 0.18f, 0.36f, 0.90f);
    static readonly Color C_FILA_IMPAR  = new Color(0.05f, 0.12f, 0.26f, 0.90f);

    // Caja del icono/tecla
    static readonly Color C_ICONO_PC    = new Color(0.14f, 0.42f, 0.78f, 1.00f);
    static readonly Color C_ICONO_VR    = new Color(0.48f, 0.22f, 0.68f, 1.00f);

    // Reticle
    static readonly Color C_RET_IDLE    = new Color(1.00f, 1.00f, 1.00f, 0.75f);
    static readonly Color C_RET_HOVER   = new Color(0.30f, 0.85f, 1.00f, 1.00f);
    static readonly Color C_RET_FILL    = new Color(0.30f, 0.90f, 1.00f, 1.00f);

    // ================================================================
    //  ESTADO / REFS
    // ================================================================
    bool            _isVR        = false;
    Camera          _cam;
    Canvas          _canvas;
    GraphicRaycaster _raycaster;
    RectTransform   _canvasRT;

    // Reticle
    RectTransform   _reticulo;
    Image           _retAnillo;
    Image           _retFill;
    Button          _btnHovered;
    Button          _btnHoveredPrev;
    float           _dwellTimer  = 0f;
    bool            _triggerPrev = false;

    // ================================================================
    //  AWAKE
    // ================================================================
    void Awake()
    {
        if (camaraOVR == null) camaraOVR = Camera.main?.transform;
        _cam = camaraOVR?.GetComponent<Camera>()
            ?? camaraOVR?.GetComponentInChildren<Camera>();

        // Detectar VR
        var xrDisplays = new List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(xrDisplays);
        foreach (var d in xrDisplays) if (d.running) { _isVR = true; break; }

        AsegurarEventSystem();
        ConstruirUI();

        _raycaster = _canvas.GetComponent<GraphicRaycaster>();
        _canvasRT  = _canvas.GetComponent<RectTransform>();
        CrearReticulo();
    }

    void Update() => ActualizarReticulo();

    // ================================================================
    //  CONSTRUIR UI
    // ================================================================
    void ConstruirUI()
    {
        // ── Canvas World Space ──────────────────────────────────────
        var go = new GameObject("Canvas_Controles");
        _canvas = go.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.WorldSpace;
        if (_cam != null) _canvas.worldCamera = _cam;
        go.AddComponent<GraphicRaycaster>();

        var cr = go.GetComponent<RectTransform>();
        cr.sizeDelta = new Vector2(1400, 860);
        go.transform.localScale = Vector3.one * (anchoMetros / 1400f);
        PosicionarCanvasFrente(go.transform);

        // ── Fondo ───────────────────────────────────────────────────
        var fondo = CrearPanel(go.transform, "Fondo", C_FONDO);
        EstirarCompleto(fondo.GetComponent<RectTransform>());
        AgregarContorno(fondo, C_BORDE, 3);

        // ── Barra título ────────────────────────────────────────────
        var barTit = CrearPanel(fondo.transform, "BarTit",
            new Color(0.02f, 0.05f, 0.12f, 1f));
        SetAnchors(barTit, 0f, 0.920f, 1f, 1f);
        AgregarContorno(barTit, C_BORDE, 1);

        var tit = CrearTMP(barTit.transform, "Titulo",
            "Controles del Juego", 24, C_TITULO);
        EstirarCompleto(tit.GetComponent<RectTransform>());
        tit.alignment = TextAlignmentOptions.Center;
        tit.fontStyle = FontStyles.Bold;

        // ── Subtítulo modo activo ───────────────────────────────────
        string modoTxt = _isVR
            ? "Modo detectado:  Realidad Virtual (VR)  —  columna izquierda resaltada"
            : "Modo detectado:  Computadora (PC)  —  columna izquierda resaltada";
        var sub = CrearTMP(fondo.transform, "Sub", modoTxt,
            12, new Color(0.65f, 0.90f, 1f, 0.90f));
        SetAnchors(sub.gameObject, 0.01f, 0.880f, 0.99f, 0.920f);
        sub.alignment = TextAlignmentOptions.Center;

        // ── Encabezados de columna ──────────────────────────────────
        bool vrActivo = _isVR;

        // Cabecera columna izquierda
        var hdrL = CrearPanel(fondo.transform, "HdrL",
            new Color(0.04f, 0.10f, 0.22f, 1f));
        SetAnchors(hdrL, 0.01f, 0.835f, 0.49f, 0.880f);
        AgregarContorno(hdrL, C_BORDE, 1);

        string hdrLTxt = vrActivo ? "VR  —  Realidad Virtual  ★ ACTIVO" : "PC  —  Computadora  ★ ACTIVO";
        Color  hdrLCol = vrActivo ? new Color(0.65f, 0.45f, 1.00f) : C_TITULO;
        var tHL = CrearTMP(hdrL.transform, "T", hdrLTxt, 14, hdrLCol);
        EstirarCompleto(tHL.GetComponent<RectTransform>());
        tHL.alignment = TextAlignmentOptions.Center;
        tHL.fontStyle = FontStyles.Bold;

        // Cabecera columna derecha
        var hdrR = CrearPanel(fondo.transform, "HdrR",
            new Color(0.04f, 0.10f, 0.22f, 1f));
        SetAnchors(hdrR, 0.51f, 0.835f, 0.99f, 0.880f);
        AgregarContorno(hdrR, C_BORDE, 1);

        string hdrRTxt = vrActivo ? "PC  —  Computadora" : "VR  —  Realidad Virtual";
        Color  hdrRCol = new Color(0.55f, 0.65f, 0.80f);
        var tHR = CrearTMP(hdrR.transform, "T", hdrRTxt, 14, hdrRCol);
        EstirarCompleto(tHR.GetComponent<RectTransform>());
        tHR.alignment = TextAlignmentOptions.Center;
        tHR.fontStyle = FontStyles.Bold;

        // ── Separador vertical ──────────────────────────────────────
        var sep = CrearPanel(fondo.transform, "Sep", C_BORDE);
        SetAnchors(sep, 0.494f, 0.104f, 0.506f, 0.835f);

        // ── Columna izquierda (modo activo) ─────────────────────────
        var colL = CrearPanel(fondo.transform, "ColL", C_COL_ACTIVA);
        SetAnchors(colL, 0.01f, 0.104f, 0.49f, 0.835f);
        AgregarContorno(colL, vrActivo
            ? new Color(0.65f, 0.45f, 1.00f, 0.50f)
            : C_BORDE, 2);

        Control[] dataL = vrActivo ? CONTROLES_VR : CONTROLES_PC;
        Color iconoColorL = vrActivo ? C_ICONO_VR : C_ICONO_PC;
        CrearFilasControl(colL.transform, dataL, iconoColorL, vrActivo);

        // ── Columna derecha (modo inactivo) ─────────────────────────
        var colR = CrearPanel(fondo.transform, "ColR", C_COL_INACT);
        SetAnchors(colR, 0.51f, 0.104f, 0.99f, 0.835f);

        Control[] dataR = vrActivo ? CONTROLES_PC : CONTROLES_VR;
        Color iconoColorR = vrActivo ? C_ICONO_PC : C_ICONO_VR;
        CrearFilasControl(colR.transform, dataR, iconoColorR, !vrActivo);

        // ── Barra de botones ────────────────────────────────────────
        var barBot = CrearPanel(fondo.transform, "BarBot",
            new Color(0.02f, 0.05f, 0.12f, 1f));
        SetAnchors(barBot, 0f, 0f, 1f, 0.104f);
        AgregarContorno(barBot, C_BORDE, 1);

        var notaTxt = _isVR
            ? "Mira el boton y mantén la vista 1.5 s  —  o presiona el Gatillo para regresar"
            : "Haz clic en el boton para regresar al menu";
        var nota = CrearTMP(barBot.transform, "Nota", notaTxt, 11,
            new Color(0.60f, 0.78f, 1f, 0.80f));
        SetAnchors(nota.gameObject, 0.01f, 0.55f, 0.75f, 1f);
        nota.alignment = TextAlignmentOptions.MidlineLeft;

        CrearBoton(barBot.transform, "BtnVolver",
            "Regresar al Menu Principal", C_BTN_AZUL,
            new Vector2(0.76f, 0.08f), new Vector2(0.99f, 0.92f))
            .onClick.AddListener(SalirAlSelector);
    }

    // ================================================================
    //  CREAR FILAS DE CONTROLES
    // ================================================================
    void CrearFilasControl(Transform padre, Control[] controles,
                           Color colorIcono, bool modoActivo)
    {
        float opacidad = modoActivo ? 1f : 0.55f;

        for (int i = 0; i < controles.Length; i++)
        {
            var ctrl = controles[i];

            // Fila
            Color cFila = (i % 2 == 0 ? C_FILA_PAR : C_FILA_IMPAR);
            cFila.a = modoActivo ? 0.90f : 0.50f;
            var fila = CrearPanel(padre, $"Fila{i}", cFila);

            // Posicion mediante anchors proporcionales
            float totalFilas = controles.Length;
            float yMax = 1f - (i       / totalFilas);
            float yMin = 1f - ((i + 1f)/ totalFilas);
            // Pequeño padding entre filas
            float pad = 0.008f;
            SetAnchors(fila, 0.01f, yMin + pad, 0.99f, yMax - pad);

            // Caja del icono/tecla  (30% del ancho)
            var cajaIcono = CrearPanel(fila.transform, "Icono", colorIcono);
            cajaIcono.GetComponent<Image>().color =
                new Color(colorIcono.r, colorIcono.g, colorIcono.b, opacidad);
            SetAnchors(cajaIcono, 0f, 0.06f, 0.28f, 0.94f);
            AgregarContorno(cajaIcono, new Color(1f, 1f, 1f, 0.20f), 1);

            var tIcono = CrearTMP(cajaIcono.transform, "TIcono",
                ctrl.icono, 11, new Color(1f, 1f, 1f, opacidad));
            EstirarCompleto(tIcono.GetComponent<RectTransform>());
            tIcono.alignment = TextAlignmentOptions.Center;
            tIcono.fontStyle = FontStyles.Bold;
            tIcono.enableWordWrapping = true;

            // Descripcion  (70% del ancho)
            var tDesc = CrearTMP(fila.transform, "Desc",
                ctrl.descripcion, 11,
                new Color(0.84f, 0.93f, 1f, opacidad));
            var rtD = tDesc.GetComponent<RectTransform>();
            rtD.anchorMin = new Vector2(0.30f, 0f);
            rtD.anchorMax = new Vector2(1f, 1f);
            rtD.offsetMin = rtD.offsetMax = Vector2.zero;
            tDesc.alignment = TextAlignmentOptions.MidlineLeft;
            tDesc.enableWordWrapping = true;
            tDesc.margin = new Vector4(8f, 2f, 6f, 2f);
        }
    }

    // ================================================================
    //  REGRESAR AL MENÚ PRINCIPAL — restaurar cursor antes de cambiar escena
    // ================================================================
    void SalirAlSelector()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        if (Application.CanStreamedLevelBeLoaded(escenaMenuPrincipal))
            SceneManager.LoadScene(escenaMenuPrincipal);
        else
            Debug.LogWarning(
                $"[ControlesAuto] La escena '{escenaMenuPrincipal}' no esta en Build Settings.\n" +
                "Verifica el nombre exacto en File > Build Settings y actualiza el campo 'Escena Menu Principal' en el Inspector.");
    }

    // ================================================================
    //  POSICIONAR CANVAS
    // ================================================================
    void PosicionarCanvasFrente(Transform canvasTr)
    {
        if (camaraOVR == null) return;
        Vector3 fwd = camaraOVR.forward; fwd.y = 0f;
        if (fwd == Vector3.zero) fwd = Vector3.forward;
        fwd.Normalize();
        canvasTr.position = camaraOVR.position
                          + fwd * distanciaAlFrente
                          + Vector3.up * alturaPanel;
        canvasTr.rotation = Quaternion.LookRotation(fwd);
    }

    // ================================================================
    //  RETICLE — construccion (14 px, no bloquea raycasts)
    // ================================================================
    void CrearReticulo()
    {
        var go = new GameObject("Reticulo");
        go.transform.SetParent(_canvas.transform, false);
        go.transform.SetAsLastSibling();

        _reticulo           = go.AddComponent<RectTransform>();
        _reticulo.sizeDelta = new Vector2(14, 14);

        var cg = go.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        cg.interactable   = false;

        _retAnillo       = go.AddComponent<Image>();
        _retAnillo.color = C_RET_IDLE;

        var fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(go.transform, false);
        var fillRT       = fillGO.AddComponent<RectTransform>();
        fillRT.anchorMin = new Vector2(0.2f, 0.2f);
        fillRT.anchorMax = new Vector2(0.8f, 0.8f);
        fillRT.offsetMin = fillRT.offsetMax = Vector2.zero;
        _retFill         = fillGO.AddComponent<Image>();
        _retFill.color   = new Color(C_RET_FILL.r, C_RET_FILL.g, C_RET_FILL.b, 0f);

        go.SetActive(false);
    }

    // ================================================================
    //  RETICLE — logica frame a frame
    // ================================================================
    void ActualizarReticulo()
    {
        if (_cam == null || _canvas == null) return;

        Ray rayo = _isVR
            ? new Ray(camaraOVR.position, camaraOVR.forward)
            : _cam.ScreenPointToRay(Input.mousePosition);

        var plano = new Plane(
            -_canvas.transform.forward,
             _canvas.transform.position);

        if (!plano.Raycast(rayo, out float dist))
        { OcultarReticulo(); return; }

        Vector3 hitMundo = rayo.GetPoint(dist);
        Vector2 screenPt = _cam.WorldToScreenPoint(hitMundo);

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRT, screenPt, _cam, out Vector2 localPt)
            || !_canvasRT.rect.Contains(localPt))
        { OcultarReticulo(); return; }

        _reticulo.gameObject.SetActive(true);
        _reticulo.anchoredPosition = localPt;

        // Detectar botón bajo el puntero
        var ped     = new PointerEventData(EventSystem.current) { position = screenPt };
        var results = new List<RaycastResult>();
        _raycaster.Raycast(ped, results);

        Button btnBajo = null;
        foreach (var r in results)
        {
            var b = r.gameObject.GetComponentInParent<Button>();
            if (b != null && b.interactable) { btnBajo = b; break; }
        }

        if (btnBajo != _btnHoveredPrev)
        {
            _dwellTimer     = 0f;
            _btnHoveredPrev = btnBajo;
        }
        _btnHovered = btnBajo;

        bool hayBoton = _btnHovered != null;
        _retAnillo.color = hayBoton ? C_RET_HOVER : C_RET_IDLE;

        if (hayBoton)
        {
            if (_isVR)
            {
                _dwellTimer += Time.deltaTime;
                float prog = Mathf.Clamp01(_dwellTimer / dwellTime);
                _retFill.color       = new Color(C_RET_FILL.r, C_RET_FILL.g, C_RET_FILL.b, prog);
                _reticulo.localScale = Vector3.one * (1f + prog * 0.28f);

                if (_dwellTimer >= dwellTime || LeerGatilloXR())
                {
                    ResetearReticulo();
                    _btnHovered.onClick.Invoke();
                }
            }
            else
            {
                _retFill.color       = new Color(C_RET_FILL.r, C_RET_FILL.g, C_RET_FILL.b, 0.50f);
                _reticulo.localScale = Vector3.one * 1.10f;

                if (Input.GetMouseButtonDown(0))
                    _btnHovered.onClick.Invoke();
            }
        }
        else
        {
            ResetearReticulo();
        }
    }

    void OcultarReticulo()
    {
        if (_reticulo != null) _reticulo.gameObject.SetActive(false);
        _btnHovered = _btnHoveredPrev = null;
        _dwellTimer = 0f;
    }

    void ResetearReticulo()
    {
        _dwellTimer = 0f;
        if (_reticulo == null) return;
        _reticulo.localScale = Vector3.one;
        _retFill.color = new Color(C_RET_FILL.r, C_RET_FILL.g, C_RET_FILL.b, 0f);
    }

    bool LeerGatilloXR()
    {
        var devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(
            InputDeviceCharacteristics.Controller, devices);

        bool ahora = false;
        foreach (var dev in devices)
        {
            bool trig, btn;
            if (dev.TryGetFeatureValue(CommonUsages.triggerButton, out trig) && trig) ahora = true;
            if (dev.TryGetFeatureValue(CommonUsages.primaryButton,  out btn)  && btn)  ahora = true;
        }
        bool press   = ahora && !_triggerPrev;
        _triggerPrev = ahora;
        return press;
    }

    // ================================================================
    //  HELPERS UI (identicos a Practica2Auto)
    // ================================================================
    GameObject CrearPanel(Transform padre, string nombre, Color color)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.AddComponent<Image>().color = color;
        go.AddComponent<RectTransform>();
        return go;
    }

    TextMeshProUGUI CrearTMP(Transform padre, string nombre, string texto,
                              int size, Color color)
    {
        var go  = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = texto; tmp.fontSize = size; tmp.color = color;
        tmp.raycastTarget = false;
        go.AddComponent<RectTransform>();
        return tmp;
    }

    Button CrearBoton(Transform padre, string nombre, string label, Color color,
                      Vector2 aMin, Vector2 aMax)
    {
        var go  = CrearPanel(padre, nombre, color);
        SetAnchors(go, aMin.x, aMin.y, aMax.x, aMax.y);
        var btn = go.AddComponent<Button>();
        var cb  = btn.colors;
        cb.highlightedColor = new Color(
            Mathf.Min(color.r + 0.20f, 1f),
            Mathf.Min(color.g + 0.20f, 1f),
            Mathf.Min(color.b + 0.20f, 1f));
        cb.pressedColor = new Color(
            Mathf.Max(color.r - 0.14f, 0f),
            Mathf.Max(color.g - 0.14f, 0f),
            Mathf.Max(color.b - 0.14f, 0f));
        btn.colors = cb;
        var tmp = CrearTMP(go.transform, "Lbl", label, 14, Color.white);
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        EstirarCompleto(tmp.GetComponent<RectTransform>());
        return btn;
    }

    void EstirarCompleto(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    void SetAnchors(GameObject go, float x0, float y0, float x1, float y1)
    {
        var rt = go.GetComponent<RectTransform>()
              ?? go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(x0, y0);
        rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    void AgregarContorno(GameObject go, Color color, float grosor)
    {
        var o = go.AddComponent<Outline>();
        o.effectColor    = color;
        o.effectDistance = new Vector2(grosor, -grosor);
    }

    void AsegurarEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }
}
