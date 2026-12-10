using UnityEngine;

public class LiquidContainer : MonoBehaviour
{
    [Header("Configuración del líquido")]
    public LiquidData liquidData;

    [Header("Identificador único de probeta (0-3)")]
    public int containerIndex;

    private void Start()
    {
        // Inicializar según qué probeta es (asigna en el Inspector)
    }

    // Llamado por WaterBottle al verter
    public void PourWater()
    {
        if (!liquidData.waterPoured)
        {
            liquidData.waterPoured = true;
            Debug.Log($"[{liquidData.liquidName}] Agua vertida. Nueva masa: {liquidData.massWithWater}g");
        }
        else
        {
            Debug.Log($"[{liquidData.liquidName}] Ya se vertió agua en esta probeta.");
        }
    }

    public float GetCurrentMass() => liquidData.GetCurrentMass();
    public bool HasWaterPoured() => liquidData.waterPoured;
}