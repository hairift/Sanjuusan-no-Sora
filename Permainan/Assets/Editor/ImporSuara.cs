using UnityEditor;
using UnityEngine;

public class ImporSuara : AssetPostprocessor
{
    void OnPreprocessAudio()
    {
        if (assetPath != "Assets/Resources/Suara/rain_12.ogg") return;
        var sumber = (AudioImporter)assetImporter;
        var pilihan = sumber.defaultSampleSettings;
        pilihan.loadType = AudioClipLoadType.Streaming;
        sumber.defaultSampleSettings = pilihan;
    }
}
