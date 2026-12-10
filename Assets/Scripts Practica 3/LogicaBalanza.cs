using UnityEngine;
using TMPro; // Esto es para que el código reconozca los textos de Unity

public class LogicaBalanza : MonoBehaviour
{
    // Aquí conectaremos el texto que dice "0.00" en tu balanza
    public TextMeshProUGUI textoDeLaPantalla; 

    // Este número es lo que pesa tu probeta vacía
    public float pesoProbeta = 45.50f;

    // Detecta cuando la probeta toca la balanza
    private void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Probeta")) 
        {
            textoDeLaPantalla.text = pesoProbeta.ToString("F2") + " g";
            Debug.Log("Paso 1 completado: Probeta en la balanza");
        }
    }

    // Detecta cuando quitas la probeta de la balanza
    private void OnTriggerExit(Collider otro)
    {
        if (otro.CompareTag("Probeta"))
        {
            textoDeLaPantalla.text = "0.00 g";
        }
    }
}