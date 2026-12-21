using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        int settingsTab, settingRow;
        enum Setting { Sensitivity, Reverse, Bob, Markers, Screen, Frames, Fov,
            Shadows, Reach, Contacts, Lights, Halos, Style, AA, Scale, Blur, Exposure,
            Volume, Ambient, Background }
        static readonly string[] tabs={"Jeu","Affichage","Graphismes","Son","Touches"};
        static readonly string[] presets={"Fluide","Équilibré","Beau","Très beau","Perso"};
        static readonly string[] shadowLabels={"Non","Nettes","Douces"};
        static readonly string[] aaLabels={"Non","FXAA","SMAA","SMAA +"};
        static readonly Setting[][] groups={
            new[]{Setting.Sensitivity,Setting.Reverse,Setting.Bob,Setting.Markers},
            new[]{Setting.Screen,Setting.Frames,Setting.Fov},
            new[]{Setting.Shadows,Setting.Reach,Setting.Contacts,Setting.Lights,Setting.Halos,
                Setting.Style,Setting.AA,Setting.Scale,Setting.Blur,Setting.Exposure},
            new[]{Setting.Volume,Setting.Ambient,Setting.Background},
            new Setting[0]
        };
        static readonly (string name,string hint)[] descriptions={
            ("Sensibilité","Vitesse de rotation de la caméra à la souris."),
            ("Inverser l’axe vertical","Glisse la souris vers le haut pour regarder en bas."),
            ("Balancement","Léger mouvement de la caméra pendant la marche."),
            ("Repères sur la carte","Affiche les lieux et tes partenaires. Le guidage reste visible."),
            ("Plein écran","Le mode d’affichage change quand tu valides avec Terminé."),
            ("Images par seconde","Limite de rendu appliquée à la validation."),
            ("Champ de vision (FOV)","De 55° à 110°. En jeu, utilise + ou - du pavé numérique."),
            ("Ombres","Choisis des ombres nettes ou des contours plus doux."),
            ("Distance des ombres","Les ombres du soleil disparaissent au-delà de cette distance."),
            ("Ombres de contact","Ombres douces au pied des personnages, de la table et des chaises."),
            ("Lumières de la ville","Éclaire les rues et les vitrines à la tombée du jour."),
            ("Halos lumineux","Adoucit les contours des sources de lumière intense."),
            ("Style du quartier","Compare les cinq styles et le rendu d’origine. En jeu, utilise F7."),
            ("Anticrénelage","Lisse les bords des objets. SMAA + donne la meilleure qualité."),
            ("Échelle de rendu","Change la définition de la scène en gardant les textes nets."),
            ("Flou derrière les menus","Adoucit le décor derrière les paramètres et la pause."),
            ("Exposition","Éclaircit ou assombrit le monde sans modifier les menus."),
            ("Volume général","Tous les sons du jeu, y compris les actions et les menus."),
            ("Ambiance","Bruits du quartier, vie de la rue et ambiance intérieure."),
            ("Atténuer en arrière-plan","Baisse le son quand tu passes dans une autre fenêtre.")
        };
        void SelectTab(int index)
        {
            settingsTab=(index+tabs.Length)%tabs.Length;
            settingRow=0;
            GUIFocusReset=true;
        }
        void CommitSettings()
        {
            if(queuedStyle>=0){SelectStyle(queuedStyle);queuedStyle=-1;}
            OptionsSave();
            To(back);
        }
        void SettingsCommands()
        {
            if(!Input.anyKeyDown)return;
            menuKeys=true;
            if(Key(KeyCode.Tab))SelectTab(settingsTab+(Down(KeyCode.LeftShift,KeyCode.RightShift)?-1:1));
            if(Key(KeyCode.Return)||Key(KeyCode.KeypadEnter)){CommitSettings();return;}
            var rows=groups[settingsTab];
            if(rows.Length==0)return;
            int step=Key(KeyCode.UpArrow)?-1:Key(KeyCode.DownArrow)?1:0;
            settingRow=(settingRow+step+rows.Length)%rows.Length;
            int change=Key(KeyCode.LeftArrow)?-1:Key(KeyCode.RightArrow)||Key(KeyCode.Space)?1:0;
            if(change!=0)Change(rows[settingRow],change);
        }
        void Change(Setting key,int direction)
        {
            switch(key)
            {
                case Setting.Reverse:invertY=!invertY;break;
                case Setting.Bob:bob=!bob;break;
                case Setting.Markers:markers=!markers;break;
                case Setting.Screen:full=!full;break;
                case Setting.Frames:rate=(rate+direction+caps.Length)%caps.Length;break;
                case Setting.Shadows:shadeMode=(shadeMode+direction+3)%3;break;
                case Setting.Contacts:useContacts=!useContacts;break;
                case Setting.Lights:streetLights=!streetLights;break;
                case Setting.Halos:halos=!halos;break;
                case Setting.Style:queuedStyle=ArtPass.Next(direction);break;
                case Setting.AA:aaMode=(aaMode+direction+4)%4;break;
                case Setting.Blur:menuBlur=!menuBlur;break;
                case Setting.Background:quietBackground=!quietBackground;break;
                default:
                    var (value,min,max,step)=RangeOf(key);
                    SetNumber(key,Mathf.Clamp(value+step*direction,min,max));
                    return;
            }
            RefreshSetting(key);
        }
        void RefreshSetting(Setting key)
        {
            if(settingsTab==2 && key!=Setting.Style && key!=Setting.Exposure)
            {
                detail=4;
                PreviewSettings();
            }
        }
        (float value,float min,float max,float step) RangeOf(Setting key) => key switch {
            Setting.Sensitivity=>(sensitivity,.55f,5,.05f),Setting.Fov=>(fov,MinFov,MaxFov,1),
            Setting.Reach=>(shadowReach,15,100,1),Setting.Scale=>(renderPct,60,120,1),
            Setting.Exposure=>(exposure,-.65f,.65f,.05f),Setting.Volume=>(gain,0,1,.01f),
            Setting.Ambient=>(ambience,0,1,.01f),_=>(0,0,0,0)
        };
        void SetNumber(Setting key,float value)
        {
            switch(key)
            {
                case Setting.Sensitivity:sensitivity=value;break;
                case Setting.Fov:fov=value;break;
                case Setting.Reach:shadowReach=Mathf.RoundToInt(value);break;
                case Setting.Scale:renderPct=Mathf.RoundToInt(value);break;
                case Setting.Exposure:exposure=value;Grade();break;
                case Setting.Volume:gain=value;break;
                case Setting.Ambient:ambience=value;break;
            }
            RefreshSetting(key);
        }
        bool? SwitchValue(Setting key) => key switch {
            Setting.Reverse=>invertY,Setting.Bob=>bob,Setting.Markers=>markers,
            Setting.Screen=>full,Setting.Contacts=>useContacts,Setting.Lights=>streetLights,
            Setting.Halos=>halos,Setting.Blur=>menuBlur,Setting.Background=>quietBackground,_=>null
        };
        string ValueLabel(Setting key) => key switch {
            Setting.Sensitivity=>sensitivity.ToString("0.00"),Setting.Fov=>Mathf.RoundToInt(fov)+"°",
            Setting.Frames=>caps[rate]+" FPS",Setting.Shadows=>shadowLabels[shadeMode],
            Setting.Reach=>shadowReach+" m",Setting.Scale=>renderPct+" %",
            Setting.Exposure=>exposure.ToString("+0.00;-0.00;0.00"),
            Setting.Volume=>Mathf.RoundToInt(100*gain)+" %",Setting.Ambient=>Mathf.RoundToInt(100*ambience)+" %",
            Setting.Style=>ArtPass.Names[ArtPass.Level],Setting.AA=>aaLabels[aaMode],_=>""
        };
        void SettingRow(Setting key,int row,float x,float y)
        {
            var e=Event.current;
            Rect rect=R(x,y,315,36);
            bool hover=rect.Contains(e.mousePosition);
            if(!menuKeys && hover)settingRow=row;
            bool selected=settingRow==row;
            if(selected)
            {
                if(uiStyle==4)Slant(x-3,y+9,10,18,amber,6);
                else if(uiStyle==1)Corners(x,y+2,315,32,amber);
                else if(uiStyle==3)Block(x,y+2,315,32,A(amber,.13f),7);
                else Block(x,y+8,3,20,amber);
            }
            Block(x,y+35,315,1,A(milk,.14f));
            DisplayType(descriptions[(int)key].name,x+14,y,197,36,15,milk);
            var (value,min,max,step)=RangeOf(key);
            var toggle=SwitchValue(key);
            Color ink=selected?amber:milk;
            if(toggle.HasValue)
            {
                bool on=toggle.Value;
                bool rounded=uiStyle==0||uiStyle==3;
                Block(x+285,y+11,27,14,on?amber:A(milk,.21f),rounded?7:1);
                Block(x+(on?300:287),y+13,10,10,on?dark:milk,rounded?5:0);
                DisplayType(on?"Oui":"Non",x+227,y,50,36,15,on?ink:muted,TextAnchor.MiddleRight);
            }
            else DisplayType(ValueLabel(key),x+177,y,135,36,15,ink,TextAnchor.MiddleRight);
            if(step!=0)
            {
                float next=Slider(x+184,y+8,76,value,min,max);
                if(!Mathf.Approximately(next,value))SetNumber(key,Mathf.Round(next/step)*step);
                return;
            }
            if(Hit(rect,row)){Change(key,1);Sound(0);}
        }
        void QualityBar()
        {
            DisplayType("Préréglage",64,162,78,33,14,muted);
            float x=134;
            for(int i=0;i<presets.Length;i++)
            {
                float w=i==1||i==3?105:79;
                var r=R(x+4,162,w-7,33);
                bool active=i==detail,hot=r.Contains(Event.current.mousePosition);
                if(uiStyle==4)Slant(x,162,w,33,active?amber:A(milk,hot?.24f:.14f),9);
                else ButtonSurface(r,active,hot,true,false);
                Mid(presets[i],x,161,w,33,14,active?dark:milk,2);
                if(Hit(r,i))
                {
                    if(i<4)Preset(i);else detail=4;
                    Sound(0);PreviewSettings();
                }
                x+=w-3;
            }
        }
        void KeyList()
        {
            for(int i=0;i<commands.Length;i++)
            {
                float y=164+i*38;
                DisplayType(commands[i],76,y,333,37,16,milk);
                float right=715;
                string[] keys=commandKeys[i];
                for(int k=keys.Length-1;k>=0;k--)
                {
                    string key=keys[k];
                    float w=TextWidth(key,12,1)+15;
                    right-=w;
                    if(key=="ou"||key=="à")Mid(key,right,y+6,w,24,12,muted);
                    else Keycap(key,right,y+6,w);
                    right-=5;
                }
                Block(64,y+37,660,1,A(milk,.13f));
            }
        }
        void OptionsPanel()
        {
            var e=Event.current;
            if((previousPointer-e.mousePosition).sqrMagnitude>1 || e.isMouse)menuKeys=false;
            previousPointer=e.mousePosition;
            MenuHeading("Paramètres");
            float x=64;
            for(int i=0;i<tabs.Length;i++)
            {
                float w=Mathf.Ceil(TextWidth(tabs[i],19,2)*.86f)+2;
                var tab=R(x-5,110,w+10,36);
                bool on=i==settingsTab;
                DisplayType(tabs[i],x,109,w+3,36,19,on||tab.Contains(e.mousePosition)?milk:edge);
                if(on)
                {
                    if(uiStyle==4)Slant(x-1,141,w,4,amber,2);
                    else if(uiStyle==1)Corners(x-4,112,w+9,30,amber,6);
                    else Block(x,141,w,uiStyle==3?2:3,amber,UiRadius>0?1:0);
                }
                if(Hit(tab,i)){SelectTab(i);Sound(0);}
                x+=w+23;
            }
            bool graphics=settingsTab==2;
            if(graphics)QualityBar();
            if(settingsTab==4)KeyList();
            else
            {
                var rows=groups[settingsTab];
                for(int i=0;i<rows.Length;i++)
                    SettingRow(rows[i],i,64+(i/5)*346,(graphics?211:169)+(i%5)*36);
                float y=graphics?414:189+36*rows.Length;
                var (label,help)=descriptions[(int)rows[settingRow]];
                DisplayType(label,64,y,235,30,16,milk);
                x=TextWidth(label,16,2)*.86f+76;
                DisplayType(help,x,y,804-x,30,14,muted);
                if(graphics)
                {
                    float tip=width-217;
                    Slant(tip,height-179,192,36,milk,10);
                    Dot(tip+21,height-161,3,dark);
                    Text("Aperçu en direct",tip+35,height-179,150,36,15,dark,2);
                }
            }
            x=64;
            if(settingsTab!=4){MenuHint("↑ ↓","Choisir",ref x);MenuHint("← →","Changer",ref x);}
            MenuHint("Tab","Onglet",ref x);MenuHint("Échap","Retour",ref x);
            if(Button("Par défaut",width-293,height-73,119,40,false,16))
            {
                ReadConfig(new Config());queuedStyle=ArtPass.Default;
                PreviewSettings();
            }
            if(Button("Terminé",width-164,height-73,100,40,true,16))CommitSettings();
        }
    }
}
