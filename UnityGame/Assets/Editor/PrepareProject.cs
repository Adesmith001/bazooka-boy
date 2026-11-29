using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BlastPuzzle.Editor
{
    public static class PrepareProject
    {
        [InitializeOnLoadMethod]
        static void FirstImport() {EditorApplication.delayCall+=()=>{if(!File.Exists("Assets/Scenes/Main.unity"))Create();};}
        [MenuItem("Blast Puzzle/Prepare Playtest")]
        public static void Create()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Resources");
            if(!File.Exists("Assets/Resources/Standard.mat"))AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")),"Assets/Resources/Standard.mat");
            if(!File.Exists("Assets/Scenes/Main.unity"))
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                new GameObject("Blast Puzzle").AddComponent<Game>();
                EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");
            }
            if(EditorBuildSettings.scenes.Length==0)EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Main.unity",true)};
            PlayerSettings.companyName="Adesmith";PlayerSettings.productName="Blast Puzzle";
            PlayerSettings.defaultScreenWidth=540;PlayerSettings.defaultScreenHeight=960;
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS,"com.adesmith.blastpuzzle");
            AssetDatabase.SaveAssets();Debug.Log("Blast Puzzle scene prepared. Press Play to test the Unity port.");
        }
        [MenuItem("Blast Puzzle/Build Web Playtest")]
        public static void BuildWeb()
        {
            if(!File.Exists("Assets/Scenes/Main.unity"))Create();
            PlayerSettings.WebGL.threadsSupport=false;
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback=true;
            PlayerSettings.WebGL.dataCaching=true;
            PlayerSettings.WebGL.nameFilesAsHashes=true;
            PlayerSettings.WebGL.initialMemorySize=128;
            PlayerSettings.WebGL.maximumMemorySize=512;
            PlayerSettings.SplashScreen.show=false;
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Builds/Web");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Main.unity"},locationPathName="Builds/Web",target=BuildTarget.WebGL,options=BuildOptions.None});
            if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Unity web build failed: "+result.summary.result);
        }
        [MenuItem("Blast Puzzle/Build Native iPhone Project")]
        public static void BuildIOS()
        {
            Create();
            PlayerSettings.iOS.sdkVersion=iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.targetOSVersionString="15.0";
            PlayerSettings.iOS.targetDevice=iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.appleEnableAutomaticSigning=false;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS,ScriptingImplementation.IL2CPP);
            PlayerSettings.SplashScreen.show=false;
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/AppIcon.png");
            if(icon)PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{icon});
            AssetDatabase.SaveAssets();Directory.CreateDirectory("Builds/iOS");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Main.unity"},locationPathName="Builds/iOS",target=BuildTarget.iOS,options=BuildOptions.None});
            if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Unity iOS export failed: "+result.summary.result);
            Debug.Log("PASS: Native iPhone Xcode project exported");
        }
    }
}
