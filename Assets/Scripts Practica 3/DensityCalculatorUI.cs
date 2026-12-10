using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DensityCalculatorUI : MonoBehaviour
{
    [Header("Campos de entrada")]
    public TMP_InputField massInputField;
    public TMP_InputField volumeInputField;

    [Header("Resultados")]
    public TextMeshProUGUI densityResultText;
    public TextMeshProUGUI liquidDetectedText;   // Recuadro verde — nombre del líquido

    [Header("Botones")]
    public Button calculateButton;
    public Button clearButton;

    [Header("Referencia a la balanza (opcional)")]
    public Scale scale;

    // Datos de referencia de los líquidos
    // Densidades reales aproximadas a 1mL de volumen
    private readonly (string name, float minMass, float maxMass)[] liquidProfiles =
    {
        ("Alcohol",        4.90f, 5.50f),
        ("Acetona",        5.20f, 5.75f),
        ("Vinagre",        5.90f, 6.40f),
        ("Agua Oxigenada", 5.60f, 6.10f),
    };

    // Tolerancia para detección por densidad calculada (g/mL)
    private readonly (string name, float minDensity, float maxDensity)[] densityProfiles =
    {
        // densidad = masa / volumen
        // Alcohol etílico ~0.789, Acetona ~0.791, Vinagre ~1.005, Agua oxigenada ~1.11
        ("Alcohol",        0.70f, 0.85f),
        ("Acetona",        0.75f, 0.84f),
        ("Vinagre",        0.95f, 1.06f),
        ("Agua Oxigenada", 1.05f, 1.20f),
    };

    private void Start()
    {
        calculateButton.onClick.AddListener(Calculate);
        clearButton.onClick.AddListener(Clear);

        // Detectar mientras escribe (tiempo real)
        massInputField.onValueChanged.AddListener(_ => OnInputChanged());
        volumeInputField.onValueChanged.AddListener(_ => OnInputChanged());

        // Configurar teclado para solo números
        massInputField.contentType = TMP_InputField.ContentType.DecimalNumber;
        volumeInputField.contentType = TMP_InputField.ContentType.DecimalNumber;

        liquidDetectedText.text = "---";
        densityResultText.text = "---";
    }

    // Se llama cada vez que el usuario escribe algo
    private void OnInputChanged()
    {
        bool hasMass   = float.TryParse(massInputField.text, out float mass);
        bool hasVolume = float.TryParse(volumeInputField.text, out float volume);

        // Detección automática del líquido
        if (hasMass && hasVolume && volume > 0)
        {
            // Si tenemos ambos datos, detectar por densidad calculada
            float density = mass / volume;
            liquidDetectedText.text = DetectLiquidByDensity(density);
        }
        else if (hasMass)
        {
            // Si solo tenemos masa, detectar por rango de masa
            liquidDetectedText.text = DetectLiquidByMass(mass);
        }
        else
        {
            liquidDetectedText.text = "---";
        }
    }

    private string DetectLiquidByMass(float mass)
    {
        foreach (var profile in liquidProfiles)
        {
            if (mass >= profile.minMass && mass <= profile.maxMass)
                return profile.name;
        }
        return "Desconocido";
    }

    private string DetectLiquidByDensity(float density)
    {
        // Alcohol y Acetona tienen densidades muy cercanas, distinguir por nombre
        // La detección por densidad es más precisa
        string bestMatch = "Desconocido";
        float closestDiff = float.MaxValue;

        foreach (var profile in densityProfiles)
        {
            if (density >= profile.minDensity && density <= profile.maxDensity)
            {
                // Calcular cuán centrado está dentro del rango
                float mid = (profile.minDensity + profile.maxDensity) / 2f;
                float diff = Mathf.Abs(density - mid);
                if (diff < closestDiff)
                {
                    closestDiff = diff;
                    bestMatch = profile.name;
                }
            }
        }
        return bestMatch;
    }

    public void Calculate()
    {
        bool validMass   = float.TryParse(massInputField.text, out float mass);
        bool validVolume = float.TryParse(volumeInputField.text, out float volume);

        if (!validMass)
        {
            densityResultText.text = "Ingresa una masa válida";
            return;
        }
        if (!validVolume || volume <= 0)
        {
            densityResultText.text = "Ingresa un volumen válido";
            return;
        }

        float density = mass / volume;
        densityResultText.text = $"ρ = {density:F4} g/mL";

        // Confirmar detección al calcular
        liquidDetectedText.text = DetectLiquidByDensity(density);
    }

    public void Clear()
    {
        massInputField.text   = "";
        volumeInputField.text = "";
        densityResultText.text   = "---";
        liquidDetectedText.text  = "---";
    }
}