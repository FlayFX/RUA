using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        bool Cover => page==Page.Home || page==Page.Credits;
        bool Inspecting => page==Page.Inventory || page==Page.Rack;
        bool FullMenu => Cover || page==Page.Options || page==Page.Pause;
        Material cashArt;
        Texture2D coverStill;
        bool checkedVeil;
        RenderTexture coverFrame;
        float coverTime;
        Material veil;
        RenderTexture sceneFrame, smallFrame, menuFrame;
        int menuChoice;
        bool menuKeys;

        // One camera and one live image. Blur the reduced copy on the left only.
        void PrepareVeil()
        {
            if(!Cover && coverFrame){Destroy(coverFrame);coverFrame=null;}
            if((!FullMenu && !Inspecting) || clean || Cover)
            {
                if(sceneFrame)ReleaseFrames();
                return;
            }
            if(!checkedVeil)
            {
                checkedVeil=true;
                var shader=Resources.Load<Shader>("MenuVeil");
                if(shader)veil=new Material(shader);
            }
            int w=Mathf.Max(4,Screen.width),h=Mathf.Max(4,Screen.height);
            if(!sceneFrame || sceneFrame.width!=w || sceneFrame.height!=h)
            {
                ReleaseFrames();
                sceneFrame=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32)
                {name="Vue du quartier",filterMode=FilterMode.Trilinear,useMipMap=true,autoGenerateMips=true};
                smallFrame=new RenderTexture(Mathf.Max(1,w/14),Mathf.Max(1,h/14),0,RenderTextureFormat.ARGB32)
                {name="Flou du menu",wrapMode=TextureWrapMode.Clamp};
                menuFrame=new RenderTexture(w,h,0,RenderTextureFormat.ARGB32){name="Fond du menu"};
            }
            cam.targetTexture=sceneFrame;
        }
        void ReleaseFrames()
        {
            if(cam&&cam.targetTexture==sceneFrame)cam.targetTexture=null;
            if(sceneFrame)Destroy(sceneFrame);
            if(menuFrame)Destroy(menuFrame);
            if(smallFrame)Destroy(smallFrame);
            sceneFrame=smallFrame=menuFrame=null;
        }
        void ReleaseVeil()
        {
            ReleaseFrames();
            if(veil)Destroy(veil);
            if(cashArt)Destroy(cashArt);
            if(coverStill)Destroy(coverStill);
            if(coverFrame)Destroy(coverFrame);
        }
        void CoverArt()
        {
            if(!cashArt&&!coverStill)
            {
                var shader=Resources.Load<Shader>("RuaCash");
                if(shader)cashArt=new Material(shader);
                else
                {
                    coverStill=new Texture2D(2,2,TextureFormat.RGB24,false);
                    coverStill.LoadImage(System.IO.File.ReadAllBytes(System.IO.Path.Combine(Application.streamingAssetsPath,"RuaCash.png")),true);
                }
            }
            if(coverStill)
            {
                Block(0,0,width,height,dark);
                float w0=height*16/9;
                GUI.DrawTexture(R(width-w0,0,w0,height),coverStill,ScaleMode.StretchToFill,false);
                if(width<w0)Block(0,0,width,height,A(Color.black,.22f));
                return;
            }
            int w=Mathf.Min(Screen.width,1920);
            int h=Mathf.Max(1,Mathf.RoundToInt(w*height/width));
            if(!coverFrame||coverFrame.width!=w||coverFrame.height!=h)
            {
                if(coverFrame)Destroy(coverFrame);
                coverFrame=new RenderTexture(w,h,0,RenderTextureFormat.ARGB32){name="RUA · Couverture"};
                coverTime=-1;
            }
            float now=Time.unscaledTime;
            if(now>=coverTime || !coverFrame.IsCreated())
            {
                var previous=RenderTexture.active;
                try
                {
                    cashArt.SetFloat("_Aspect",width/height);
                    cashArt.SetFloat("_Phase",automated?0:now);
                    Graphics.Blit(null,coverFrame,cashArt,0);
                }
                finally{RenderTexture.active=previous;}
                coverTime=now+.1f;
            }
            GUI.DrawTexture(R(0,0,width,height),coverFrame,ScaleMode.StretchToFill,false);
        }
        void DrawVeil()
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(Cover){CoverArt();return;}
            if(!sceneFrame||cam.targetTexture!=sceneFrame)
            {
                Block(0,0,width*.64f,height,A(dark,.87f));
                return;
            }
            if(!veil)
            {
                DrawSoftPanel();
                return;
            }
            var activeTarget=RenderTexture.active;
            try
            {
                if(menuBlur)Graphics.Blit(sceneFrame,smallFrame);
                veil.SetTexture("_Soft",menuBlur?smallFrame:sceneFrame);
                veil.SetFloat("_Blur",menuBlur?1:0);
                veil.SetFloat("_Bag",Inspecting?1:0);
                veil.SetFloat("_Fade",page==Page.Options?Mathf.Max(.45f,706/width):.29f);
                Graphics.Blit(sceneFrame,menuFrame,veil);
            }
            finally {RenderTexture.active=activeTarget;}
            GUI.DrawTexture(R(0,0,width,height),menuFrame,ScaleMode.StretchToFill,false);
        }

        // Variante sans matériau dédié pour les lecteurs antérieurs.
        void DrawSoftPanel()
        {
            var old=RenderTexture.active;
            try{if(menuBlur)Graphics.Blit(sceneFrame,smallFrame);}
            finally{RenderTexture.active=old;}
            Texture wash=menuBlur?smallFrame:sceneFrame;
            if(Inspecting)
            {
                GUI.DrawTexture(R(0,0,width,height),wash,ScaleMode.StretchToFill,false);
                Block(0,0,width,height,A(dark,.18f));
                return;
            }
            GUI.DrawTexture(R(0,0,width,height),sceneFrame,ScaleMode.StretchToFill,false);
            float start=page==Page.Options?705:409;
            float falloff=Mathf.Min(width-start,width*.31f);
            GUI.DrawTextureWithTexCoords(R(0,0,start,height),wash,R(0,0,start/width,1));
            Block(0,0,start,height,A(dark,.84f));
            Color previous=GUI.color;
            for(int i=0;i<96;i++)
            {
                float alpha=1-Mathf.SmoothStep(0,1,i/96f);
                float x=Mathf.Round((start+falloff*i/96)/1f*unit)/unit;
                float w=Mathf.Round((start+falloff*(i+1)/96)*unit)/unit-x;
                GUI.color=A(Color.white,alpha);
                GUI.DrawTextureWithTexCoords(R(x,0,w,height),wash,R(x/width,0,w/width,1));
                GUI.color=previous;
                Block(x,0,w,height,A(dark,alpha*.84f));
            }
        }

        // Les titres et les libellés reprennent une graisse compacte et un léger relief.
        void DisplayType(string title,float x,float y,float w,float h,int size,Color ink,
                         TextAnchor alignment=TextAnchor.MiddleLeft,float squeeze=.86f)
        {
            if(Event.current.type!=EventType.Repaint)return;
            var old=GUI.matrix;
            GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y),Quaternion.identity,V(squeeze,1,1));
            Text(title,1,1.5f,w/squeeze,h,size,A(Color.black,.52f),2,alignment);
            Text(title,0,0,w/squeeze,h,size,ink,2,alignment);
            GUI.matrix=old;
        }
        static void Slant(float x,float y,float w,float h,Color ink,float lean=10)
        {
            var old=GUI.matrix;
            Matrix4x4 m=Matrix4x4.identity;
            m.m01=-lean/h;m.m03=x+lean;m.m13=y;
            GUI.matrix=old*m;
            Block(0,0,w-lean,h,ink);
            GUI.matrix=old;
        }
        void MenuHeading(string title)
        {
            DisplayType(title,62,36,720,76,52,milk);
            string status=!Running?"MENU PRINCIPAL":party.Hosting||party.Visiting?"PARTIE EN COURS":"PARTIE EN PAUSE";
            float x=width-64;
            Dot(x-TextWidth(status,14,2)*.86f-13,45,4,amber);
            DisplayType(status,x-198,30,198,30,14,milk,TextAnchor.MiddleRight);
        }
        void MenuHint(string key,string caption,ref float x)
        {
            float w=TextWidth(key,13,2)+15, y=height-62;
            Block(x,y,w,23,A(milk,.9f),3);
            if(key=="↑ ↓"||key=="← →")
            {
                for(int i=0;i<2;i++)
                {
                    float cx=x+w*.5f+(i==0?-7:7),cy=y+11;
                    Tilt(45+180*i+(key=="← →"?-90:0),new Vector2(cx,cy),()=>{
                        Block(cx-3,cy-3,8,2,dark);
                        Block(cx-3,cy-3,2,8,dark);
                    });
                }
            }
            else Mid(key,x,y,w,23,13,dark,2);
            x+=w+7;
            DisplayType(caption,x,y-2,113,27,14,muted);
            x+=TextWidth(caption,14,2)*.86f+20;
        }

        void MenuCommands()
        {
            if(page==Page.Options){SettingsCommands();return;}
            if(page==Page.Credits){if(Key(KeyCode.Return))Back();return;}
            int step=Key(KeyCode.UpArrow)?-1:Key(KeyCode.DownArrow)?1:0;
            if(step!=0)
            {
                int count=page==Page.Home?startLabels.Length:pauseLabels.Length;
                menuKeys=true;
                do menuChoice=(menuChoice+count+step)%count; while(!MenuEnabled(menuChoice));
            }
            if(Key(KeyCode.Return)||Key(KeyCode.KeypadEnter))RunMenu(menuChoice);
        }
        bool MenuEnabled(int n) => page!=Page.Pause ||
            !((n==3||n==4)&&party.Visiting || n==5&&Self.seated);
        void RunMenu(int n)
        {
            if(!MenuEnabled(n))return;
            Sound(0);
            if(page==Page.Home)
            {
                switch(n)
                {
                    case 0: Begin(latest);break;
                    case 1: To(Page.Worlds);break;
                    case 2: To(Page.Invite);break;
                    case 3: To(Page.Options);break;
                    case 4: To(Page.Credits);break;
                    case 5: Application.Quit();break;
                }
            }
            else if(page==Page.Pause)
            {
                switch(n)
                {
                    case 0: To(Page.None);break;
                    case 1: To(Page.Guide);break;
                    case 2: To(Page.Options);break;
                    case 3: To(Page.Invite);break;
                    case 4: Save();break;
                    case 5:
                        if(Waiting("roof"))break;
                        if(party.Visiting && world.VisitZone(player.position)!=0)Act("walk",point:Station.Park,angle:180);
                        Warp(world.loft?Station.Park:V(-6,.06f,-3.35f),180);
                        pitch=4;wish=Vector3.zero;
                        To(Page.None);
                        break;
                    case 6: QuitWorld();break;
                }
            }
        }
        static readonly string[] startLabels={"Nouvelle partie","Mes mondes","Rejoindre en local","Paramètres","Crédits","Quitter"};
        static readonly string[] pauseLabels={"Reprendre","Commandes","Paramètres","Coopération locale","Sauvegarder","Retour à l’entrée","Menu principal"};
        Vector2 previousPointer;
        void MenuList(string[] labels,float top)
        {
            float x=64;
            if(uiStyle==1)
            {
                Block(43,top-16,361,labels.Length*47+26,A(UiBase,.7f));
                Corners(43,top-16,361,labels.Length*47+26,A(amber,.68f),17);
            }
            var e=Event.current;
            if((previousPointer-e.mousePosition).sqrMagnitude>1 || e.isMouse)menuKeys=false;
            previousPointer=e.mousePosition;
            for(int i=0;i<labels.Length;i++)
            {
                float y=top+i*47;
                x=uiStyle==4?105-i*7:64;
                var r=R(x,y,319,41);
                bool enabled=MenuEnabled(i);
                if(!menuKeys && enabled && r.Contains(e.mousePosition))menuChoice=i;
                bool hot=enabled && i==menuChoice;
                string title=labels[i];
                if(page==Page.Home && i==0 && latest>0)title="Continuer";
                if(page==Page.Pause && world.loft && i==5)title="Retour au parc";
                if(page==Page.Pause && party.Visiting && i==4)title="Sauvegarde par l’hôte";
                InterfaceRow(title,i,x,y,enabled,hot);
                if(enabled && Hit(r,i)){RunMenu(i);return;}
            }
        }
        void Landing()
        {
            if(uiStyle==3)
            {
                Block(37,Y-180,373,473,A(UiBase,.78f),18);
                DisplayType("RUA",64,Y-167,319,102,95,milk,TextAnchor.MiddleCenter,1.09f);
                Mid("v"+Application.version,64,Y-87,319,36,18,amber,2);
            }
            else
            {
                bool tilt=uiStyle==4;
                if(uiStyle==2)
                {
                    Block(64,Y-62,317,2,amber);
                    for(int i=0;i<3;i++)Slant(315+23*i,Y-128,28,52,amber,16);
                }
                if(tilt)Slant(86,Y-151,24,77,amber,13);
                DisplayType("RUA",tilt?119:59,Y-179,370,111,104,uiStyle==2?amber:milk,TextAnchor.MiddleLeft,1.06f);
                DisplayType("v"+Application.version,uiStyle==2?300:tilt?115:66,Y-85,211,25,17,amber);
            }
            MenuList(startLabels,Y-23);
            StyleControl(width-310,height-73);
        }
        void Credits()
        {
            DisplayType("Crédits",62,Y-167,460,78,54,milk);
            DisplayType("Direction créative",64,Y-62,390,26,17,mint);
            Text("Tiago",64,Y-38,280,40,25,milk,2);
            DisplayType("Typographie",64,Y+27,390,26,17,mint);
            Text("Courier Prime",64,Y+51,390,32,19,milk,1);
            Text("The Courier Prime Project Authors",64,Y+80,390,30,15,muted);
            if(Button("Retour",64,Y+145,150,40))Back();
        }
        void PausePanel()
        {
            MenuHeading("Pause");
            Kicker(world.title+"   /   Jour "+world.day+"   /   "+world.Clock,66,125,506,amber);
            MenuList(pauseLabels,177);
            float x=64;MenuHint("↑ ↓","Choisir",ref x);MenuHint("Entrée","Valider",ref x);MenuHint("Échap","Reprendre",ref x);
            StyleControl(width-310,height-122);
            if(Button("F7    ·    "+StyleName,width-310,height-73,246,40))queuedStyle=ArtPass.Next(1);
        }
    }
}
