using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Selector de Practicas — construye toda la UI por codigo.
/// Solo necesitas un GameObject vacio con este script.
/// Practica 1 activa (verde), las demas bloqueadas (gris).
/// </summary>
public class MisPracticasAuto : MonoBehaviour
{
    [Header("Camara (arrastra Main Camera aqui)")]
    public Transform camaraRef;

    [Header("Posicion del panel flotante")]
    public float distanciaAlFrente = 3.0f;
    public float alturaPanel       = 0.2f;

    [Header("Nombre de la escena del menu principal")]
    public string escenaMenu = "MenuPrincipal";

    // ── Datos de las practicas ────────────────────────────────────
    static readonly string[] NOMBRES = {
        "Practica 1",  "Practica 2",  "Practica 3",
        "Practica 4",  "Practica 5",  "Practica 6",
        "Practica 7",  "Practica 8",  "Practica 9",  "Practica 10"
    };

    // Nombre exacto de la escena en Build Settings (vacio = bloqueada)
    static readonly string[] ESCENAS = {
        "Chemistry Lab", // <- Practica 1: pon aqui el nombre exacto de tu escena
        "Chemistry Lab 1",//Practica 2: 
        "Práctica 3",//Practica 3
         "", "", "", "", "", "", ""
    };

    static readonly string[] DESCRIPCIONES = {
        "Identifica las partes\nde un reporte cientifico",
        "Aprende de la proteccion\nen el laboratrio",
        "Práctica de volumen",
        "Proximamente...",
        "Proximamente...",
        "Proximamente...",
        "Proximamente...",
        "Proximamente...",
        "Proximamente...",
        "Proximamente..."
    };

    // ── Colores ───────────────────────────────────────────────────
    static readonly Color C_FONDO      = new Color(0.03f, 0.10f, 0.06f, 0.95f);
    static readonly Color C_PANEL      = new Color(0.05f, 0.16f, 0.09f, 0.90f);
    static readonly Color C_ACTIVA     = new Color(0.08f, 0.45f, 0.22f, 0.90f);
    static readonly Color C_BLOQUEADA  = new Color(0.15f, 0.18f, 0.15f, 0.80f);
    static readonly Color C_TITULO     = new Color(0.55f, 1.00f, 0.68f, 1.00f);
    static readonly Color C_BORDE      = new Color(0.18f, 0.78f, 0.42f, 0.50f);
    static readonly Color C_BTN_MENU   = new Color(0.45f, 0.15f, 0.15f, 1.00f);

    // ================================================================
    void Awake()
    {
        if (camaraRef == null)
        {
            Camera cam = Camera.main;
            if (cam != null) camaraRef = cam.transform;
        }
        AsegurarEventSystem();
        ConstruirUI();
    }

    // ================================================================
    //  CONSTRUIR UI COMPLETA
    // ================================================================
    void ConstruirUI()
    {
        // Canvas World Space
        GameObject canvasGO = new GameObject("Canvas_MisPracticas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        if (camaraRef != null)
        {
            Camera cam = camaraRef.GetComponent<Camera>();
            if (cam == null) cam = camaraRef.GetComponentInChildren<Camera>();
            if (cam != null) canvas.worldCamera = cam;
        }
        canvasGO.AddComponent<GraphicRaycaster>();

        RectTransform cr = canvasGO.GetComponent<RectTransform>();
        cr.sizeDelta = new Vector2(1100, 700);
        canvasGO.transform.localScale = Vector3.one * (3.4f / 1100f);
        PosicionarFrente(canvasGO.transform);

        // Fondo
        GameObject fondo = CrearPanel(canvasGO.transform, "Fondo", C_FONDO);
        EstirarCompleto(fondo.GetComponent<RectTransform>());
        AgregarContorno(fondo, C_BORDE, 4);

        // Barra titulo
        GameObject barTit = CrearPanel(fondo.transform, "BarTit",
            new Color(0.02f, 0.08f, 0.04f, 0.98f));
        SetAnchors(barTit, 0, 0.88f, 1, 1);
        AgregarContorno(barTit, C_BORDE, 1);

        var tit = CrearTMP(barTit.transform, "Titulo",
            "Mis Practicas  —  Laboratorio de Quimica", 22, C_TITULO);
        EstirarCompleto(tit.GetComponent<RectTransform>());
        tit.alignment = TextAlignmentOptions.Center;
        tit.fontStyle = FontStyles.Bold;

        var subtit = CrearTMP(fondo.transform, "Subtitulo",
            "Selecciona una practica disponible para comenzar", 13,
            new Color(0.65f, 0.90f, 0.72f, 0.85f));
        SetAnchors(subtit.gameObject, 0.01f, 0.83f, 0.99f, 0.88f);
        subtit.alignment = TextAlignmentOptions.Center;

        // Grid 2x5 de botones de practicas
        // Fila 1: practicas 1-5
        // Fila 2: practicas 6-10
        float btnW  = 0.185f;
        float btnH  = 0.30f;
        float gapX  = 0.013f;
        float gapY  = 0.04f;
        float startX = 0.015f;
        float row1Y  = 0.43f;
        float row2Y  = 0.09f;

        for (int i = 0; i < 10; i++)
        {
            int fila  = i / 5;
            int col   = i % 5;

            float x0 = startX + col * (btnW + gapX);
            float x1 = x0 + btnW;
            float y0 = (fila == 0) ? row1Y : row2Y;
            float y1 = y0 + btnH;

            bool activa = !string.IsNullOrEmpty(ESCENAS[i]);
            Color colorBtn = activa ? C_ACTIVA : C_BLOQUEADA;

            GameObject btnGO = CrearPanel(fondo.transform, $"Btn{i+1}", colorBtn);
            SetAnchors(btnGO, x0, y0, x1, y1);
            AgregarContorno(btnGO, activa
                ? new Color(0.3f, 0.9f, 0.5f, 0.6f)
                : new Color(0.3f, 0.3f, 0.3f, 0.3f), 2);

            // Numero grande
            var tNum = CrearTMP(btnGO.transform, "Num", $"{i+1}", 28,
                activa ? new Color(0.7f, 1f, 0.8f) : new Color(0.4f, 0.4f, 0.4f));
            SetAnchors(tNum.gameObject, 0, 0.55f, 1, 1);
            tNum.alignment = TextAlignmentOptions.Center;
            tNum.fontStyle = FontStyles.Bold;

            // Nombre
            var tNom = CrearTMP(btnGO.transform, "Nom", NOMBRES[i], 12,
                activa ? Color.white : new Color(0.45f, 0.45f, 0.45f));
            SetAnchors(tNom.gameObject, 0.05f, 0.35f, 0.95f, 0.58f);
            tNom.alignment = TextAlignmentOptions.Center;
            tNom.fontStyle = FontStyles.Bold;

            // Descripcion
            var tDesc = CrearTMP(btnGO.transform, "Desc", DESCRIPCIONES[i], 10,
                activa ? new Color(0.75f, 0.95f, 0.80f) : new Color(0.35f, 0.35f, 0.35f));
            SetAnchors(tDesc.gameObject, 0.04f, 0.05f, 0.96f, 0.36f);
            tDesc.alignment = TextAlignmentOptions.Center;
            tDesc.enableWordWrapping = true;

            // Candado si esta bloqueada
            if (!activa)
            {
                var tLock = CrearTMP(btnGO.transform, "Lock", "BLOQUEADA", 9,
                    new Color(0.5f, 0.5f, 0.5f));
                SetAnchors(tLock.gameObject, 0, 0, 1, 0.20f);
                tLock.alignment = TextAlignmentOptions.Center;
                tLock.fontStyle = FontStyles.Bold;
            }

            // Boton interactivo solo si esta activa
            if (activa)
            {
                Button btn = btnGO.AddComponent<Button>();
                ColorBlock cb = btn.colors;
                cb.normalColor      = Color.white;
                cb.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
                cb.pressedColor     = new Color(0.8f, 0.8f, 0.8f);
                btn.colors = cb;

                string escena = ESCENAS[i];
                btn.onClick.AddListener(() => CargarEscena(escena));
            }
        }

        // Etiquetas de filas
        var label1 = CrearTMP(fondo.transform, "Label1",
            "Practicas 1 - 5", 12, new Color(0.5f, 0.8f, 0.6f, 0.7f));
        SetAnchors(label1.gameObject, 0.01f, 0.74f, 0.50f, 0.79f);

        var label2 = CrearTMP(fondo.transform, "Label2",
            "Practicas 6 - 10", 12, new Color(0.5f, 0.8f, 0.6f, 0.7f));
        SetAnchors(label2.gameObject, 0.01f, 0.40f, 0.50f, 0.45f);

        // Boton volver al menu
        GameObject btnMenu = CrearPanel(fondo.transform, "BtnMenu", C_BTN_MENU);
        SetAnchors(btnMenu, 0.38f, 0.01f, 0.62f, 0.08f);
        AgregarContorno(btnMenu, new Color(1f, 0.4f, 0.4f, 0.5f), 2);
        Button bMenu = btnMenu.AddComponent<Button>();
        ColorBlock cbM = bMenu.colors;
        cbM.highlightedColor = new Color(0.65f, 0.22f, 0.22f);
        bMenu.colors = cbM;
        bMenu.onClick.AddListener(VolverAlMenu);

        var tMenu = CrearTMP(btnMenu.transform, "LblMenu",
            "Volver al Menu Principal", 13, Color.white);
        EstirarCompleto(tMenu.GetComponent<RectTransform>());
        tMenu.alignment = TextAlignmentOptions.Center;
        tMenu.fontStyle = FontStyles.Bold;
    }

    // ================================================================
    //  ACCIONES
    // ================================================================
    void CargarEscena(string escena)
    {
        if (Application.CanStreamedLevelBeLoaded(escena))
            SceneManager.LoadScene(escena);
        else
            Debug.LogWarning(
                $"[MisPracticas] La escena '{escena}' no esta en Build Settings.\n" +
                "Ve a File > Build Settings y arrastra la escena a la lista.");
    }

    void VolverAlMenu()
    {
        if (Application.CanStreamedLevelBeLoaded(escenaMenu))
            SceneManager.LoadScene(escenaMenu);
        else
            Debug.LogWarning($"[MisPracticas] La escena '{escenaMenu}' no esta en Build Settings.");
    }

    // ================================================================
    //  HELPERS UI
    // ================================================================
    void PosicionarFrente(Transform t)
    {
        if (camaraRef == null) return;
        Vector3 fwd = camaraRef.forward;
        fwd.y = 0;
        if (fwd == Vector3.zero) fwd = Vector3.forward;
        fwd.Normalize();
        t.position = camaraRef.position + fwd * distanciaAlFrente + Vector3.up * alturaPanel;
        t.rotation = Quaternion.LookRotation(fwd);
    }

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
