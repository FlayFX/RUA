using UnityEngine;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Depuis la rue, +Z vers le guichet. Seul le hall est visitable.
        void CommissariatOuvert(CityPlan.Lot lot)
        {
            const int marine=0x1e3750, acier=0x49555c, alu=0x9da9ae, craie=0xdeddd1,
                pierre=0xbab5a7, bois=0xb5875c, chant=0x835738, bleu=0x387a98, nuit=0x202c33,
                papier=0xf9f4e7, vert=0x6caa9b, ocre=0xd5904e;
            float half=lot.w*.5f;
            void Mur(float x,float y,float z,float l,float h,float p,int ton)
            {
                B(x,y,z,l,h,p,ton);
                Solid(x,y,z,l,h,p);
            }
            void Vitre(float x0,float x1,float bas,float haut,float z)
            {
                if(!shopGlass)return;
                var a=V(x0,bas,z);var b=V(x0,haut,z);
                var c=V(x1,haut,z);var d=V(x1,bas,z);
                Quad(a,b,c,d,Chalk,FinishType.StoreGlass);
                Quad(d,c,b,a,Chalk,FinishType.StoreGlass);
            }

            // Baies fixes sur allège minérale, porte centrale libre de 2,68 m.
            Mur(0,0,6,lot.w,.08f,12,0x777c7b);
            Mur(0,3.49f,6,lot.w,.18f,12,craie);
            Mur(0,1.72f,11.88f,lot.w,3.44f,.24f,0x829899);
            Mur(0,2.97f,-.03f,lot.w,1.06f,.38f,marine);
            B(0,2.49f,-.224f,lot.w,.035f,.022f,alu,Metal);
            B(0,2.99f,.168f,lot.w,.96f,.025f,craie);
            B(0,.047f,.69f,2.65f,.012f,1.25f,0x37464d);
            for(int i=0;i<9;i++)
                B(0,.055f,.16f+i*.13f,2.55f,.005f,.019f,acier);
            foreach(int s in new[]{-1,1})
            {
                float mid=s*(half+1.34f)*.5f;
                Mur(s*(half-.11f),1.72f,6,.22f,3.44f,12,craie);
                B(s*6.754f,.14f,6,.05f,.2f,11.75f,acier);
                B(s*6.754f,.91f,3.87f,.05f,.102f,7.12f,bois);
                Solid(mid,1.25f,0,half-1.34f,2.5f,.32f);
                B(mid,.325f,0,half-1.34f,.65f,.32f,pierre);
                B(mid,.667f,0,half-1.34f,.05f,.373f,alu,Metal);
                B(s*6.635f,1.55f,0,.73f,1.8f,.32f,pierre);
                B(s*1.43f,1.55f,0,.18f,1.8f,.32f,acier,Metal);
                Vitre(s*3.89f-2.37f,s*3.89f+2.37f,.69f,2.44f,0);
                for(int j=0;j<5;j++)
                    B(s*(1.54f+j*1.175f),1.562f,0,.058f,1.75f,.147f,acier,Metal);
                foreach(float y in new[]{1.13f,1.21f,1.254f,2.11f})
                    B(s*3.89f,y,0,4.76f,y>2 ? .048f : .024f,y>2 ? .09f : .012f,y>2 ? acier : craie);
                B(s*1.357f,1.215f,.148f,.034f,2.43f,.09f,alu,Metal);

                // Plafond suspendu et rails lumineux à diffuseurs.
                for(int j=0;j<3;j++)
                {
                    float z=1.85f+3.88f*j;
                    B(s*3.34f,3.35f,z,2.08f,.098f,.51f,alu,Metal);
                    B(s*3.34f,3.29f,z,1.97f,.026f,.407f,0xfff3da,Glow);
                }
                owner.Lights.Showcase(group.TransformPoint(V(s*3.34f,3.13f,1.85f)),group.forward*.68f,true);
            }
            for(int i=1;i<12;i++)
            {
                B(0,3.393f,i,13.54f,.014f,.027f,0xb7b7ac);
                B(0,.041f,i,13.54f,.002f,.008f,0x606766);
            }
            for(int i=-6;i<=6;i++)
                B(i,.041f,6,.008f,.002f,11.6f,0x606766);

            // Les postes de travail derrière la banque restent hors des limites de jeu.
            Solid(0,1.72f,9.7f,lot.w,3.44f,4.6f);
            B(0,.538f,7.83f,13.56f,.99f,.614f,bois);
            B(0,.126f,7.52f,13.56f,.163f,.05f,acier);
            for(int i=-10;i<=10;i++)
                B(i*.635f,.614f,7.519f,.012f,.816f,.017f,chant);
            B(0,1.067f,7.81f,13.56f,.088f,.82f,papier);
            B(0,1.013f,7.46f,13.56f,.035f,.087f,chant);
            B(0,3.03f,7.803f,13.56f,.74f,.4f,marine);
            B(0,2.645f,7.79f,13.49f,.031f,.073f,0xffecc8,Glow);
            B(0,3.04f,7.59f,1.71f,.375f,.036f,bois);
            // Repère information en relief, sans écusson.
            B(0,2.989f,7.553f,.055f,.143f,.043f,marine);
            B(0,3.131f,7.553f,.055f,.055f,.043f,marine);
            foreach(int s in new[]{-1,1})
            {
                float centre=s*4.165f;
                B(s*1.55f,1.874f,7.773f,.11f,1.562f,.146f,acier,Metal);
                Vitre(centre-2.565f,centre+2.565f,1.115f,2.65f,7.78f);
                B(centre,1.532f,7.779f,5.13f,.83f,.038f,0x90abae);
                B(centre,1.968f,7.779f,5.13f,.039f,.073f,alu,Metal);
                B(centre,1.89f,7.773f,.074f,1.54f,.146f,acier,Metal);
                for(int i=0;i<7;i++)
                    B(centre,2.59f-i*.074f,7.848f,5.12f,.048f,.071f,pierre);
                B(centre,1.01f,11.39f,3.45f,1.93f,.706f,acier,Metal);
                for(int j=-2;j<=2;j++)
                {
                    float x=centre+j*.677f;
                    B(x,1.05f,11.03f,.657f,1.788f,.047f,alu,Metal);
                    B(x,1.26f,10.99f,.24f,.07f,.044f,papier);
                    B(x,1.09f,10.98f,.22f,.043f,.075f,acier,Metal);
                }
            }
            Vitre(-1.49f,1.49f,2.05f,2.65f,7.78f);
            B(0,2.04f,7.78f,3.08f,.037f,.055f,alu,Metal);
            B(0,1.785f,11.721f,3.86f,1.15f,.068f,marine);
            B(0,1.29f,11.65f,3.85f,.104f,.118f,bois);
            B(.926f,1.136f,7.853f,.52f,.041f,.34f,acier,Metal);
            B(.926f,1.277f,7.94f,.095f,.254f,.068f,nuit);
            B(.926f,1.48f,7.948f,.77f,.447f,.065f,nuit);
            B(.926f,1.48f,7.91f,.26f,.092f,.019f,acier);
            B(-.754f,1.124f,7.659f,.33f,.026f,.354f,papier);
            B(-.754f,1.14f,7.764f,.287f,.007f,.046f,bleu);
            owner.Lights.Lantern(group.TransformPoint(V(0,2.55f,6.85f)));

            // Deux poutres de cinq coques face au guichet. Le profil continu forme le
            // dossier incliné, l'assise creuse et le retour arrondi au bord de celle-ci.
            var profil=new[]{
                V(.218f,.976f,-.308f),V(.266f,.961f,-.304f),V(.279f,.907f,-.291f),
                V(.274f,.637f,-.236f),V(.275f,.553f,-.217f),V(.283f,.504f,-.181f),
                V(.288f,.484f,-.123f),V(.291f,.482f,-.047f),V(.294f,.503f,.182f),
                V(.288f,.497f,.244f),V(.272f,.475f,.279f),V(.234f,.431f,.295f)};
            var normales=new Vector3[profil.Length];
            for(int i=0;i<profil.Length;i++)
            {
                var t=profil[i+1<profil.Length?i+1:i]-profil[i>0?i-1:i];
                normales[i]=V(0,t.z,-t.y).normalized;
            }
            void Coque(float x,float z,int couleur)
            {
                Vector3 Bord(int i,float signe)=>V(x+signe*profil[i].x,profil[i].y,z+profil[i].z);
                for(int i=0;i<profil.Length-1;i++)
                {
                    var a=Bord(i,-1); var b=Bord(i+1,-1);
                    var c=Bord(i+1,1); var d=Bord(i,1);
                    var n=normales[i]; var m=normales[i+1];
                    var v=n*.029f; var w=m*.029f;
                    Smooth(a,b,c,d,n,m,m,n,couleur,Gloss);
                    Smooth(d-v,c-w,b-w,a-v,-n,-m,-m,-n,couleur,Gloss);
                    Quad(a,a-v,b-w,b,couleur,Gloss);
                    Quad(c,c-w,d-v,d,couleur,Gloss);
                    if(i==0)Quad(d,d-v,a-v,a,couleur);
                    if(i==profil.Length-2)Quad(b,b-w,c-w,c,couleur);
                }
            }
            const float banc=-3.865f;
            foreach(float z in new[]{3.46f,5.43f})
            {
                Solid(banc,.509f,z,3.45f,.938f,.8f);
                B(banc,.368f,z,3.413f,.098f,.119f,acier,Metal);
                for(int i=-2;i<=2;i++)
                {
                    float x=banc+i*.676f;
                    B(x,.42f,z,.222f,.091f,.283f,acier,Metal);
                    Coque(x,z,i==2?bleu:0xcbd2cd);
                }
                foreach(int s in new[]{-1,1})
                {
                    float x=banc+s*1.32f;
                    foreach(int t in new[]{-1,1})
                    {
                        Tube(V(x,.354f,z),V(x+s*.062f,.085f,z+t*.31f),.04f,.028f,alu,Metal,8);
                        B(x+s*.062f,.065f,z+t*.31f,.103f,.05f,.132f,nuit);
                    }
                    x=banc+s*1.652f;
                    B(x,.528f,z-.077f,.049f,.347f,.079f,alu,Metal);
                    B(x,.7f,z-.011f,.087f,.056f,.386f,acier,Gloss);
                }
            }

            // Borne de tickets, décor seulement. Un ticket subsiste dans la fente.
            const float borne=2.85f;
            Solid(borne,.741f,3.225f,.8f,1.415f,.85f);
            B(borne,.085f,3.225f,.784f,.09f,.812f,acier,Metal);
            B(borne,.641f,3.26f,.488f,1.049f,.437f,marine,Metal);
            B(borne,.976f,3.129f,.584f,.377f,.486f,craie,Metal);
            B(borne,.992f,2.877f,.286f,.068f,.04f,nuit);
            B(borne,.979f,2.836f,.146f,.008f,.09f,papier);
            B(borne,1.272f,3.173f,.712f,.39f,.193f,nuit,Gloss);
            B(borne,1.27f,3.071f,.621f,.324f,.018f,0x346081,Gloss);
            B(borne,1.337f,3.056f,.365f,.017f,.015f,papier);
            B(borne,1.282f,3.056f,.236f,.014f,.015f,alu);
            B(borne,1.198f,3.056f,.214f,.05f,.015f,vert);
            B(borne,.317f,3.033f,.364f,.059f,.035f,alu,Metal);

            // Tablette pour remplir les imprimés. Patine sur le chant, trois casiers,
            // deux stylos sous attaches et un petit panneau d'affichage au-dessus.
            Solid(6.37f,.574f,4,.82f,1.077f,3.6f);
            B(6.37f,1.047f,4,.817f,.072f,3.6f,bois);
            B(5.966f,1.044f,4,.026f,.064f,3.6f,chant);
            foreach(float z in new[]{2.55f,4f,5.45f})
            {
                B(6.36f,.987f,z,.732f,.069f,.068f,acier,Metal);
                Tube(V(6.723f,.461f,z),V(6.054f,.976f,z),.033f,.033f,alu,Metal,8);
                B(5.95f,1.054f,z+.118f,.007f,.012f,.123f,pierre);
            }
            foreach(float z in new[]{3.24f,4.76f})
            {
                B(6.206f,1.089f,z,.33f,.011f,.257f,papier);
                B(6.331f,1.097f,z,.027f,.007f,.206f,marine);
                Tube(V(6.122f,1.095f,z+.198f),V(6.26f,1.095f,z+.249f),.009f,.009f,bleu,Gloss,7);
                B(6.515f,1.105f,z+.273f,.092f,.047f,.097f,acier);
                Tube(V(6.26f,1.095f,z+.249f),V(6.515f,1.115f,z+.273f),.004f,.004f,nuit,Clay,5);
            }
            for(int i=0;i<3;i++)
            {
                float z=3.701f+.297f*i;
                B(6.597f,1.216f,z,.086f,.261f,.218f,i==0?bleu:i==1?papier:ocre);
                B(6.543f,1.218f,z,.025f,.265f,.108f,papier);
                B(6.514f,1.133f,z,.064f,.102f,.263f,acier,Metal);
            }
            foreach(int s in new[]{-1,1})
            {
                float z=s>0?4f:3.61f;
                B(s*6.722f,1.928f,z,.108f,1.21f,2.681f,alu,Metal);
                B(s*6.659f,1.928f,z,.035f,1.119f,2.594f,s>0?marine:0x998264);
                if(s<0)
                {
                    // Horloge analogique et affiche de quartier sur le panneau d'attente.
                    Tube(V(-6.64f,1.96f,z-.753f),V(-6.55f,1.96f,z-.753f),.392f,.392f,marine,Metal,36);
                    Tube(V(-6.552f,1.96f,z-.753f),V(-6.54f,1.96f,z-.753f),.355f,.355f,papier,Clay,36);
                    for(int k=0;k<12;k++)
                    {
                        float angle=k*Mathf.PI/6;
                        var rayon=V(0,Mathf.Cos(angle),Mathf.Sin(angle));
                        var cadran=V(-6.532f,1.96f,z-.753f);
                        Tube(cadran+rayon*.297f,cadran+rayon*.34f,.011f,.011f,acier,Clay,5);
                    }
                    clockPivot=group.TransformPoint(V(-6.516f,1.96f,z-.753f));
                    Tube(V(-6.54f,1.96f,z-.753f),V(-6.46f,1.96f,z-.753f),.031f,.031f,ocre,Metal,16);
                    B(-6.631f,1.93f,z+.392f,.017f,.914f,1.482f,papier);
                    B(-6.616f,2.26f,z+.392f,.015f,.102f,1.356f,bleu);
                    for(int k=0;k<6;k++)
                    {
                        float h=.17f+(k*5%7)*.048f;
                        B(-6.617f,1.563f+h*.5f,z-.157f+k*.215f,.018f,h,.196f,k%2==0?vert:alu);
                    }
                    continue;
                }
                for(int i=-2;i<=2;i++)
                {
                    float a=z+i*.476f;
                    float y=1.898f+(i%2)*.061f;
                    int encre=i==0?ocre:i<0?bleu:vert;
                    B(s*6.63f,y,a,.014f,.644f,.414f,papier);
                    B(s*6.619f,y+.181f,a,.011f,.15f,.358f,encre);
                    B(s*6.619f,y,a,.011f,.064f,.238f,acier);
                    for(int k=0;k<3;k++)
                        B(s*6.619f,y-.103f-k*.056f,a,.011f,.018f,.325f-.041f*k,alu);
                }
            }
        }
    }
}
