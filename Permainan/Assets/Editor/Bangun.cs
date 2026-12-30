using UnityEditor;
using UnityEngine;
using System.IO;
using UnityEditor.Build.Reporting;

public static class Bangun
{
    public static void Windows()
    {
        PlayerSettings.runInBackground=true;
        PlayerSettings.companyName="Muhammad Arif Triyana";
        PlayerSettings.productName="Sanjuusan no Sora";
        PlayerSettings.bundleVersion="0.13.0";
        var lambang=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Lambang.png");
        if(!lambang) throw new FileNotFoundException("Lambang permainan belum tersedia");
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,new[]{lambang},IconKind.Application);
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.SplashScreen.show=false;
        const string jalur="Assets/Torifune.unity";
        if(!File.Exists(jalur)) throw new FileNotFoundException("Adegan utama tidak tersedia",jalur);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(jalur,true)};
        var keluaran=Path.GetFullPath("../Hasil/Windows/Sanjuusan.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(keluaran));
        var laporan=BuildPipeline.BuildPlayer(new[]{jalur},keluaran,BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(laporan.summary.result!=BuildResult.Succeeded) throw new System.Exception("Gagal membangun permainan");
    }
}
