using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public sealed partial class Rua
    {
        [Serializable] sealed class Config
        {
            public float fov=72, sensitivity=2.15f, gain=.72f;
            public bool markers=true, invertY, bob=true, full;
            public int detail=2, rate=1;
        }
        static readonly int[] caps={60,90,120,144};
        int detail=2, rate=1;
        bool invertY, bob=true, full;
        RenderPipelineAsset originalPipeline;
        UniversalRenderPipelineAsset display;
        string settingsPath;
        string configFile => Path.Combine(Path.GetDirectoryName(storage.FileAt(1)), "Reglages.json");
        void LoadUserSettings()
        {
            settingsPath=configFile;
            Config options=new Config();
            try
            {
                options.full=Screen.fullScreen;
                if(File.Exists(settingsPath) && new FileInfo(settingsPath).Length<4096)
                    JsonUtility.FromJsonOverwrite(File.ReadAllText(settingsPath),options);
            }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                Debug.LogWarning("Réglages restaurés par défaut");
                options=new Config();
            }
            fov=World.Finite(options.fov)?Mathf.Clamp(options.fov,55,95):72;
            sensitivity=World.Finite(options.sensitivity)?Mathf.Clamp(options.sensitivity,.55f,5):2.15f;
            gain=World.Finite(options.gain)?Mathf.Clamp01(options.gain):.72f;
            markers=options.markers; bob=options.bob; invertY=options.invertY;
            full=options.full;detail=Mathf.Clamp(options.detail,0,2);rate=Mathf.Clamp(options.rate,0,3);
        }
        void ApplyDisplay()
        {
            if(!automated && !File.Exists(settingsPath) && !full)
            {
                int maxWidth=Mathf.Min(1600,Screen.currentResolution.width-60,(Screen.currentResolution.height-120)*16/9);
                int w=Mathf.Max(854,maxWidth);
                Screen.SetResolution(w,w*9/16,FullScreenMode.Windowed);
            }
            else if(!automated && Screen.fullScreen!=full) Screen.fullScreen=full;
            Application.targetFrameRate=automated&&Arg("-ruaCycle")?20:caps[rate];
            if(!display && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                originalPipeline=QualitySettings.renderPipeline;
                display=Instantiate(urp);
                QualitySettings.renderPipeline=display;
            }
            if(display)
            {
                display.renderScale=detail==2?1:detail==1?.88f:.73f;
                display.shadowDistance=detail==2?65:detail==1?42:26;
            }
            var rendering=cam.GetUniversalAdditionalCameraData();
            rendering.antialiasing=detail==0?AntialiasingMode.FastApproximateAntialiasing:AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            rendering.antialiasingQuality=detail==2?AntialiasingQuality.High:AntialiasingQuality.Medium;
            sun.shadows=detail==0?LightShadows.Hard:LightShadows.Soft;
        }
        void OptionsSave()
        {
            ApplyDisplay();
            var settings=new Config{fov=fov,sensitivity=sensitivity,gain=gain,markers=markers,bob=bob,invertY=invertY,full=full,detail=detail,rate=rate};
            string temp=settingsPath+"."+Guid.NewGuid().ToString("N")+".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(settingsPath));
                File.WriteAllText(temp,JsonUtility.ToJson(settings,true));
                if(File.Exists(settingsPath))File.Replace(temp,settingsPath,null);else File.Move(temp,settingsPath);
            }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException)
            {Notice("Réglages non enregistrés",true);}
        }
        void OptionsPanel()
        {
            Panel("RÉGLAGES","Options",858,706);
            float x=X-388,y=Y-246;
            void Slider(string label,ref float value,float low,float high,float offset,string view)
            {
                Text(label,x,y+offset,239,47,19,milk,1);
                value=GUI.HorizontalSlider(R(x+244,y+offset+17,401,26),value,low,high);
                Right(view,x+652,y+offset,117,47,18,yellow);
            }
            Slider("Champ de vision",ref fov,55,95,0,$"{fov:0}°");
            Slider("Sensibilité",ref sensitivity,.55f,5,57,$"{sensitivity:0.0}");
            Slider("Volume",ref gain,0,1,114,$"{gain*100:0} %");
            FieldLabel("RENDU",x,y+187);
            FieldLabel("IMAGES PAR SECONDE",x+430,y+187);
            string[] graphic={"Léger","Équilibré","Élevé"};
            for(int i=0;i<3;i++)if(Button(graphic[i],x+i*135,y+225,128,47,detail==i,17))detail=i;
            for(int i=0;i<caps.Length;i++)if(Button(caps[i].ToString(),x+430+i*88,y+225,80,47,rate==i,17))rate=i;
            if(Button(markers?"Repères activés":"Repères désactivés",x,y+311,378,55))markers=!markers;
            if(Button(full?"Plein écran":"Mode fenêtré",x+394,y+311,380,55))full=!full;
            if(Button(bob?"Mouvement de marche":"Caméra stabilisée",x,y+379,378,55))bob=!bob;
            if(Button(invertY?"Axe vertical inversé":"Axe vertical normal",x+394,y+379,380,55))invertY=!invertY;
            if(Button("Annuler",x,y+491,225,60)) Back();
            if(Button("Appliquer et revenir",x+240,y+491,534,60,true)) {OptionsSave();Back();}
        }
    }
}
