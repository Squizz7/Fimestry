using UnityEngine;
using UnityEngine.UI;

public class CrosshairSetup : MonoBehaviour
{
    [Header("Tamaño de la cruceta en píxeles")]
    public int size = 20;
    public Color color = Color.white;

    private Texture2D crossTex;
    private Rect crossRect;

    void Start()
    {
        crossTex = MakeCrosshairTexture(size, color);
        crossRect = new Rect(
            (Screen.width  - size) / 2f,
            (Screen.height - size) / 2f,
            size, size);
    }

    void OnGUI()
    {
        GUI.DrawTexture(crossRect, crossTex);
    }

    Texture2D MakeCrosshairTexture(int s, Color c)
    {
        Texture2D tex = new Texture2D(s, s);
        Color clear = new Color(0, 0, 0, 0);

        // Llenar de transparente
        for (int x = 0; x < s; x++)
            for (int y = 0; y < s; y++)
                tex.SetPixel(x, y, clear);

        int mid  = s / 2;
        int arm  = s / 2 - 1;   // largo del brazo
        int gap  = 2;            // hueco central

        // Línea horizontal
        for (int x = 0; x < s; x++)
            if (Mathf.Abs(x - mid) > gap)
                tex.SetPixel(x, mid, c);

        // Línea vertical
        for (int y = 0; y < s; y++)
            if (Mathf.Abs(y - mid) > gap)
                tex.SetPixel(mid, y, c);

        tex.Apply();
        return tex;
    }
}