using UnityEngine;

[System.Serializable]
public class LiquidData: MonoBehaviour
{
    public string liquidName;
    public float baseMass;       // masa original en gramos
    public float massWithWater;  // masa después de verter 1mL
    public bool waterPoured = false; // ¿ya se vertió agua?

    public LiquidData(string name, float mass, float massW)
    {
        liquidName = name;
        baseMass = mass;
        massWithWater = massW;
        waterPoured = false;
    }

    public float GetCurrentMass()
    {
        return waterPoured ? massWithWater : baseMass;
    }
}