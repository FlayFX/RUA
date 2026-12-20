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
            public int detail=2, rate=1, art=ArtPass.Default;
            public int scale,reach,antialias,shadows;
            public bool blur=true,contacts=true,lights=true,halos=true,background=true;
            public float ambience=1,exposure;
        }
        const float MinFov=55,MaxFov=110;
        static readonly int[] caps={60,90,120,144};
        int detail=2,rate=1,renderPct=100,shadowReach=65,aaMode=2,shadeMode=2;
        float ambience=1,exposure;
        bool menuBlur=true,useContacts=true,streetLights=true,halos=true,quietBackground=true;
        Config savedSettings;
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
            ReadConfig(options);
        }
        void ReadConfig(Config options)
        {
            fov=World.Finite(options.fov)?Mathf.Clamp(options.fov,MinFov,MaxFov):72;
            sensitivity=World.Finite(options.sensitivity)?Mathf.Clamp(options.sensitivity,.55f,5):2.15f;
            gain=World.Finite(options.gain)?Mathf.Clamp01(options.gain):.72f;
            markers=options.markers; bob=options.bob; invertY=options.invertY;
            if(!scenery)ArtPass.Select(options.art);
            full=options.full;rate=Mathf.Clamp(options.rate,0,3);
            Preset(Mathf.Clamp(options.detail,0,3));
            if(options.scale>=60 && options.scale<=120)
            {
                renderPct=options.scale;shadowReach=Mathf.Clamp(options.reach,15,100);
                aaMode=Mathf.Clamp(options.antialias,0,3);shadeMode=Mathf.Clamp(options.shadows,0,2);
                menuBlur=options.blur;useContacts=options.contacts;streetLights=options.lights;halos=options.halos;
                if(options.detail==4)detail=4;
            }
            ambience=World.Finite(options.ambience)?Mathf.Clamp01(options.ambience):1;
            exposure=World.Finite(options.exposure)?Mathf.Clamp(options.exposure,-.65f,.65f):0;
            quietBackground=options.background;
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
            PreviewSettings();
        }
        void PreviewSettings()
        {
            if(display)
            {
                display.renderScale=renderPct/100f;
                display.shadowDistance=shadeMode==0?0:shadowReach;
            }
            var rendering=cam.GetUniversalAdditionalCameraData();
            rendering.antialiasing=aaMode==0?AntialiasingMode.None:aaMode==1?
                AntialiasingMode.FastApproximateAntialiasing:AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            rendering.antialiasingQuality=aaMode==3?AntialiasingQuality.High:AntialiasingQuality.Medium;
            sun.shadows=shadeMode==0?LightShadows.None:shadeMode==1?LightShadows.Hard:LightShadows.Soft;
            Grade();
        }
        Config CurrentConfig()=>new Config
        {
            fov=fov,sensitivity=sensitivity,gain=gain,markers=markers,bob=bob,invertY=invertY,
            full=full,detail=detail,rate=rate,art=ArtPass.Level,scale=renderPct,reach=shadowReach,
            antialias=aaMode,shadows=shadeMode,blur=menuBlur,contacts=useContacts,lights=streetLights,
            halos=halos,ambience=ambience,exposure=exposure,background=quietBackground
        };
        void StartSettings()
        {
            savedSettings=CurrentConfig();settingsTab=2;settingRow=2;
        }
        void CancelSettings()
        {
            if(savedSettings==null)return;
            ReadConfig(savedSettings);
            queuedStyle=-1;
            if(ArtPass.Level!=savedSettings.art)SelectStyle(savedSettings.art);
            PreviewSettings();
        }
        void Preset(int p)
        {
            detail=p;
            renderPct=p switch {0=>73,1=>88,2=>100,_=>115};
            shadowReach=p switch {0=>26,1=>42,2=>65,_=>90};
            aaMode=p==0?1:p==1?2:3;
            shadeMode=p==0?1:2;
            useContacts=streetLights=halos=menuBlur=p!=0;
        }
        void OptionsSave()
        {
            ApplyDisplay();
            var settings=CurrentConfig();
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
    }
}
