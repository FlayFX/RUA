using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Préférence de ce PC uniquement. F9 change le mobilier graphique sans
        // recharger la scène ou altérer les commandes et les données de la partie.
        static int uiStyle;
        static readonly string[] UiNames={"Signal","Acier","Carbone","Minuit","Transit"};
        static readonly int[] UiInks={0xdaff58,0x87dff8,0xffaa55,0xfff7e5,0xff7874};
        static readonly int[] UiBases={0x121715,0x0b1720,0x1d1b1a,0x14151a,0x150e15};
        static Color amber=>C(UiInks[uiStyle]);
        static Color UiBase=>C(UiBases[uiStyle]);
        static float UiRadius=>uiStyle==3?9:uiStyle==0?3:0;
        void SwitchInterface(int by)
        {
            uiStyle=(uiStyle+UiNames.Length+by)%UiNames.Length;
            if(!automated){PlayerPrefs.SetInt("rua.ui",uiStyle);PlayerPrefs.Save();}
            if(InWorld)Notice("Interface   /   "+UiNames[uiStyle]);
            Sound(0);
        }
        void StyleControl(float x,float y)
        {
            if(Button("",x,y,246,40))SwitchInterface(1);
            Block(x+12,y+9,31,22,amber,2);
            Mid("F9",x+12,y+9,31,22,13,dark,2);
            Text(UiNames[uiStyle],x+55,y,100,40,15,milk,2);
            for(int i=0;i<5;i++)
                Block(x+158+i*15,y+18,11,4,i==uiStyle?amber:A(milk,.26f),2);
        }
        static void Corners(float x,float y,float w,float h,Color c,float length=9)
        {
            for(int k=0;k<4;k++)
            {
                float u=(k&1)==0?x:x+w-1,v=k<2?y:y+h-1;
                Block((k&1)==0?u:u-length+1,v,length,1,c);
                Block(u,k<2?v:v-length+1,1,length,c);
            }
        }
        void ButtonSurface(Rect r,bool main,bool hot,bool on,bool danger)
        {
            var accent=danger?coral:amber;
            var baseColor=!on?A(milk,.043f):main?accent:danger?A(coral,hot?.27f:.10f):A(milk,hot?.22f:.10f);
            if(hot&&main)baseColor=Color.Lerp(baseColor,milk,.23f);
            float x=r.x,y=r.y,w=r.width,h=r.height;
            if(uiStyle==4&&w>64)
            {
                Slant(x,y,w,h,baseColor,6);
                if(hot||main)Slant(x-2,y,9,h,accent,6);
                return;
            }
            Block(x,y,w,h,baseColor,UiRadius);
            if(on&&!main&&uiStyle!=2)
                Border(x,y,w,h,hot?accent:A(milk,.21f),UiRadius,hot?1.5f:1);
            if(!on)return;
            if(uiStyle==1)Corners(x,y,w,h,main?dark:hot?accent:muted,6);
            if(uiStyle==2)Block(x,y+h-2,w,2,hot?milk:main?A(dark,.6f):accent);
            if(uiStyle==0&&hot&&!main)Block(x,y+6,3,h-12,accent);
        }
        void InterfaceRow(string title,int i,float x,float y,bool enabled,bool hot)
        {
            var ink=enabled?milk:edge;
            string label=page==Page.Home?title.ToUpperInvariant():title;
            switch(uiStyle)
            {
                case 0:
                    Block(x,y,319,41,A(UiBase,hot?.92f:.41f),3);
                    if(hot)
                    {
                        Border(x,y,319,41,amber,3,1.8f);
                        Block(x,y+10,4,21,amber);
                        Text(">",x+286,y,24,41,22,amber,2);
                    }
                    Text(label,x+17,y,270,41,18,hot?amber:ink,2);
                    break;
                case 1:
                    Block(x,y,319,41,A(UiBase,.78f));
                    if(hot)Corners(x,y,319,41,amber,11);
                    Mid("0"+(i+1),x+7,y,32,41,13,hot?amber:muted,2);
                    Block(x+45,y+10,1,21,A(ink,.28f));
                    Text(label,x+57,y,255,41,17,hot?amber:ink,2);
                    break;
                case 2:
                    if(hot)Block(x,y,319,41,amber);
                    else Block(x,y+41,319,1,A(ink,.28f));
                    Text(label,x+12,y,272,41,18,hot?dark:ink,2);
                    if(hot)for(int k=0;k<3;k++)Slant(x+275+k*9,y+10,12,21,dark,7);
                    break;
                case 3:
                    Block(x,y,319,41,hot?amber:A(UiBase,.46f),10);
                    Mid(label,x+7,y,305,41,18,hot?dark:ink,2);
                    break;
                default:
                    Slant(x,y,319,41,hot?amber:A(UiBase,.56f));
                    if(hot)Slant(x-11,y,15,41,amber,10);
                    Text(label,x+20,y,285,41,19,hot?dark:ink,2);
                    break;
            }
        }
        void SlotSurface(float x,float y,float s,bool bag,bool chosen,bool hot,bool armed,bool full)
        {
            Color c=chosen?amber:hot?milk:armed?A(amber,.82f):A(milk,.17f);
            Block(x,y,s,s,A(UiBase,bag?.79f:chosen?.6f:full?.44f:.29f),UiRadius);
            if(uiStyle==1)Corners(x,y,s,s,c,chosen?13:7);
            else if(uiStyle==2)
                Block(x,y+s-2,s,2,c);
            else if(bag||chosen)Border(x,y,s,s,c,UiRadius,chosen||armed?1.8f:1);
            if(uiStyle==4&&chosen)Slant(x-3,y+2,9,14,amber,4);
            if(uiStyle==0&&chosen)Block(x+s*.33f,y,s*.34f,2,amber);
        }
    }
}
