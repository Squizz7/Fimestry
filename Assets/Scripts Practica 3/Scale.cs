using UnityEngine;
using TMPro;

public class Scale : MonoBehaviour
{
    [Header("Textos de la balanza")]
    public TextMeshProUGUI massText1;   // Masa real (sin agua)
    public TextMeshProUGUI massText2;   // Masa con agua vertida

    [Header("Zona de detección (trigger del plato)")]
    public string containerTag = "LiquidContainer";

    private LiquidContainer currentContainer = null;

    private void OnTriggerEnter(Collider other)
    {
        LiquidContainer lc = other.GetComponent<LiquidContainer>();
        if (lc != null)
        {
            currentContainer = lc;
            UpdateDisplay();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        LiquidContainer lc = other.GetComponent<LiquidContainer>();
        if (lc != null && lc == currentContainer)
        {
            currentContainer = null;
            ClearDisplay();
        }
    }

    public void UpdateDisplay()
    {
        if (currentContainer == null) return;

        float masa = currentContainer.GetCurrentMass();
        bool waterPoured = currentContainer.HasWaterPoured();

        if (!waterPoured)
        {
            // Primera pesada: solo texto 1
            if (massText1 != null)
                massText1.text = $"{masa:F2} g";
            if (massText2 != null)
                massText2.text = "---";
        }
        else
        {
            // Segunda pesada: texto 1 = masa original, texto 2 = masa con agua
            float originalMass = currentContainer.liquidData.baseMass;
            if (massText1 != null)
                massText1.text = $"{originalMass:F2} g";
            if (massText2 != null)
                massText2.text = $"{masa:F2} g";
        }
    }

    private void ClearDisplay()
    {
        if (massText1 != null) massText1.text = "---";
        if (massText2 != null) massText2.text = "---";
    }
}