using UnityEngine;
using TMPro;

public class ScaleReset : MonoBehaviour
{
    [Header("Textos de la balanza")]
    public TextMeshProUGUI massText1;
    public TextMeshProUGUI massText2;

    public void ResetScale()
    {
        if (massText1 != null) massText1.text = "---";
        if (massText2 != null) massText2.text = "---";
        Debug.Log("Balanza reiniciada.");
    }
}