using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuPrincipalTheme : MonoBehaviour
{
    static readonly Color BG_DARK       = new Color(0.04f, 0.07f, 0.12f, 1f);
    static readonly Color PANEL_BG      = new Color(0.05f, 0.10f, 0.16f, 0.96f);
    static readonly Color PANEL_BORDER  = new Color(0.13f, 0.72f, 0.55f, 1f);
    static readonly Color BTN_NORMAL    = new Color(0.07f, 0.22f, 0.20f, 1f);
    static readonly Color BTN_HIGHLIGHT = new Color(0.10f, 0.40f, 0.32f, 1f);
    static readonly Color BTN_PRESSED   = new Color(0.04f, 0.14f, 0.12f, 1f);
    static readonly Color BTN_SALIR_N   = new Color(0.22f, 0.06f, 0.06f, 1f);
    static readonly Color BTN_SALIR_H   = new Color(0.45f, 0.10f, 0.10f, 1f);
    static readonly Color TEXT_TITLE    = new Color(0.40f, 0.95f, 0.75f, 1f);
    static readonly Color TEXT_BTN      = new Color(0.85f, 1.00f, 0.95f, 1f);
    static readonly Color TEXT_SUB      = new Color(0.55f, 0.85f, 0.72f, 0.85f);

    void Awake() { AplicarTema(); }

    void AplicarTema()
    {
        Camera cam = Camera.main;
        if (cam != null) cam.backgroundColor = BG_DARK;

        GameObject panelMenu = GameObject.Find("Panel_MenuPrincipal");
        if (panelMenu != null) EstilarPanel(panelMenu);

        EstilarBoton("Btn_Inicio",    "INICIAR PRACTICA", BTN_NORMAL,  BTN_HIGHLIGHT, false);
        EstilarBoton("Btn_Controles", "CONTROLES",        BTN_NORMAL,  BTN_HIGHLIGHT, false);
        EstilarBoton("Btn_Salir",     "SALIR",            BTN_SALIR_N, BTN_SALIR_H,  true);

        GameObject panelCtrl = GameObject.Find("Panel_Controles");
        if (panelCtrl != null) EstilarPanel(panelCtrl);

        EstilarBoton("Btn_Regresar", "< REGRESAR", BTN_NORMAL, BTN_HIGHLIGHT, false);

        CrearTitulo(panelMenu);

        GameObject txtCtrl = GameObject.Find("Aqui van los controles");
        if (txtCtrl == null) txtCtrl = GameObject.Find("Aqu\u00ed van los controles");
        if (txtCtrl != null)
        {
            var t = txtCtrl.GetComponent<TextMeshProUGUI>();
            if (t != null)
            {
                t.color = TEXT_SUB;
                t.fontSize = 18;
                t.text = "W / A / S / D  -  Movimiento\nMouse          -  Mirar\nE              -  Interactuar\nEsc            -  Menu";
                t.alignment = TextAlignmentOptions.Center;
            }
        }
    }

    void EstilarPanel(GameObject panel)
    {
        var img = panel.GetComponent<Image>();
        if (img == null) img = panel.AddComponent<Image>();
        img.color = PANEL_BG;

        Transform borde = panel.transform.Find("__Borde");
        if (borde == null)
        {
            var go = new GameObject("__Borde");
            go.transform.SetParent(panel.transform, false);
            go.transform.SetAsFirstSibling();
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(-2, -2);
            rt.offsetMax = new Vector2(2, 2);
            var bi = go.AddComponent<Image>();
            bi.color = PANEL_BORDER;
        }
    }

    void EstilarBoton(string nombre, string etiqueta, Color normal, Color highlight, bool esSalir)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) return;

        var img = go.GetComponent<Image>();
        if (img != null) img.color = normal;

        var btn = go.GetComponent<Button>();
        if (btn != null)
        {
            var cb = btn.colors;
            cb.normalColor      = normal;
            cb.highlightedColor = highlight;
            cb.pressedColor     = new Color(normal.r * 0.6f, normal.g * 0.6f, normal.b * 0.6f, 1f);
            cb.colorMultiplier  = 1f;
            btn.colors = cb;
        }

        var tmp = go.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text      = etiqueta;
            tmp.color     = esSalir ? new Color(1f, 0.55f, 0.55f, 1f) : TEXT_BTN;
            tmp.fontSize  = 20;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
        }
    }

    void CrearTitulo(GameObject panel)
    {
        if (panel == null) return;

        Transform tf = panel.transform.Find("__Titulo");
        if (tf == null)
        {
            var go = new GameObject("__Titulo");
            go.transform.SetParent(panel.transform, false);
            go.transform.SetAsFirstSibling();
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.75f);
            rt.anchorMax = new Vector2(1f, 1.00f);
            rt.offsetMin = new Vector2(10, 0);
            rt.offsetMax = new Vector2(-10, -10);
            tf = go.transform;
        }

        var txt = tf.GetComponent<TextMeshProUGUI>();
        if (txt == null) txt = tf.gameObject.AddComponent<TextMeshProUGUI>();
        txt.text      = "Laboratorio de Quimica";
        txt.color     = TEXT_TITLE;
        txt.fontSize  = 30;
        txt.fontStyle = FontStyles.Bold;
        txt.alignment = TextAlignmentOptions.Center;

        Transform st = panel.transform.Find("__Subtitulo");
        if (st == null)
        {
            var go2 = new GameObject("__Subtitulo");
            go2.transform.SetParent(panel.transform, false);
            go2.transform.SetSiblingIndex(1);
            var rt2 = go2.AddComponent<RectTransform>();
            rt2.anchorMin = new Vector2(0.05f, 0.68f);
            rt2.anchorMax = new Vector2(0.95f, 0.76f);
            rt2.offsetMin = Vector2.zero;
            rt2.offsetMax = Vector2.zero;
            st = go2.transform;
        }

        var sub = st.GetComponent<TextMeshProUGUI>();
        if (sub == null) sub = st.gameObject.AddComponent<TextMeshProUGUI>();
        sub.text      = "Simulador de Practicas VR";
        sub.color     = TEXT_SUB;
        sub.fontSize  = 15;
        sub.fontStyle = FontStyles.Italic;
        sub.alignment = TextAlignmentOptions.Center;
    }
}
