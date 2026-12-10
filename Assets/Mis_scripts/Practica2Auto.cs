using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.XR;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Práctica 2 — Relacionar elemento de seguridad con su función.
///
/// ACTIVIDAD:
///   Columna izquierda  → Tarjeta "imagen" del elemento (color único + código + nombre).
///   Columna derecha    → Tarjeta con la función/descripción barajada.
///   El alumno hace clic/gaze en un elemento, luego en la función correspondiente.
///   Cuando todos están relacionados aparece "Verificar" y muestra el porcentaje.
///
/// INTERACCIÓN:
///   PC  → Reticle pequeño sigue al mouse. Clic izquierdo activa el elemento.
///   VR  → Reticle sigue la vista. Mirar DWELL_TIME segundos o pulsar gatillo activa.
///
/// BUGS CORREGIDOS vs. versión anterior:
///   1. Reticle reducido a 14 px (antes 28 px, demasiado grande).
///   2. SalirAlSelector() restaura Cursor.lockState y Cursor.visible antes de cambiar escena.
///   3. Clic en PC detectado manualmente (no depende del EventSystem sobre canvas World Space).
/// </summary>
public class Practica2Auto : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────
    [Header("Camara (arrastra el Main Camera aqui)")]
    public Transform camaraOVR;

    [Header("Canvas flotante")]
    public float distanciaAlFrente = 3.0f;
    public float alturaPanel       = 0.0f;
    public float anchoMetros       = 4.0f;

    [Header("Gaze VR — segundos mirando para activar")]
    public float dwellTime = 1.5f;

    [Header("Escena del menu principal")]
    public string escenaSelectorPracticas = "MisPracticas";

    // ================================================================
    //  DATOS — 9 elementos de seguridad
    //  Calculo de ajuste:
    //    Canvas 860 px alto | area de columnas = 614 px (anchors 0.104 a 0.818)
    //    padding 4px c/lado, spacing 3px entre cartas
    //    alto por carta = (614 - 8 - 8*3) / 9 = 582/9 ≈ 63 px  → caben exactas, sin scroll
    // ================================================================
    const float ALTO_CARTA = 63f;   // altura fija de cada tarjeta en px canvas

    struct Elemento
    {
        public string nombre;
        public string codigo;      // 3 letras, simula el "icono" de la imagen
        public string funcion;     // descripcion que aparece en la columna derecha
        public Color  colorTarjeta;
    }

    static readonly Elemento[] DATOS = new Elemento[]
    {
        new Elemento { nombre = "Equipo de Proteccion Personal", codigo = "EPP",
            funcion     = "Protege la piel, ojos y ropa del usuario contra salpicaduras y derrames de reactivos quimicos.",
            colorTarjeta = new Color(0.14f, 0.42f, 0.78f) },

        new Elemento { nombre = "Campana de Extraccion", codigo = "CAM",
            funcion     = "Capta vapores y gases toxicos generados durante experimentos y los expulsa al exterior del laboratorio.",
            colorTarjeta = new Color(0.16f, 0.58f, 0.52f) },

        new Elemento { nombre = "Regadera de Emergencia", codigo = "REG",
            funcion     = "Lava el cuerpo con gran caudal de agua cuando sustancias corrosivas o inflamables caen sobre la piel.",
            colorTarjeta = new Color(0.20f, 0.38f, 0.70f) },

        new Elemento { nombre = "Lavaojos", codigo = "LAV",
            funcion     = "Enjuaga los ojos durante al menos 15 minutos si son salpicados por un reactivo quimico peligroso.",
            colorTarjeta = new Color(0.48f, 0.22f, 0.68f) },

        new Elemento { nombre = "Extinguidor", codigo = "EXT",
            funcion     = "Combate incendios de liquidos inflamables (Clase B) usando CO2 o polvo quimico seco.",
            colorTarjeta = new Color(0.76f, 0.18f, 0.14f) },

        new Elemento { nombre = "Botiquin de Primeros Auxilios", codigo = "BOT",
            funcion     = "Provee materiales de atencion inmediata (vendas, gasas, antiseptico) mientras llega asistencia medica.",
            colorTarjeta = new Color(0.14f, 0.56f, 0.28f) },

        new Elemento { nombre = "Senalizacion de Peligro", codigo = "SEN",
            funcion     = "Informa sobre riesgos de sustancias mediante pictogramas SGA/GHS visibles en todo el laboratorio.",
            colorTarjeta = new Color(0.78f, 0.52f, 0.04f) },

        new Elemento { nombre = "Manta Ignifuga", codigo = "MAN",
            funcion     = "Sofoca llamas pequenas cortando el suministro de oxigeno; no debe agitarse para no avivar el fuego.",
            colorTarjeta = new Color(0.62f, 0.14f, 0.14f) },

        new Elemento { nombre = "Almacenamiento de Reactivos", codigo = "ALM",
            funcion     = "Guarda quimicos de forma segura separando incompatibles en un area ventilada y correctamente etiquetada.",
            colorTarjeta = new Color(0.28f, 0.48f, 0.18f) },
    };

    // ================================================================
    //  PALETA DE COLORES
    // ================================================================
    static readonly Color C_FONDO       = new Color(0.04f, 0.08f, 0.16f, 0.96f);
    static readonly Color C_TITULO      = new Color(0.55f, 0.82f, 1.00f, 1.00f);
    static readonly Color C_BORDE       = new Color(0.25f, 0.55f, 1.00f, 0.50f);
    static readonly Color C_FUNC_BASE   = new Color(0.06f, 0.13f, 0.26f, 0.95f);
    static readonly Color C_SELECCION   = new Color(0.92f, 0.74f, 0.04f, 1.00f);  // dorado
    static readonly Color C_EMPAREJADO  = new Color(0.14f, 0.52f, 0.52f, 1.00f);  // teal
    static readonly Color C_CORRECTO    = new Color(0.08f, 0.65f, 0.28f, 1.00f);  // verde
    static readonly Color C_ERROR       = new Color(0.78f, 0.12f, 0.14f, 1.00f);  // rojo
    static readonly Color C_BTN_AZUL    = new Color(0.08f, 0.40f, 0.65f, 1.00f);
    static readonly Color C_BTN_ROJO    = new Color(0.68f, 0.12f, 0.12f, 1.00f);
    static readonly Color C_BTN_GRIS    = new Color(0.18f, 0.22f, 0.35f, 1.00f);

    // ── Reticle ───────────────────────────────────────────────────
    static readonly Color C_RET_IDLE    = new Color(1.00f, 1.00f, 1.00f, 0.75f);
    static readonly Color C_RET_HOVER   = new Color(0.30f, 0.85f, 1.00f, 1.00f);
    static readonly Color C_RET_FILL    = new Color(0.30f, 0.90f, 1.00f, 1.00f);

    // ================================================================
    //  CLASES INTERNAS
    // ================================================================
    class CartaIzq
    {
        public int   indice;       // índice en DATOS[]
        public GameObject go;
        public Image imgFondo;
        public Color colorBase;
    }

    class CartaDer
    {
        public int   indice;       // índice en DATOS[] cuya funcion describe
        public GameObject go;
        public Image imgFondo;
    }

    // ================================================================
    //  ESTADO
    // ================================================================
    readonly List<CartaIzq> cartasIzq = new List<CartaIzq>();
    readonly List<CartaDer> cartasDer = new List<CartaDer>();
    CartaIzq selIzq = null;                                    // elemento seleccionado
    readonly Dictionary<CartaIzq, CartaDer> pares
        = new Dictionary<CartaIzq, CartaDer>();                // pares realizados

    // ================================================================
    //  REFERENCIAS UI
    // ================================================================
    Canvas          canvasPrincipal;
    GraphicRaycaster _raycaster;
    RectTransform   _canvasRT;
    Transform       contenedorIzq;
    Transform       contenedorDer;
    TextMeshProUGUI textoProgreso;
    Button          btnVerificar;
    GameObject      panelResultados;
    TextMeshProUGUI textoDetalle;
    TextMeshProUGUI textoPuntaje;

    // ================================================================
    //  RETICLE / GAZE
    // ================================================================
    bool          _isVR          = false;
    Camera        _cam;
    RectTransform _reticulo;
    Image         _retAnillo;
    Image         _retFill;
    Button        _btnHovered;
    Button        _btnHoveredPrev;
    float         _dwellTimer    = 0f;
    bool          _triggerPrev   = false;

    // ================================================================
    //  AWAKE
    // ================================================================
    void Awake()
    {
        // Resolver cámara
        if (camaraOVR == null)
            camaraOVR = Camera.main?.transform;

        _cam = camaraOVR?.GetComponent<Camera>()
            ?? camaraOVR?.GetComponentInChildren<Camera>();

        // Detectar VR
        var xrDisplays = new List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(xrDisplays);
        foreach (var d in xrDisplays)
            if (d.running) { _isVR = true; break; }

        AsegurarEventSystem();
        ConstruirUI();

        _raycaster = canvasPrincipal.GetComponent<GraphicRaycaster>();
        _canvasRT  = canvasPrincipal.GetComponent<RectTransform>();

        CrearReticulo();
        IniciarPractica();
    }

    void Update() => ActualizarReticulo();

    // ================================================================
    //  RETICLE — construcción
    //  Tamaño: 14 px en espacio canvas (pequeño y no invasivo)
    // ================================================================
    void CrearReticulo()
    {
        var go = new GameObject("Reticulo");
        go.transform.SetParent(canvasPrincipal.transform, false);
        go.transform.SetAsLastSibling();

        _reticulo           = go.AddComponent<RectTransform>();
        _reticulo.sizeDelta = new Vector2(14, 14);   // ← tamaño reducido

        // No bloquear raycasts: el reticle nunca debe robar clics a los botones
        var cg = go.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        cg.interactable   = false;

        _retAnillo       = go.AddComponent<Image>();
        _retAnillo.color = C_RET_IDLE;

        // Punto interior de progreso (dwell)
        var fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(go.transform, false);
        var fillRT        = fillGO.AddComponent<RectTransform>();
        fillRT.anchorMin  = new Vector2(0.2f, 0.2f);
        fillRT.anchorMax  = new Vector2(0.8f, 0.8f);
        fillRT.offsetMin  = fillRT.offsetMax = Vector2.zero;
        _retFill          = fillGO.AddComponent<Image>();
        _retFill.color    = new Color(C_RET_FILL.r, C_RET_FILL.g, C_RET_FILL.b, 0f);

        go.SetActive(false);
    }

    // ================================================================
    //  RETICLE — lógica frame a frame
    // ================================================================
    void ActualizarReticulo()
    {
        if (_cam == null || canvasPrincipal == null) return;

        // 1. Rayo: forward de la cámara en VR, posición del mouse en PC
        Ray rayo = _isVR
            ? new Ray(camaraOVR.position, camaraOVR.forward)
            : _cam.ScreenPointToRay(Input.mousePosition);

        // 2. Intersectar con el plano del canvas
        var plano = new Plane(
            -canvasPrincipal.transform.forward,
             canvasPrincipal.transform.position);

        if (!plano.Raycast(rayo, out float dist))
        { OcultarReticulo(); return; }

        // 3. Posición en el canvas
        Vector3 hitMundo = rayo.GetPoint(dist);
        Vector2 screenPt = _cam.WorldToScreenPoint(hitMundo);

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRT, screenPt, _cam, out Vector2 localPt)
            || !_canvasRT.rect.Contains(localPt))
        { OcultarReticulo(); return; }

        _reticulo.gameObject.SetActive(true);
        _reticulo.anchoredPosition = localPt;

        // 4. ¿Qué botón hay bajo el puntero?
        var ped     = new PointerEventData(EventSystem.current) { position = screenPt };
        var results = new List<RaycastResult>();
        _raycaster.Raycast(ped, results);

        Button btnBajo = null;
        foreach (var r in results)
        {
            var b = r.gameObject.GetComponentInParent<Button>();
            if (b != null && b.interactable) { btnBajo = b; break; }
        }

        // 5. Reiniciar dwell si cambió el botón
        if (btnBajo != _btnHoveredPrev)
        {
            _dwellTimer    = 0f;
            _btnHoveredPrev = btnBajo;
        }
        _btnHovered = btnBajo;

        bool hayBoton = _btnHovered != null;
        _retAnillo.color = hayBoton ? C_RET_HOVER : C_RET_IDLE;

        if (hayBoton)
        {
            if (_isVR)
            {
                // VR: acumular dwell o detectar gatillo
                _dwellTimer += Time.deltaTime;
                float prog = Mathf.Clamp01(_dwellTimer / dwellTime);
                _retFill.color = new Color(C_RET_FILL.r, C_RET_FILL.g, C_RET_FILL.b, prog);
                _reticulo.localScale = Vector3.one * (1f + prog * 0.28f);

                if (_dwellTimer >= dwellTime || LeerGatilloXR())
                {
                    ResetearReticulo();
                    _btnHovered.onClick.Invoke();
                }
            }
            else
            {
                // PC: feedback visual + clic manual
                // (no dependemos del EventSystem sobre canvas World Space)
                _retFill.color = new Color(C_RET_FILL.r, C_RET_FILL.g, C_RET_FILL.b, 0.50f);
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

    // Gatillo XR: true solo en el FRAME de presión, no mientras se mantiene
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
        bool press  = ahora && !_triggerPrev;
        _triggerPrev = ahora;
        return press;
    }

    // ================================================================
    //  CONSTRUIR UI
    // ================================================================
    void ConstruirUI()
    {
        // ── Canvas World Space ──────────────────────────────────────
        var canvasGO = new GameObject("Canvas_Practica2");
        canvasPrincipal = canvasGO.AddComponent<Canvas>();
        canvasPrincipal.renderMode = RenderMode.WorldSpace;
        if (_cam != null) canvasPrincipal.worldCamera = _cam;
        canvasGO.AddComponent<GraphicRaycaster>();

        var cr = canvasGO.GetComponent<RectTransform>();
        cr.sizeDelta = new Vector2(1400, 860);
        canvasGO.transform.localScale = Vector3.one * (anchoMetros / 1400f);
        PosicionarCanvasFrente(canvasGO.transform);

        // ── Fondo ───────────────────────────────────────────────────
        var fondo = CrearPanel(canvasGO.transform, "Fondo", C_FONDO);
        EstirarCompleto(fondo.GetComponent<RectTransform>());
        AgregarContorno(fondo, C_BORDE, 3);

        // ── Barra título ────────────────────────────────────────────
        var barTit = CrearPanel(fondo.transform, "BarTit",
            new Color(0.02f, 0.05f, 0.12f, 1f));
        SetAnchors(barTit, 0f, 0.934f, 1f, 1f);
        AgregarContorno(barTit, C_BORDE, 1);

        var tit = CrearTMP(barTit.transform, "Titulo",
            "Practica 2  |  Relaciona el Elemento de Seguridad con su Funcion",
            18, C_TITULO);
        EstirarCompleto(tit.GetComponent<RectTransform>());
        tit.alignment = TextAlignmentOptions.Center;
        tit.fontStyle = FontStyles.Bold;

        // ── Instrucción ─────────────────────────────────────────────
        string instr = _isVR
            ? "Mira un ELEMENTO (izquierda) para seleccionarlo → luego mira su FUNCION correcta (derecha)"
            : "Clic en un ELEMENTO (izquierda) para seleccionarlo → luego clic en su FUNCION correcta (derecha)";
        var instrTMP = CrearTMP(fondo.transform, "Instruc", instr,
            11, new Color(0.70f, 0.86f, 1f));
        SetAnchors(instrTMP.gameObject, 0.01f, 0.894f, 0.99f, 0.934f);
        instrTMP.alignment = TextAlignmentOptions.Center;

        // ── Progreso ────────────────────────────────────────────────
        textoProgreso = CrearTMP(fondo.transform, "Progreso",
            "Pares realizados: 0 / 9", 13, new Color(0.70f, 0.88f, 1f));
        SetAnchors(textoProgreso.gameObject, 0.01f, 0.856f, 0.60f, 0.894f);

        // ── Encabezados de columnas ─────────────────────────────────
        var hdrIzq = CrearPanel(fondo.transform, "HdrIzq",
            new Color(0.05f, 0.12f, 0.26f, 1f));
        SetAnchors(hdrIzq, 0.01f, 0.818f, 0.49f, 0.856f);
        AgregarContorno(hdrIzq, C_BORDE, 1);
        var tHI = CrearTMP(hdrIzq.transform, "T", "Elemento de Seguridad", 13, C_TITULO);
        EstirarCompleto(tHI.GetComponent<RectTransform>());
        tHI.alignment = TextAlignmentOptions.Center;
        tHI.fontStyle = FontStyles.Bold;

        var hdrDer = CrearPanel(fondo.transform, "HdrDer",
            new Color(0.05f, 0.12f, 0.26f, 1f));
        SetAnchors(hdrDer, 0.51f, 0.818f, 0.99f, 0.856f);
        AgregarContorno(hdrDer, C_BORDE, 1);
        var tHD = CrearTMP(hdrDer.transform, "T", "Funcion / Descripcion", 13, C_TITULO);
        EstirarCompleto(tHD.GetComponent<RectTransform>());
        tHD.alignment = TextAlignmentOptions.Center;
        tHD.fontStyle = FontStyles.Bold;

        // ── Columna izquierda — Elementos (sin ScrollView, todo visible) ──
        var colIzq = CrearPanel(fondo.transform, "ColIzq",
            new Color(0.03f, 0.07f, 0.14f, 0.5f));
        SetAnchors(colIzq, 0.01f, 0.104f, 0.49f, 0.818f);
        ConfigurarLayoutDirecto(colIzq, spacing: 3f, padding: 4);
        contenedorIzq = colIzq.transform;

        // ── Columna derecha — Funciones (sin ScrollView, todo visible) ────
        var colDer = CrearPanel(fondo.transform, "ColDer",
            new Color(0.03f, 0.07f, 0.14f, 0.5f));
        SetAnchors(colDer, 0.51f, 0.104f, 0.99f, 0.818f);
        ConfigurarLayoutDirecto(colDer, spacing: 3f, padding: 4);
        contenedorDer = colDer.transform;

        // ── Barra de botones ────────────────────────────────────────
        var barBot = CrearPanel(fondo.transform, "BarBot",
            new Color(0.02f, 0.05f, 0.12f, 1f));
        SetAnchors(barBot, 0f, 0f, 1f, 0.104f);
        AgregarContorno(barBot, C_BORDE, 1);

        btnVerificar = CrearBoton(barBot.transform, "BtnVer",
            "Verificar respuestas", C_BTN_AZUL,
            new Vector2(0.22f, 0.12f), new Vector2(0.58f, 0.88f));
        btnVerificar.onClick.AddListener(Verificar);
        btnVerificar.gameObject.SetActive(false);

        CrearBoton(barBot.transform, "BtnRei", "Reiniciar", C_BTN_GRIS,
            new Vector2(0.60f, 0.12f), new Vector2(0.79f, 0.88f))
            .onClick.AddListener(Reintentar);

        CrearBoton(barBot.transform, "BtnSal", "Salir", C_BTN_ROJO,
            new Vector2(0.81f, 0.12f), new Vector2(0.99f, 0.88f))
            .onClick.AddListener(SalirAlSelector);

        // ── Panel de resultados ─────────────────────────────────────
        panelResultados = CrearPanel(fondo.transform, "PanRes",
            new Color(0.02f, 0.05f, 0.12f, 0.97f));
        SetAnchors(panelResultados, 0.05f, 0.05f, 0.95f, 0.95f);
        AgregarContorno(panelResultados, C_TITULO, 3);

        var titRes = CrearTMP(panelResultados.transform, "TitRes",
            "Resultados  —  Seguridad en el Laboratorio", 20, C_TITULO);
        SetAnchors(titRes.gameObject, 0f, 0.87f, 1f, 1f);
        titRes.alignment = TextAlignmentOptions.Center;
        titRes.fontStyle = FontStyles.Bold;

        var scrRes = CrearScrollView(panelResultados.transform, "ScrRes",
            new Vector2(0f, 0.17f), new Vector2(1f, 0.86f));
        var contRes = scrRes.transform.Find("Viewport/Content");
        ConfigurarLayout(contRes.gameObject, 2, 8);

        textoDetalle = CrearTMP(contRes, "Detalle", "", 12, Color.white);
        textoDetalle.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 1000);
        textoDetalle.alignment = TextAlignmentOptions.TopLeft;
        textoDetalle.enableWordWrapping = true;

        textoPuntaje = CrearTMP(panelResultados.transform, "Puntaje", "", 19, Color.white);
        SetAnchors(textoPuntaje.gameObject, 0.04f, 0.08f, 0.96f, 0.17f);
        textoPuntaje.alignment = TextAlignmentOptions.Center;
        textoPuntaje.fontStyle = FontStyles.Bold;

        CrearBoton(panelResultados.transform, "BtnRei2", "Reintentar", C_BTN_AZUL,
            new Vector2(0.06f, 0.01f), new Vector2(0.44f, 0.08f))
            .onClick.AddListener(Reintentar);

        CrearBoton(panelResultados.transform, "BtnSal2", "Salir", C_BTN_ROJO,
            new Vector2(0.56f, 0.01f), new Vector2(0.94f, 0.08f))
            .onClick.AddListener(SalirAlSelector);

        panelResultados.SetActive(false);
    }

    // ================================================================
    //  INICIAR / REINICIAR
    // ================================================================
    void IniciarPractica()
    {
        // Destruir cartas anteriores
        foreach (var c in cartasIzq) if (c.go) Destroy(c.go);
        foreach (var c in cartasDer) if (c.go) Destroy(c.go);
        cartasIzq.Clear();
        cartasDer.Clear();
        pares.Clear();
        selIzq = null;

        panelResultados.SetActive(false);
        btnVerificar.gameObject.SetActive(false);
        ResetearReticulo();

        // Indices barajados de forma independiente para cada columna
        var idxIzq = new List<int>();
        var idxDer = new List<int>();
        for (int i = 0; i < DATOS.Length; i++) { idxIzq.Add(i); idxDer.Add(i); }
        Barajar(idxIzq);
        Barajar(idxDer);

        // ── Cartas izquierda (elemento / imagen) ─────────────────
        foreach (int idx in idxIzq)
        {
            var e  = DATOS[idx];
            var go = CrearPanel(contenedorIzq, $"IZQ_{idx}", e.colorTarjeta);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, ALTO_CARTA);
            AgregarContorno(go, new Color(1f, 1f, 1f, 0.18f), 1);

            // Código (simula el ícono de la imagen) — lado izquierdo de la tarjeta
            var tCod = CrearTMP(go.transform, "Cod", e.codigo, 21, Color.white);
            var rtC  = tCod.GetComponent<RectTransform>();
            rtC.anchorMin = Vector2.zero; rtC.anchorMax = new Vector2(0.20f, 1f);
            rtC.offsetMin = rtC.offsetMax = Vector2.zero;
            tCod.alignment = TextAlignmentOptions.Center;
            tCod.fontStyle = FontStyles.Bold;

            // Nombre completo del elemento
            var tNom = CrearTMP(go.transform, "Nom", e.nombre, 12, Color.white);
            var rtN  = tNom.GetComponent<RectTransform>();
            rtN.anchorMin = new Vector2(0.21f, 0f); rtN.anchorMax = Vector2.one;
            rtN.offsetMin = rtN.offsetMax = Vector2.zero;
            tNom.alignment = TextAlignmentOptions.MidlineLeft;
            tNom.fontStyle = FontStyles.Bold;
            tNom.enableWordWrapping = true;
            tNom.margin = new Vector4(4f, 2f, 4f, 2f);

            var btn   = go.AddComponent<Button>();
            var carta = new CartaIzq
                { indice = idx, go = go, imgFondo = go.GetComponent<Image>(), colorBase = e.colorTarjeta };
            cartasIzq.Add(carta);

            var cap = carta;   // captura para el closure
            btn.onClick.AddListener(() => ClickIzq(cap));
        }

        // ── Cartas derecha (función / descripción) ────────────────
        foreach (int idx in idxDer)
        {
            var e  = DATOS[idx];
            var go = CrearPanel(contenedorDer, $"DER_{idx}", C_FUNC_BASE);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, ALTO_CARTA);
            AgregarContorno(go, new Color(0.25f, 0.50f, 0.80f, 0.28f), 1);

            var tFun = CrearTMP(go.transform, "Fun", e.funcion, 11,
                new Color(0.84f, 0.92f, 1f));
            var rtF  = tFun.GetComponent<RectTransform>();
            rtF.anchorMin = Vector2.zero; rtF.anchorMax = Vector2.one;
            rtF.offsetMin = rtF.offsetMax = Vector2.zero;
            tFun.alignment = TextAlignmentOptions.MidlineLeft;
            tFun.enableWordWrapping = true;
            tFun.margin = new Vector4(8f, 2f, 8f, 2f);

            var btn   = go.AddComponent<Button>();
            var carta = new CartaDer
                { indice = idx, go = go, imgFondo = go.GetComponent<Image>() };
            cartasDer.Add(carta);

            var cap = carta;
            btn.onClick.AddListener(() => ClickDer(cap));
        }

        ActualizarProgreso();
    }

    // ================================================================
    //  LÓGICA DE MATCHING
    // ================================================================

    // Clic en tarjeta izquierda (elemento)
    void ClickIzq(CartaIzq carta)
    {
        // Si la carta ya tenía un par → quitarlo primero
        if (pares.ContainsKey(carta))
        {
            CartaDer viejaDer = pares[carta];
            pares.Remove(carta);
            RefrescarColorDer(viejaDer, emparejada: false);
        }

        if (selIzq == carta)
        {
            // Segunda pulsación sobre la misma → deseleccionar
            selIzq = null;
            RefrescarColorIzq(carta, seleccionada: false, emparejada: false);
        }
        else
        {
            // Deseleccionar la anterior si no estaba emparejada
            if (selIzq != null)
                RefrescarColorIzq(selIzq, seleccionada: false,
                    emparejada: pares.ContainsKey(selIzq));

            selIzq = carta;
            carta.imgFondo.color = C_SELECCION;
        }

        ActualizarProgreso();
    }

    // Clic en tarjeta derecha (función)
    void ClickDer(CartaDer carta)
    {
        if (selIzq == null) return;   // nada seleccionado a la izquierda

        // Si esta función ya estaba emparejada con OTRA carta izquierda → quitarla
        CartaIzq anteriorIzq = null;
        foreach (var kv in pares)
            if (kv.Value == carta) { anteriorIzq = kv.Key; break; }

        if (anteriorIzq != null)
        {
            pares.Remove(anteriorIzq);
            RefrescarColorIzq(anteriorIzq, seleccionada: false, emparejada: false);
        }

        // Si la carta seleccionada ya tenía un par diferente → quitarlo
        if (pares.ContainsKey(selIzq))
        {
            RefrescarColorDer(pares[selIzq], emparejada: false);
            pares.Remove(selIzq);
        }

        // Crear el par
        pares[selIzq] = carta;
        RefrescarColorIzq(selIzq, seleccionada: false, emparejada: true);
        RefrescarColorDer(carta, emparejada: true);
        selIzq = null;

        ActualizarProgreso();

        // Todos emparejados → mostrar botón verificar
        if (pares.Count == DATOS.Length)
            btnVerificar.gameObject.SetActive(true);
    }

    void RefrescarColorIzq(CartaIzq c, bool seleccionada, bool emparejada)
    {
        if (seleccionada)      c.imgFondo.color = C_SELECCION;
        else if (emparejada)   c.imgFondo.color = C_EMPAREJADO;
        else                   c.imgFondo.color = c.colorBase;
    }

    void RefrescarColorDer(CartaDer c, bool emparejada)
    {
        c.imgFondo.color = emparejada ? C_EMPAREJADO : C_FUNC_BASE;
    }

    // ================================================================
    //  VERIFICAR
    // ================================================================
    void Verificar()
    {
        int aciertos = 0;
        var sb = new System.Text.StringBuilder();

        foreach (var kv in pares)
        {
            CartaIzq izq = kv.Key;
            CartaDer der = kv.Value;
            bool ok      = izq.indice == der.indice;
            if (ok) aciertos++;

            // Color de resultado en ambas tarjetas
            izq.imgFondo.color = ok ? C_CORRECTO : C_ERROR;
            der.imgFondo.color = ok ? C_CORRECTO : C_ERROR;

            if (ok)
            {
                sb.AppendLine(
                    $"<color=#44FF88>✓  {DATOS[izq.indice].nombre}</color>\n");
            }
            else
            {
                sb.AppendLine(
                    $"<color=#FF5566>✗  {DATOS[izq.indice].nombre}</color>\n" +
                    $"   Asociaste la funcion de: <color=#FF9966>{DATOS[der.indice].nombre}</color>\n" +
                    $"   <color=#FFDD55>Correcto: {DATOS[izq.indice].funcion}</color>\n");
            }
        }

        float pct = (float)aciertos / DATOS.Length * 100f;
        textoDetalle.text = sb.ToString();
        textoPuntaje.text = pct >= 70f
            ? $"<color=#44FF88>Aprobado!   {aciertos} / {DATOS.Length}   ({pct:F0}%)</color>"
            : $"<color=#FF5566>No aprobado   {aciertos} / {DATOS.Length}   ({pct:F0}%)   Intenta de nuevo</color>";

        panelResultados.SetActive(true);
        btnVerificar.gameObject.SetActive(false);
    }

    void Reintentar()
    {
        panelResultados.SetActive(false);
        PosicionarCanvasFrente(canvasPrincipal.transform);
        IniciarPractica();
    }

    // FIX: restaurar cursor ANTES de cargar otra escena para que
    // el menu selector muestre el puntero correctamente.
    void SalirAlSelector()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        if (Application.CanStreamedLevelBeLoaded(escenaSelectorPracticas))
            SceneManager.LoadScene(escenaSelectorPracticas);
        else
            Debug.LogWarning(
                $"[Practica2Auto] La escena '{escenaSelectorPracticas}' no esta en Build Settings.\n" +
                "Ve a File > Build Settings y agrega la escena a la lista.");
    }

    void ActualizarProgreso()
    {
        if (textoProgreso != null)
            textoProgreso.text = $"Pares realizados: {pares.Count} / {DATOS.Length}";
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
    //  HELPERS UI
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
            Mathf.Min(color.r + 0.18f, 1f),
            Mathf.Min(color.g + 0.18f, 1f),
            Mathf.Min(color.b + 0.18f, 1f));
        cb.pressedColor = new Color(
            Mathf.Max(color.r - 0.12f, 0f),
            Mathf.Max(color.g - 0.12f, 0f),
            Mathf.Max(color.b - 0.12f, 0f));
        btn.colors = cb;
        var tmp = CrearTMP(go.transform, "Lbl", label, 14, Color.white);
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        EstirarCompleto(tmp.GetComponent<RectTransform>());
        return btn;
    }

    GameObject CrearScrollView(Transform padre, string nombre, Vector2 aMin, Vector2 aMax)
    {
        var sv   = new GameObject(nombre);
        sv.transform.SetParent(padre, false);
        sv.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
        var sr   = sv.AddComponent<ScrollRect>();
        var rtSV = sv.GetComponent<RectTransform>();
        rtSV.anchorMin = aMin; rtSV.anchorMax = aMax;
        rtSV.offsetMin = rtSV.offsetMax = Vector2.zero;

        var vp = new GameObject("Viewport");
        vp.transform.SetParent(sv.transform, false);
        vp.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
        vp.AddComponent<Mask>().showMaskGraphic = false;
        EstirarCompleto(vp.GetComponent<RectTransform>());

        var ct  = new GameObject("Content");
        ct.transform.SetParent(vp.transform, false);
        var rtC = ct.AddComponent<RectTransform>();
        rtC.anchorMin = new Vector2(0f, 1f);
        rtC.anchorMax = new Vector2(1f, 1f);
        rtC.pivot     = new Vector2(0.5f, 1f);
        rtC.offsetMin = rtC.offsetMax = Vector2.zero;

        sr.viewport          = vp.GetComponent<RectTransform>();
        sr.content           = rtC;
        sr.horizontal        = false;
        sr.vertical          = true;
        sr.scrollSensitivity = 25f;
        sr.movementType      = ScrollRect.MovementType.Clamped;
        return sv;
    }

    // Layout para paneles directos (sin ScrollView): VerticalLayoutGroup
    // que reparte las cartas de arriba hacia abajo dentro del contenedor.
    void ConfigurarLayoutDirecto(GameObject go, float spacing, int padding)
    {
        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.spacing              = spacing;
        vlg.padding              = new RectOffset(padding, padding, padding, padding);
        vlg.childControlWidth    = true;
        vlg.childControlHeight   = false;   // respetamos el sizeDelta.y de cada carta
        vlg.childForceExpandWidth  = true;
        vlg.childForceExpandHeight = false;
        vlg.childAlignment       = TextAnchor.UpperCenter;
    }

    void ConfigurarLayout(GameObject go, float spacing, float padding)
    {
        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.spacing              = spacing;
        vlg.padding              = new RectOffset(
            (int)padding, (int)padding, (int)padding, (int)padding);
        vlg.childControlWidth    = true;
        vlg.childControlHeight   = false;
        vlg.childForceExpandWidth  = true;
        vlg.childForceExpandHeight = false;
        var csf = go.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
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

    void Barajar(List<int> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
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
