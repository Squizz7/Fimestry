using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Práctica 2 — Identificación de elementos de seguridad en el laboratorio de química.
/// El usuario arrastra tarjetas de elemento de seguridad hacia slots numerados.
/// No recibe feedback hasta presionar "Verificar".
///
/// REUTILIZA los prefabs y componentes:
///   • SeccionDraggable.cs  (sin cambios)
///   • SlotReporte.cs       (sin cambios)
/// Solo cambia este Manager y Practica2VR.cs
/// </summary>
public class Practica2Manager : MonoBehaviour
{
    // ================================================================
    //  ELEMENTOS DE SEGURIDAD (orden canónico)
    // ================================================================
    public static readonly string[] ELEMENTOS_CORRECTOS =
    {
        "Equipo de Protección Personal",
        "Campana de Extracción",
        "Regadera de Emergencia",
        "Lavaojos",
        "Extinguidor",
        "Botiquín de Primeros Auxilios",
        "Señalización de Peligro",
        "Manta Ignífuga",
        "Almacenamiento de Reactivos",
        "Salida de Emergencia"
    };

    // ================================================================
    //  REFERENCIAS DE UI — asignar en el Inspector
    // ================================================================
    [Header("── Panel Izquierdo (Tarjetas de opción) ──")]
    public Transform contenedorTarjetas;   // Content del ScrollView izquierdo
    public GameObject prefabTarjeta;       // Prefab con SeccionDraggable.cs

    [Header("── Panel Derecho (Slots de seguridad) ──")]
    public Transform contenedorSlots;      // Content del ScrollView derecho
    public GameObject prefabSlot;          // Prefab con SlotReporte.cs

    [Header("── UI General ──")]
    public TextMeshProUGUI textoProgreso;  // "X / 10 elementos colocados"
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
    private List<SlotReporte>      slots         = new List<SlotReporte>();
    private List<SeccionDraggable> tarjetas      = new List<SeccionDraggable>();
    private List<string>           elementosPool = new List<string>();

    public static Practica2Manager Instancia { get; private set; }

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

        // Llenar y barajar los elementos
        elementosPool = new List<string>(ELEMENTOS_CORRECTOS);
        Barajar(elementosPool);

        // Crear tarjetas (panel izquierdo)
        foreach (string e in elementosPool)
        {
            GameObject go = Instantiate(prefabTarjeta, contenedorTarjetas);
            SeccionDraggable sd = go.GetComponent<SeccionDraggable>();
            sd.Inicializar(e);
            tarjetas.Add(sd);
        }

        // Crear slots vacíos numerados (panel derecho)
        for (int i = 0; i < ELEMENTOS_CORRECTOS.Length; i++)
        {
            GameObject go = Instantiate(prefabSlot, contenedorSlots);
            SlotReporte sr = go.GetComponent<SlotReporte>();
            sr.Inicializar(i + 1);
            slots.Add(sr);
        }

        panelResultados.SetActive(false);
        botonVerificar.gameObject.SetActive(false);
        ActualizarProgreso();
    }

    void LimpiarUI()
    {
        foreach (var t in tarjetas) if (t) Destroy(t.gameObject);
        foreach (var s in slots)    if (s) Destroy(s.gameObject);
        tarjetas.Clear();
        slots.Clear();
    }

    // ================================================================
    //  NOTIFICACIÓN DESDE LOS SLOTS
    // ================================================================
    public void NotificarCambio()
    {
        int colocados = 0;
        foreach (var slot in slots)
            if (slot.TieneSeccion) colocados++;

        ActualizarProgreso(colocados);

        bool todoLleno = (colocados == ELEMENTOS_CORRECTOS.Length);
        botonVerificar.gameObject.SetActive(todoLleno);
    }

    void ActualizarProgreso(int colocados = 0)
    {
        if (textoProgreso)
            textoProgreso.text =
                $"Elementos colocados: {colocados} / {ELEMENTOS_CORRECTOS.Length}";
    }

    // ================================================================
    //  VERIFICAR
    // ================================================================
    public void Verificar()
    {
        int aciertos = 0;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("<b>🔬 Revisión de elementos de seguridad:</b>\n");

        for (int i = 0; i < slots.Count; i++)
        {
            string puesto   = slots[i].SeccionActual ?? "(vacío)";
            string correcto = ELEMENTOS_CORRECTOS[i];
            bool ok         = puesto == correcto;

            if (ok) aciertos++;

            slots[i].MostrarVeredicto(ok);

            string linea = ok
                ? $"<color=#00CC66>✓  Posición {i+1}: {puesto}</color>"
                : $"<color=#FF4455>✗  Posición {i+1}: pusiste \"{puesto}\"\n" +
                  $"       Correcto: \"{correcto}\"</color>";
            sb.AppendLine(linea);
        }

        float pct      = (float)aciertos / ELEMENTOS_CORRECTOS.Length * 100f;
        bool  aprobado = pct >= 70f;

        textoDetalle.text = sb.ToString();
        textoPuntaje.text = aprobado
            ? $"<color=#00CC66><b>✅ ¡Aprobado!  {aciertos}/{ELEMENTOS_CORRECTOS.Length}  ({pct:F0}%)</b></color>"
            : $"<color=#FF4455><b>❌ No aprobado  {aciertos}/{ELEMENTOS_CORRECTOS.Length}  ({pct:F0}%) — Intenta de nuevo</b></color>";

        panelResultados.SetActive(true);
        botonVerificar.gameObject.SetActive(false);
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
