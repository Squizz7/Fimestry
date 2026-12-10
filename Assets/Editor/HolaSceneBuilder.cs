using UnityEngine;using UnityEngine.UI;using UnityEditor;using UnityEditor.SceneManagement;using TMPro;
public class HolaSceneBuilder{
[MenuItem("Tools/Laboratorio/Crear HolaScene")]
public static void Build(){
var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
var cvGO=new GameObject("Canvas");
var cv=cvGO.AddComponent<Canvas>();cv.renderMode=RenderMode.ScreenSpaceOverlay;
var sc=cvGO.AddComponent<CanvasScaler>();sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1920,1080);sc.matchWidthOrHeight=.5f;
cvGO.AddComponent<GraphicRaycaster>();
var esGO=new GameObject("EventSystem");esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
var tGO=new GameObject("Texto_Hola");tGO.transform.SetParent(cvGO.transform,false);
var rt=tGO.AddComponent<RectTransform>();rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;
var tmp=tGO.AddComponent<TextMeshProUGUI>();tmp.text="Hola";tmp.fontSize=80;tmp.fontStyle=FontStyles.Bold;tmp.color=new Color(.2f,.9f,.6f,1f);tmp.alignment=TextAlignmentOptions.Center;
EditorSceneManager.SaveScene(scene,"Assets/Chandan kumar singh/Chemistry Laboratory/Art/Scene/HolaScene.unity");
AssetDatabase.Refresh();Debug.Log("HolaScene creada.");}}
