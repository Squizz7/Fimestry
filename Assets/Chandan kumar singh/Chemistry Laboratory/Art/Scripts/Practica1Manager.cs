using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Práctica 1 — Identificación de partes de un reporte científico.
/// El usuario arrastra tarjetas de sección hacia slots numerados.
/// No recibe feedback hasta presionar "Verificar".
/// </summary>
public class Practica1Manager : MonoBehaviour
{
    // ================================================================
    //  SECCIONES CORRECTAS (orden canónico)
    // ================================================================
    public static readonly string[] SECCIONES_CORRECTAS =
    {
        "Portada",
        "Resumen",
        "Introducción",
        "Objetivo",
        "Hipótesis",
        "Materiales y Métodos",
        "Resultados",
        "Discusión",
        "Conclusión",
        "Referencias"
    };

    // ================================================================
    //  REFERENCIAS DE UI — asignar en el Inspector
    // ================================================================
    [Header("── Panel Izquierdo (Tarjetas de opción) ──")]
    public Transform contenedorTarjetas;   // Content del ScrollView izquierdo
    public GameObject prefabTarjeta;       // Prefab con SeccionDraggable.cs

    [Header("── Panel Derecho (Slots del reporte) ──")]
    public Transform contenedorSlots;      // Content del ScrollView derecho
    public GameObject prefabSlot;          // Prefab con SlotReporte.cs

    [Header("── UI General ──")]
    public TextMeshProUGUI textoProgreso;  // "X / 10 secciones colocadas"
    public Button botonVerificar;
    public Button botonReiniciar;
    public Button botonSalir;

    [Header("── Panel de Resultados ──")]
    public GameObject panelResultados;
    public TextMeshProUGUI textoDetalle;
    public TextMeshProUGUI textoPuntaje;
    public Button botonReintentarResultados;
    public Button botonSalirResultados;

    [Header("── Escena del Selector ──")]
    public string escenaSelectorPracticas = "MisPracticas";

    // ================================================================
    //  ESTADO INTERNO
    // ================================================================
    private List<SlotReporte>     slots          = new List<SlotReporte>();
    private List<SeccionDraggable> tarjetas       = new List<SeccionDraggable>();
    private List<string>           seccionesPool  = new List<string>();

    // Singleton ligero para que los draggables lo accedan
    public static Practica1Manager Instancia { get; private set; }

    // ================================================================
    //  UNITY
    // ================================================================
    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        InicializarPractica();
    }

    // ================================================================
    //  INICIALIZAR / REINICIAR
    // ================================================================
    public void InicializarPractica()
    {
        LimpiarUI();

        // Llenar y barajar las secciones
        seccionesPool = new List<string>(SECCIONES_CORRECTAS);
        Barajar(seccionesPool);

        // Crear tarjetas (panel izquierdo)
        foreach (string s in seccionesPool)
        {
            GameObject go = Instantiate(prefabTarjeta, contenedorTarjetas);
            SeccionDraggable sd = go.GetComponent<SeccionDraggable>();
            sd.Inicializar(s);
            tarjetas.Add(sd);
        }

        // Crear slots vacíos (panel derecho)
        for (int i = 0; i < SECCIONES_CORRECTAS.Length; i++)
        {
            GameObject go = Instantiate(prefabSlot, contenedorSlots);
            SlotReporte sr = go.GetComponent<SlotReporte>();
            sr.Inicializar(i + 1);   // número de posición (1-based)
            slots.Add(sr);
        }

        panelResultados.SetActive(false);
        botonVerificar.gameObject.SetActive(false);
        ActualizarProgreso();
    }

    void LimpiarUI()
    {
        foreach (var t in tarjetas)  if (t) Destroy(t.gameObject);
        foreach (var s in slots)     if (s) Destroy(s.gameObject);
        tarjetas.Clear();
        slots.Clear();
    }

    // ================================================================
    //  NOTIFICACIÓN DESDE LOS SLOTS
    //  Los SlotReporte llaman esto cuando una tarjeta entra o sale
    // ================================================================
    public void NotificarCambio()
    {
        int colocadas = 0;
        foreach (var slot in slots)
            if (slot.TieneSeccion) colocadas++;

        ActualizarProgreso(colocadas);

        // El botón Verificar aparece solo cuando todos los slots están llenos
        bool todoLleno = (colocadas == SECCIONES_CORRECTAS.Length);
        botonVerificar.gameObject.SetActive(todoLleno);
    }

    void ActualizarProgreso(int colocadas = 0)
    {
        if (textoProgreso)
            textoProgreso.text =
                $"Secciones colocadas: {colocadas} / {SECCIONES_CORRECTAS.Length}";
    }

    // ================================================================
    //  VERIFICAR (sin pistas previas — solo al final)
    // ================================================================
    public void Verificar()
    {
        int aciertos = 0;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("<b>📋 Revisión de tu reporte:</b>\n");

        for (int i = 0; i < slots.Count; i++)
        {
            string puesto   = slots[i].SeccionActual ?? "(vacío)";
            string correcto = SECCIONES_CORRECTAS[i];
            bool ok         = puesto == correcto;

            if (ok) aciertos++;

            // Colorear cada slot (verde / rojo)
            slots[i].MostrarVeredicto(ok);

            string linea = ok
                ? $"<color=#00CC66>✓  Posición {i+1}: {puesto}</color>"
                : $"<color=#FF4455>✗  Posición {i+1}: pusiste \"{puesto}\"\n" +
                  $"       Correcto: \"{correcto}\"</color>";
            sb.AppendLine(linea);
        }

        float pct = (float)aciertos / SECCIONES_CORRECTAS.Length * 100f;
        bool aprobado = pct >= 70f;

        textoDetalle.text = sb.ToString();
        textoPuntaje.text = aprobado
            ? $"<color=#00CC66><b>✅ ¡Aprobado!  {aciertos}/{SECCIONES_CORRECTAS.Length}  ({pct:F0}%)</b></color>"
            : $"<color=#FF4455><b>❌ No aprobado  {aciertos}/{SECCIONES_CORRECTAS.Length}  ({pct:F0}%) — Intenta de nuevo</b></color>";

        panelResultados.SetActive(true);
        botonVerificar.gameObject.SetActive(false);

        // Bloquear el arrastre mientras se ven resultados
        SetArrastreActivo(false);
    }

    // ================================================================
    //  REINTENTAR
    // ================================================================
    public void Reintentar()
    {
        panelResultados.SetActive(false);
        SetArrastreActivo(true);
        InicializarPractica();
    }

    // ================================================================
    //  SALIR AL SELECTOR
    // ================================================================
    public void SalirAlSelector()
    {
        SceneManager.LoadScene(escenaSelectorPracticas);
    }

    // ================================================================
    //  UTILS
    // ================================================================
    void Barajar(List<string> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
    }

    void SetArrastreActivo(bool activo)
    {
        foreach (var t in tarjetas)
            if (t) t.enabled = activo;
    }
}
