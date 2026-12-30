using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;

public class ImporTokoh : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith("Assets/Resources/")) return;
        var model = (ModelImporter)assetImporter;
        model.animationType = ModelImporterAnimationType.Legacy;
        model.importAnimation = true;
        model.materialImportMode = ModelImporterMaterialImportMode.None;
    }
}

public static class Penerbit
{
    public static void Periksa()
    {
        foreach (var nama in new[]{"Rogue","Mage","Knight","Barbarian"})
        {
            var jalur = "Assets/Resources/"+nama+".fbx";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(jalur);
            var klip = AssetDatabase.LoadAllAssetsAtPath(jalur).OfType<AnimationClip>();
            Debug.Log("TOKOH "+nama+" "+string.Join(", ",klip.Select(k=>k.name))+" "+model.GetComponentsInChildren<Renderer>().Length);
        }
    }
}
