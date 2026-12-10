using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HolaSetup : MonoBehaviour
{
    void Awake()
    {
        var cvGO = new GameObject("Canvas");
        var cv = cvGO.AddComponent<Canvas>();
        cv.renderMode = RenderMode.ScreenSpaceOverlay;
        var sc = cvGO.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        cvGO.AddComponent<GraphicRaycaster>();

        var esGO = new GameObject("EventSystem");
        esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
        esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        var txtGO = new GameObject("Texto_Hola");
        txtGO.transform.SetParent(cvGO.transform, false);
        var rt = txtGO.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        var tmp = txtGO.AddComponent<TextMeshProUGUI>();
        tmp.text = "Hola";
        tmp.fontSize = 80;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = new Color(0.2f, 0.9f, 0.6f, 1f);
        tmp.alignment = TextAlignmentOptions.Center;

        Destroy(this.gameObject);
    }
}
