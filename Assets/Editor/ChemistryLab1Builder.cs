using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class ChemistryLab1Builder
{
    const string SCENE_PATH = "Assets/MisPracticas/Chemistry lab 1.unity";
    const string MODEL_PATH = "Assets/Chandan kumar singh/Chemistry Laboratory/Art/Model/Chemistry lab.fbx";

    [MenuItem("Tools/Laboratorio/Setup Chemistry Lab 1")]
    public static void Build()
    {
        var instance = InstanciarModelo();
        if (instance != null)
        {
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            AssetDatabase.Refresh();
            Debug.Log("[ChemistryLab1Builder] Modelo instanciado correctamente en Chemistry lab 1.");
        }
    }

    static GameObject InstanciarModelo()
    {
        var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(MODEL_PATH);
        if (modelAsset == null)
        {
            Debug.LogError("[ChemistryLab1Builder] Modelo no encontrado: " + MODEL_PATH);
            return null;
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
        go.name = "Chemistry Lab Model";
        go.transform.position = Vector3.zero;
        go.transform.rotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        return go;
    }
}
