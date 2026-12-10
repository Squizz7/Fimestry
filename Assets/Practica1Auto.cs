using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;

public class Practica1Auto : MonoBehaviour
{
    [Header("Camara (arrastra el Main Camera aqui)")]
    public Transform camaraOVR;

    [Header("Posicion del panel flotante")]
    public float distanciaAlFrente = 3.0f;
    public float alturaPanel       = 0.2f;

    [Header("Tamano del canvas en metros")]
    public float anchoMetros = 3.6f;
    public float altoMetros  = 2.2f;

    [Header("Configuracion")]
    public string escenaSelectorPracticas = "MisPracticas";

    // ── Secciones ─────────────────────────────────────────────────
    static readonly string[] CORRECTAS = {
        "Portada",
        "Resumen",
        "Introduccion",
        "Objetivo",
        "Hipotesis",
        "Materiales y Metodos",
        "Resultados",
        "Discusion",
        "Conclusion",
        "Referencias"
    };

    // Definicion breve de cada seccion (aparece al hacer clic)
    static readonly Dictionary<string, string> DEFINICIONES = new Dictionary<string, string>()
    {
        { "Portada",               "Titulo del experimento, nombre del alumno, fecha y datos de identificacion del reporte." },
        { "Resumen",               "Breve descripcion del experimento: que se hizo, como y cuales fueron los resultados principales." },
        { "Introduccion",          "Contexto teorico del tema. Explica los conceptos y antecedentes necesarios para entender la practica." },
        { "Objetivo",              "Enunciado claro de lo que se pretende lograr o demostrar con el experimento." },
        { "Hipotesis",             "Suposicion previa al experimento: que se espera que ocurra y por que." },
        { "Materiales y Metodos",  "Lista de materiales utilizados y descripcion paso a paso del procedimiento experimental." },
        { "Resultados",            "Datos obtenidos durante el experimento: tablas, graficas, observaciones." },
        { "Discusion",             "Analisis e interpretacion de los resultados. Se comparan con la hipotesis y con teoria." },
        { "Conclusion",            "Responde si el objetivo se cumplio y que se aprendio del experimento." },
        { "Referencias",           "Fuentes bibliograficas consultadas, en formato APA u otro estandar." }
    };

    // ── Colores verdes translucidos ───────────────────────────────
    static readonly Color C_FONDO       = new Color(0.03f, 0.10f, 0.06f, 0.93f);
    static readonly Color C_PANEL       = new Color(0.05f, 0.16f, 0.09f, 0.88f);
    static readonly Color C_TARJETA     = new Color(0.08f, 0.38f, 0.20f, 0.82f);
    static readonly Color C_TARJETA_HOV = new Color(0.10f, 0.50f, 0.26f, 0.90f);
    static readonly Color C_TARJETA_SEL = new Color(0.80f, 0.55f, 0.05f, 0.95f);
    static readonly Color C_SLOT_VACIO  = new Color(0.05f, 0.18f, 0.10f, 0.80f);
    static readonly Color C_SLOT_LLENO  = new Color(0.10f, 0.38f, 0.22f, 0.88f);
    static readonly Color C_CORRECTO    = new Color(0.06f, 0.65f, 0.30f, 1.00f);
    static readonly Color C_ERROR       = new Color(0.75f, 0.12f, 0.18f, 1.00f);
    static readonly Color C_BTN_VER     = new Color(0.08f, 0.52f, 0.25f, 1.00f);
    static readonly Color C_BTN_ROJO    = new Color(0.68f, 0.12f, 0.12f, 1.00f);
    static readonly Color C_BTN_GRIS    = new Color(0.18f, 0.30f, 0.22f, 1.00f);
    static readonly Color C_TITULO      = new Color(0.55f, 1.00f, 0.68f, 1.00f);
    static readonly Color C_BORDE       = new Color(0.18f, 0.78f, 0.42f, 0.50f);
    static readonly Color C_DEF_FONDO   = new Color(0.02f, 0.08f, 0.04f, 0.97f);

    // ── Estado ───────────────────────────────────────────────────
    List<TarjetaInfo> tarjetas     = new List<TarjetaInfo>();
    List<SlotInfo>    slots        = new List<SlotInfo>();
    TarjetaInfo       seleccionada = null;

    // ── UI refs ───────────────────────────────────────────────────
    Transform        contenedorTarjetas;
    Transform        contenedorSlots;
    TextMeshProUGUI  textoProgreso;
    Button           btnVerificar;
    GameObject       panelResultados;
    TextMeshProUGUI  textoDetalle;
    TextMeshProUGUI  textoPuntaje;
    Canvas           canvasPrincipal;

    // Tooltip de definicion
    GameObject       panelDefinicion;
    TextMeshProUGUI  textoDefTitulo;
    TextMeshProUGUI  textoDefCuerpo;

    class TarjetaInfo
    {
        public string  nombre;
        public GameObject go;
        public Image   imagen;
        public bool    usada;
    }
    class SlotInfo
    {
        public int    numero;
        public GameObject go;
        public Image  imagen;
        public TextMeshProUGUI textoContenido;
        public TarjetaInfo tarjetaAsignada;
    }

    // ================================================================
    void Awake()
    {
        if (camaraOVR == null)
        {
            Camera cam = Camera.main;
            if (cam != null) camaraOVR = cam.transform;
        }
        AsegurarEventSystem();
        ConstruirUI();
        IniciarPractica();
    }

    // ================================================================
    //  CONSTRUIR UI
    // ================================================================
    void ConstruirUI()
    {
        // ── Canvas World Space ───────────────────────────────────────
        GameObject canvasGO = new GameObject("Canvas_Practica1");
        canvasPrincipal = canvasGO.AddComponent<Canvas>();
        canvasPrincipal.renderMode = RenderMode.WorldSpace;

        if (camaraOVR != null)
        {
            Camera cam = camaraOVR.GetComponent<Camera>();
            if (cam == null) cam = camaraOVR.GetComponentInChildren<Camera>();
            if (cam != null) canvasPrincipal.worldCamera = cam;
        }
        canvasGO.AddComponent<GraphicRaycaster>();

        // Tamano en unidades logicas (1200 x 750)
        // Escala: anchoMetros / 1200 para que el panel mida anchoMetros metros
        RectTransform cr = canvasGO.GetComponent<RectTransform>();
        cr.sizeDelta = new Vector2(1200, 750);
        float escala = anchoMetros / 1200f;
        canvasGO.transform.localScale = Vector3.one * escala;

        PosicionarCanvasFrente(canvasGO.transform);

        // ── Fondo con bordes redondeados (panel principal) ───────────
        GameObject fondo = CrearPanel(canvasGO.transform, "Fondo", C_FONDO);
        EstirarCompleto(fondo.GetComponent<RectTransform>());
        AgregarContorno(fondo, C_BORDE, 4);

        // ── Barra titulo ─────────────────────────────────────────────
        GameObject barTit = CrearPanel(fondo.transform, "BarTitulo",
            new Color(0.02f, 0.08f, 0.04f, 0.98f));
        SetAnchors(barTit, 0, 0.915f, 1, 1);
        AgregarContorno(barTit, C_BORDE, 1);

        var tit = CrearTMP(barTit.transform, "Titulo",
            "Practica 1  -  Identifica las partes de un reporte cientifico",
            21, C_TITULO);
        EstirarCompleto(tit.GetComponent<RectTransform>());
        tit.alignment = TextAlignmentOptions.Center;
        tit.fontStyle = FontStyles.Bold;

        // ── Instruccion ──────────────────────────────────────────────
        var instruc = CrearTMP(fondo.transform, "Instruccion",
            "1) Haz clic en una seccion para ver su definicion y seleccionarla   " +
            "2) Haz clic en el slot donde quieres colocarla   " +
            "3) Usa X para quitar una seccion del slot",
            11, new Color(0.70f, 0.90f, 0.76f, 0.90f));
        SetAnchors(instruc.gameObject, 0.01f, 0.865f, 0.99f, 0.915f);
        instruc.alignment = TextAlignmentOptions.Center;

        // ── Progreso ─────────────────────────────────────────────────
        textoProgreso = CrearTMP(fondo.transform, "Progreso",
            "Secciones colocadas: 0 / 10", 13, new Color(0.70f, 1f, 0.78f));
        SetAnchors(textoProgreso.gameObject, 0.01f, 0.825f, 0.50f, 0.865f);

        // ── Separador horizontal ─────────────────────────────────────
        var sep = CrearPanel(fondo.transform, "Sep", C_BORDE);
        SetAnchors(sep, 0.48f, 0.11f, 0.522f, 0.825f);

        // ── Panel izquierdo — Secciones ──────────────────────────────
        GameObject panelIzq = CrearPanel(fondo.transform, "PanelIzq", C_PANEL);
        SetAnchors(panelIzq, 0.01f, 0.11f, 0.475f, 0.825f);
        AgregarContorno(panelIzq, C_BORDE, 1);

        var titIzq = CrearTMP(panelIzq.transform, "TitIzq",
            "Secciones disponibles", 15, C_TITULO);
        SetAnchors(titIzq.gameObject, 0, 0.91f, 1, 1);
        titIzq.alignment = TextAlignmentOptions.Center;
        titIzq.fontStyle = FontStyles.Bold;

        var scrollIzq = CrearScrollView(panelIzq.transform, "ScrollIzq",
            new Vector2(0, 0), new Vector2(1, 0.90f));
        contenedorTarjetas = scrollIzq.transform.Find("Viewport/Content");
        ConfigurarLayout(contenedorTarjetas.gameObject, 5, 5);

        // ── Panel derecho — Reporte ───────────────────────────────────
        GameObject panelDer = CrearPanel(fondo.transform, "PanelDer", C_PANEL);
        SetAnchors(panelDer, 0.525f, 0.11f, 0.99f, 0.825f);
        AgregarContorno(panelDer, C_BORDE, 1);

        var titDer = CrearTMP(panelDer.transform, "TitDer",
            "Tu Reporte", 15, C_TITULO);
        SetAnchors(titDer.gameObject, 0, 0.91f, 1, 1);
        titDer.alignment = TextAlignmentOptions.Center;
        titDer.fontStyle = FontStyles.Bold;

        var scrollDer = CrearScrollView(panelDer.transform, "ScrollDer",
            new Vector2(0, 0), new Vector2(1, 0.90f));
        contenedorSlots = scrollDer.transform.Find("Viewport/Content");
        ConfigurarLayout(contenedorSlots.gameObject, 4, 5);

        // ── Barra botones ────────────────────────────────────────────
        GameObject barBot = CrearPanel(fondo.transform, "BarBot",
            new Color(0.02f, 0.08f, 0.04f, 0.98f));
        SetAnchors(barBot, 0, 0, 1, 0.11f);
        AgregarContorno(barBot, C_BORDE, 1);

        btnVerificar = CrearBoton(barBot.transform, "BtnVerificar",
            "Verificar respuestas", C_BTN_VER,
            new Vector2(0.28f, 0.15f), new Vector2(0.60f, 0.85f));
        btnVerificar.onClick.AddListener(Verificar);
        btnVerificar.gameObject.SetActive(false);

        CrearBoton(barBot.transform, "BtnReiniciar", "Reiniciar", C_BTN_GRIS,
            new Vector2(0.62f, 0.15f), new Vector2(0.80f, 0.85f))
            .onClick.AddListener(Reintentar);

        CrearBoton(barBot.transform, "BtnSalir", "Salir", C_BTN_ROJO,
            new Vector2(0.82f, 0.15f), new Vector2(0.99f, 0.85f))
            .onClick.AddListener(SalirAlSelector);

        // ── Panel definicion (tooltip flotante) ──────────────────────
        panelDefinicion = CrearPanel(fondo.transform, "PanelDefinicion", C_DEF_FONDO);
        SetAnchors(panelDefinicion, 0.05f, 0.30f, 0.95f, 0.62f);
        AgregarContorno(panelDefinicion, C_TITULO, 2);

        textoDefTitulo = CrearTMP(panelDefinicion.transform, "DefTitulo", "", 16, C_TITULO);
        SetAnchors(textoDefTitulo.gameObject, 0.02f, 0.60f, 0.98f, 0.95f);
        textoDefTitulo.fontStyle = FontStyles.Bold;
        textoDefTitulo.alignment = TextAlignmentOptions.MidlineLeft;

        textoDefCuerpo = CrearTMP(panelDefinicion.transform, "DefCuerpo", "", 13,
            new Color(0.85f, 0.95f, 0.88f));
        SetAnchors(textoDefCuerpo.gameObject, 0.02f, 0.05f, 0.98f, 0.60f);
        textoDefCuerpo.alignment = TextAlignmentOptions.TopLeft;
        textoDefCuerpo.enableWordWrapping = true;

        // Boton cerrar tooltip
        CrearBoton(panelDefinicion.transform, "BtnCerrarDef", "X",
            new Color(0.5f, 0.15f, 0.15f, 0.9f),
            new Vector2(0.92f, 0.70f), new Vector2(0.99f, 0.98f))
            .onClick.AddListener(() => panelDefinicion.SetActive(false));

        panelDefinicion.SetActive(false);

        // ── Panel resultados ─────────────────────────────────────────
        panelResultados = CrearPanel(fondo.transform, "PanelResultados",
            new Color(0.02f, 0.08f, 0.04f, 0.97f));
        SetAnchors(panelResultados, 0.06f, 0.06f, 0.94f, 0.94f);
        AgregarContorno(panelResultados, C_TITULO, 3);

        var titRes = CrearTMP(panelResultados.transform, "TitRes",
            "Resultado de tu practica", 20, C_TITULO);
        SetAnchors(titRes.gameObject, 0, 0.88f, 1, 1);
        titRes.alignment = TextAlignmentOptions.Center;
        titRes.fontStyle = FontStyles.Bold;

        var scrollRes = CrearScrollView(panelResultados.transform, "ScrollRes",
            new Vector2(0, 0.20f), new Vector2(1, 0.87f));
        var contRes = scrollRes.transform.Find("Viewport/Content");
        ConfigurarLayout(contRes.gameObject, 3, 8);

        textoDetalle = CrearTMP(contRes, "TextoDetalle", "", 13, Color.white);
        textoDetalle.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 800);
        textoDetalle.alignment = TextAlignmentOptions.TopLeft;
        textoDetalle.enableWordWrapping = true;

        textoPuntaje = CrearTMP(panelResultados.transform, "TextoPuntaje", "", 18, Color.white);
        SetAnchors(textoPuntaje.gameObject, 0.05f, 0.11f, 0.95f, 0.20f);
        textoPuntaje.alignment = TextAlignmentOptions.Center;
        textoPuntaje.fontStyle = FontStyles.Bold;

        CrearBoton(panelResultados.transform, "BtnReintentar",
            "Reintentar", C_BTN_VER,
            new Vector2(0.08f, 0.02f), new Vector2(0.44f, 0.11f))
            .onClick.AddListener(Reintentar);

        CrearBoton(panelResultados.transform, "BtnSalirRes",
            "Salir", C_BTN_ROJO,
            new Vector2(0.56f, 0.02f), new Vector2(0.92f, 0.11f))
            .onClick.AddListener(SalirAlSelector);

        panelResultados.SetActive(false);
    }

    // ================================================================
    //  POSICIONAR FLOTANTE
    // ================================================================
    void PosicionarCanvasFrente(Transform canvasTr)
    {
        if (camaraOVR == null) return;
        Vector3 forward = camaraOVR.forward;
        forward.y = 0;
        if (forward == Vector3.zero) forward = Vector3.forward;
        forward.Normalize();
        canvasTr.position = camaraOVR.position
                          + forward * distanciaAlFrente
                          + Vector3.up * alturaPanel;
        canvasTr.rotation = Quaternion.LookRotation(forward);
    }

    // ================================================================
    //  INICIAR / REINICIAR
    // ================================================================
    void IniciarPractica()
    {
        foreach (var t in tarjetas) if (t.go) Destroy(t.go);
        foreach (var s in slots)    if (s.go) Destroy(s.go);
        tarjetas.Clear(); slots.Clear(); seleccionada = null;
        panelDefinicion.SetActive(false);

        List<string> pool = new List<string>(CORRECTAS);
        Barajar(pool);

        // Tarjetas
        foreach (string nombre in pool)
        {
            GameObject go = CrearPanel(contenedorTarjetas, nombre, C_TARJETA);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 48);
            AgregarContorno(go, new Color(0.2f, 0.7f, 0.4f, 0.4f), 1);

            var tmp = CrearTMP(go.transform, "Txt", nombre, 14, Color.white);
            var rtTxt = tmp.GetComponent<RectTransform>();
            rtTxt.anchorMin = new Vector2(0, 0); rtTxt.anchorMax = new Vector2(0.85f, 1);
            rtTxt.offsetMin = rtTxt.offsetMax = Vector2.zero;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.margin = new Vector4(10, 0, 4, 0);

            // Icono info
            var tInfo = CrearTMP(go.transform, "Info", "?", 13,
                new Color(0.6f, 1f, 0.72f, 0.8f));
            var rtInfo = tInfo.GetComponent<RectTransform>();
            rtInfo.anchorMin = new Vector2(0.86f, 0.1f);
            rtInfo.anchorMax = new Vector2(1f, 0.9f);
            rtInfo.offsetMin = rtInfo.offsetMax = Vector2.zero;
            tInfo.alignment = TextAlignmentOptions.Center;
            tInfo.fontStyle = FontStyles.Bold;

            Button btn = go.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor      = Color.white;
            cb.highlightedColor = new Color(1.3f, 1.3f, 1.3f);
            cb.pressedColor     = new Color(0.8f, 0.8f, 0.8f);
            btn.colors = cb;

            TarjetaInfo info = new TarjetaInfo
            { nombre = nombre, go = go, imagen = go.GetComponent<Image>(), usada = false };
            tarjetas.Add(info);

            TarjetaInfo cap = info;
            btn.onClick.AddListener(() => AlHacerClicTarjeta(cap));
        }

        // Slots
        for (int i = 0; i < CORRECTAS.Length; i++)
        {
            int num = i + 1;
            GameObject go = CrearPanel(contenedorSlots, $"Slot{num}", C_SLOT_VACIO);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 48);
            AgregarContorno(go, new Color(0.2f, 0.5f, 0.3f, 0.35f), 1);

            var tNum = CrearTMP(go.transform, "Num", $"{num}.", 14,
                new Color(0.55f, 0.90f, 0.65f));
            var rtN = tNum.GetComponent<RectTransform>();
            rtN.anchorMin = new Vector2(0, 0); rtN.anchorMax = new Vector2(0.10f, 1);
            rtN.offsetMin = rtN.offsetMax = Vector2.zero;
            tNum.alignment = TextAlignmentOptions.Center;
            tNum.fontStyle = FontStyles.Bold;

            var tCont = CrearTMP(go.transform, "Cont",
                "- toca aqui -", 12, new Color(0.40f, 0.60f, 0.48f));
            var rtC = tCont.GetComponent<RectTransform>();
            rtC.anchorMin = new Vector2(0.11f, 0); rtC.anchorMax = new Vector2(0.86f, 1);
            rtC.offsetMin = rtC.offsetMax = Vector2.zero;
            tCont.alignment = TextAlignmentOptions.MidlineLeft;

            // Boton X
            GameObject goX = new GameObject("BtnX");
            goX.transform.SetParent(go.transform, false);
            goX.AddComponent<Image>().color = new Color(0.70f, 0.18f, 0.18f, 0.85f);
            var rtX = goX.GetComponent<RectTransform>();
            rtX.anchorMin = new Vector2(0.87f, 0.10f);
            rtX.anchorMax = new Vector2(1.00f, 0.90f);
            rtX.offsetMin = rtX.offsetMax = Vector2.zero;
            var tX = CrearTMP(goX.transform, "X", "X", 12, Color.white);
            EstirarCompleto(tX.GetComponent<RectTransform>());
            tX.alignment = TextAlignmentOptions.Center;
            tX.fontStyle = FontStyles.Bold;
            goX.AddComponent<Button>();
            goX.SetActive(false);

            Button btnSlot = go.AddComponent<Button>();
            ColorBlock cbs = btnSlot.colors;
            cbs.highlightedColor = new Color(0.15f, 0.55f, 0.30f, 1f);
            btnSlot.colors = cbs;

            SlotInfo slot = new SlotInfo
            {
                numero = num, go = go,
                imagen = go.GetComponent<Image>(),
                textoContenido = tCont,
                tarjetaAsignada = null
            };
            slots.Add(slot);

            SlotInfo capSlot = slot;
            btnSlot.onClick.AddListener(() => ColocarEnSlot(capSlot));
            goX.GetComponent<Button>().onClick.AddListener(() => QuitarDeSlot(capSlot));
        }

        ActualizarProgreso();
        panelResultados.SetActive(false);
        btnVerificar.gameObject.SetActive(false);
    }

    // ================================================================
    //  CLIC EN TARJETA: mostrar definicion + seleccionar
    // ================================================================
    void AlHacerClicTarjeta(TarjetaInfo t)
    {
        if (t.usada) return;

        // Mostrar definicion
        if (DEFINICIONES.TryGetValue(t.nombre, out string def))
        {
            textoDefTitulo.text = t.nombre;
            textoDefCuerpo.text = def;
            panelDefinicion.SetActive(true);
        }

        // Seleccionar / deseleccionar
        if (seleccionada != null && !seleccionada.usada)
            seleccionada.imagen.color = C_TARJETA;

        if (seleccionada == t)
        {
            seleccionada = null;
            return;
        }
        seleccionada = t;
        t.imagen.color = C_TARJETA_SEL;
    }

    // ================================================================
    //  COLOCAR EN SLOT
    // ================================================================
    void ColocarEnSlot(SlotInfo slot)
    {
        if (seleccionada == null) return;
        panelDefinicion.SetActive(false);

        if (slot.tarjetaAsignada != null) LiberarTarjeta(slot);

        slot.tarjetaAsignada = seleccionada;
        seleccionada.usada = true;
        seleccionada.go.SetActive(false);
        slot.imagen.color = C_SLOT_LLENO;
        slot.textoContenido.text = seleccionada.nombre;
        slot.textoContenido.color = new Color(0.85f, 1f, 0.90f);
        slot.go.transform.Find("BtnX")?.gameObject.SetActive(true);
        seleccionada = null;

        ActualizarProgreso();
        bool todos = true;
        foreach (var s in slots) if (s.tarjetaAsignada == null) { todos = false; break; }
        btnVerificar.gameObject.SetActive(todos);
    }

    void QuitarDeSlot(SlotInfo slot)
    {
        if (slot.tarjetaAsignada == null) return;
        LiberarTarjeta(slot);
        btnVerificar.gameObject.SetActive(false);
        ActualizarProgreso();
    }

    void LiberarTarjeta(SlotInfo slot)
    {
        var t = slot.tarjetaAsignada;
        t.usada = false; t.imagen.color = C_TARJETA; t.go.SetActive(true);
        slot.tarjetaAsignada = null;
        slot.imagen.color = C_SLOT_VACIO;
        slot.textoContenido.text = "- toca aqui -";
        slot.textoContenido.color = new Color(0.40f, 0.60f, 0.48f);
        slot.go.transform.Find("BtnX")?.gameObject.SetActive(false);
    }

    // ================================================================
    //  VERIFICAR
    // ================================================================
    void Verificar()
    {
        panelDefinicion.SetActive(false);
        int aciertos = 0;
        var sb = new System.Text.StringBuilder();

        for (int i = 0; i < slots.Count; i++)
        {
            string puesto   = slots[i].tarjetaAsignada?.nombre ?? "(vacio)";
            string correcto = CORRECTAS[i];
            bool ok         = puesto == correcto;
            if (ok) aciertos++;
            slots[i].imagen.color = ok ? C_CORRECTO : C_ERROR;

            if (ok)
                sb.AppendLine($"<color=#44FF88>OK</color>   Posicion {i+1}: {puesto}\n");
            else
                sb.AppendLine($"<color=#FF5566>MAL</color>  Posicion {i+1}: \"{puesto}\"\n" +
                              $"       <color=#FFDD55>Correcto era: {correcto}</color>\n");
        }

        float pct = (float)aciertos / CORRECTAS.Length * 100f;
        textoDetalle.text = sb.ToString();
        textoPuntaje.text = pct >= 70f
            ? $"<color=#44FF88>Aprobado!   {aciertos}/{CORRECTAS.Length}   ({pct:F0}%)</color>"
            : $"<color=#FF5566>No aprobado   {aciertos}/{CORRECTAS.Length}   ({pct:F0}%)   Intenta de nuevo</color>";

        panelResultados.SetActive(true);
        btnVerificar.gameObject.SetActive(false);
    }

    void Reintentar()
    {
        panelResultados.SetActive(false);
        if (canvasPrincipal != null)
            PosicionarCanvasFrente(canvasPrincipal.transform);
        IniciarPractica();
    }

    void SalirAlSelector()
    {
        if (Application.CanStreamedLevelBeLoaded(escenaSelectorPracticas))
            SceneManager.LoadScene(escenaSelectorPracticas);
        else
            Debug.LogWarning(
                $"La escena '{escenaSelectorPracticas}' no esta en Build Settings.\n" +
                "Ve a File > Build Settings, arrastra la escena MisPracticas a la lista.");
    }

    void ActualizarProgreso()
    {
        int n = 0;
        foreach (var s in slots) if (s.tarjetaAsignada != null) n++;
        if (textoProgreso)
            textoProgreso.text = $"Secciones colocadas: {n} / {CORRECTAS.Length}";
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

    TextMeshProUGUI CrearTMP(Transform padre, string nombre, string texto, int size, Color color)
    {
        var go = new GameObject(nombre);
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
        var go = CrearPanel(padre, nombre, color);
        SetAnchors(go, aMin.x, aMin.y, aMax.x, aMax.y);
        var btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(
            Mathf.Min(color.r + 0.18f, 1), Mathf.Min(color.g + 0.18f, 1),
            Mathf.Min(color.b + 0.18f, 1));
        cb.pressedColor = new Color(
            Mathf.Max(color.r - 0.12f, 0), Mathf.Max(color.g - 0.12f, 0),
            Mathf.Max(color.b - 0.12f, 0));
        btn.colors = cb;
        var tmp = CrearTMP(go.transform, "Lbl", label, 14, Color.white);
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        EstirarCompleto(tmp.GetComponent<RectTransform>());
        return btn;
    }

    GameObject CrearScrollView(Transform padre, string nombre, Vector2 aMin, Vector2 aMax)
    {
        var sv = new GameObject(nombre);
        sv.transform.SetParent(padre, false);
        sv.AddComponent<Image>().color = new Color(0, 0, 0, 0.01f);
        var sr = sv.AddComponent<ScrollRect>();
        var rtSV = sv.GetComponent<RectTransform>();
        rtSV.anchorMin = aMin; rtSV.anchorMax = aMax;
        rtSV.offsetMin = rtSV.offsetMax = Vector2.zero;

        var vp = new GameObject("Viewport");
        vp.transform.SetParent(sv.transform, false);
        vp.AddComponent<Image>().color = new Color(0, 0, 0, 0.01f);
        vp.AddComponent<Mask>().showMaskGraphic = false;
        EstirarCompleto(vp.GetComponent<RectTransform>());

        var ct = new GameObject("Content");
        ct.transform.SetParent(vp.transform, false);
        var rtC = ct.AddComponent<RectTransform>();
        rtC.anchorMin = new Vector2(0, 1); rtC.anchorMax = new Vector2(1, 1);
        rtC.pivot = new Vector2(0.5f, 1);
        rtC.offsetMin = rtC.offsetMax = Vector2.zero;

        sr.viewport = vp.GetComponent<RectTransform>();
        sr.content  = rtC;
        sr.horizontal = false; sr.vertical = true;
        sr.scrollSensitivity = 25;
        sr.movementType = ScrollRect.MovementType.Clamped;
        return sv;
    }

    void ConfigurarLayout(GameObject go, float spacing, float padding)
    {
        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = spacing;
        vlg.padding = new RectOffset((int)padding, (int)padding, (int)padding, (int)padding);
        vlg.childControlWidth = true; vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
        var csf = go.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    void EstirarCompleto(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    void SetAnchors(GameObject go, float x0, float y0, float x1, float y1)
    {
        var rt = go.GetComponent<RectTransform>();
        if (rt == null) rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(x0, y0); rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    void AgregarContorno(GameObject go, Color color, float grosor)
    {
        var o = go.AddComponent<Outline>();
        o.effectColor = color;
        o.effectDistance = new Vector2(grosor, -grosor);
    }

    void Barajar(List<string> lista)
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