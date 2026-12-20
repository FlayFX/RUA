using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Porto
{
    public static class Delivery
    {
        const string SceneFile="Assets/Scenes/Quai.unity";

        [MenuItem("RUA/Préparer la scène initiale")]
        public static void Prepare()
        {
            Directory.CreateDirectory("Assets/Resources");
            AssetDatabase.Refresh();
            var lit=Shader.Find("Universal Render Pipeline/Lit");
            if(!lit) throw new Exception("URP Lit manquant");
            foreach (string title in new[]{"Solid","Glass","Glow"})
            {
                string path="Assets/Resources/"+title+".mat";
                var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                bool create=!mat;
                if(create) mat=new Material(lit);
                if(create && title=="Glass")
                {
                    mat.SetFloat("_Surface",1);
                    mat.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
                    mat.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
                    mat.SetFloat("_ZWrite",0);
                    mat.SetOverrideTag("RenderType","Transparent");
                    mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    mat.renderQueue=(int)RenderQueue.Transparent;
                    mat.color=new Color(.65f,.9f,1,.17f);
                }
                if(title=="Glow")
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor",Color.white);
                    mat.globalIlluminationFlags=MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    EditorUtility.SetDirty(mat);
                }
                if(create) AssetDatabase.CreateAsset(mat,path);
            }
            if(!File.Exists(SceneFile))
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                new GameObject("RUA • Quartier des quais").AddComponent<Rua>();
                if(!EditorSceneManager.SaveScene(scene,SceneFile)) throw new IOException(SceneFile);
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(SceneFile,true)};
            PlayerSettings.companyName="Tiago";
            PlayerSettings.productName="Rua - Atelier";
            PlayerSettings.bundleVersion="0.1.0";
            PlayerSettings.runInBackground=true;
            PlayerSettings.SplashScreen.show=false;
            PlayerSettings.resizableWindow=true;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
            AssetDatabase.SaveAssets();
        }

        [MenuItem("RUA/Windows + contrôles")]
        public static void Build()
        {
            Prepare();
            Checks.Run();
            var folder=Array.IndexOf(Environment.GetCommandLineArgs(),"-ruaPreview")>=0?"Builds/Preview":"Builds/Windows";
            Directory.CreateDirectory(folder);
            var report=BuildPipeline.BuildPlayer(new[]{SceneFile},folder+"/RUA.exe",
                BuildTarget.StandaloneWindows64,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded) throw new Exception("Échec de compilation Windows");
            File.Copy("Docs/CourierPrime-LICENSE.txt",Path.Combine(folder,"CourierPrime-LICENSE.txt"),true);
            File.Copy("Docs/Inter-LICENSE.txt",Path.Combine(folder,"Inter-LICENSE.txt"),true);
            Debug.Log("RUA_BUILD_OK • "+report.summary.totalSize);
        }
    }
}
