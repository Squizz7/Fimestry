using UnityEngine;

public class WaterBottle : MonoBehaviour
{
    [Header("Ángulo de inclinación para verter (en grados)")]
    public float pourAngleThreshold = 60f;

    [Header("Radio de detección de probeta cercana")]
    public float detectionRadius = 0.15f;

    private bool isPouring = false;

    private void Update()
    {
        // Detectar si el bote está inclinado lo suficiente
        float angle = Vector3.Angle(transform.up, Vector3.up);

        if (angle > pourAngleThreshold && !isPouring)
        {
            TryPour();
            isPouring = true;
        }

        if (angle <= pourAngleThreshold)
        {
            isPouring = false;
        }
    }

    private void TryPour()
    {
        // Buscar probeta cercana
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (Collider hit in hits)
        {
            LiquidContainer lc = hit.GetComponent<LiquidContainer>();
            if (lc != null)
            {
                lc.PourWater();
                Debug.Log($"Agua vertida en: {lc.liquidData.liquidName}");
                return; // Solo verter en una probeta a la vez
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}