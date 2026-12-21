using UnityEngine;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Deux murs de l'annexe bâtie dans StationLane. Le hangar et l'escalier
        // occupent déjà le côté ouest. La collision reste celle du volume de base.
        void CourAteliers()
        {
            const int fonte=0x26383b, acier=0x475758, zinc=0x777c78, pierre=0xb5a691;
            void Maconnerie(float largeur)
            {
                float r=largeur*.5f;
                B(0,.115f,-.026f,largeur,.28f,.066f,0x605b55);
                Panel(V(-r,.24f,-.011f),V(-r,3.49f,-.011f),V(r,3.49f,-.011f),
                      V(r,.24f,-.011f),largeur/4,3.25f/4,FinishType.Brick);
                B(0,3.50f,-.038f,largeur,.141f,.094f,0x766c5d);
                B(0,3.594f,-.056f,largeur,.073f,.123f,pierre);
                B(0,6.54f,-.056f,largeur,.15f,.113f,0xaaa08d);
            }

            // Baie en arc surbaissé. Les meneaux suivent la courbe de la traverse.
            void Verriere(float x,int reflet)
            {
                const float r=1.13f, seuil=.89f;
                float Sommet(float t)=>3.135f-.26f*t*t;
                const int portions=16;
                for(int i=0;i<portions;i++)
                {
                    float a=2f*i/portions-1,b=2f*(i+1)/portions-1;
                    float l=x+a*r,h=x+b*r,ya=Sommet(a),yb=Sommet(b);
                    Quad(V(l,seuil,-.037f),V(l,ya,-.037f),V(h,yb,-.037f),V(h,seuil,-.037f),
                        0x213339,Gloss,reflet);
                    // Avec sa sous-face, le linteau reste lisible au pied du mur.
                    var p=V(x+a*(r+.096f),ya+.14f,-.099f);
                    var q=V(x+b*(r+.096f),yb+.14f,-.099f);
                    var u=V(l,ya,-.099f);
                    var v=V(h,yb,-.099f);
                    Quad(u,p,q,v,i%3==0?0xa09280:pierre);
                    Quad(u,v,V(h,yb,-.021f),V(l,ya,-.021f),0x7a7061);
                    Quad(V(l,ya-.058f,-.066f),V(l,ya,-.066f),V(h,yb,-.066f),V(h,yb-.058f,-.066f),fonte,Metal);
                }
                for(int j=-2;j<=2;j++)
                {
                    float t=j*.5f,top=Sommet(t);
                    bool bord=j==-2||j==2;
                    B(x+r*t,(top+seuil)/2,-.061f,bord?.063f:.033f,top-seuil,.04f,fonte,Metal);
                }
                B(x,1.62f,-.065f,2*r,.032f,.044f,fonte,Metal);
                B(x,2.36f,-.073f,2*r,.059f,.048f,fonte,Metal);
                B(x,seuil,-.064f,2*r+.068f,.063f,.074f,acier,Metal);
                B(x,.808f,-.067f,2*r+.27f,.102f,.142f,pierre);
            }

            Group("Ateliers · cour",-3.9f,-30);
            Maconnerie(9.8f);
            for(int i=-1;i<=1;i++)
            {
                float x=i*(9.8f/3);
                Verriere(x,i<0?0x788d91:i==0?0x637a83:0x7f979c);
                // Ne pas avancer le générateur de la ville pour ces fenêtres.
                Casement(x,4.06f,1.47f,1.84f,Style.Stucco,0x394647,i+1);
            }

            // Descente de pluie et dauphin en fonte sur l'angle de la cour.
            const float descente=4.69f;
            Shaft(descente,-.024f,-.156f,.91f,.079f,.079f,fonte,Metal,16);
            Shaft(descente,.886f,-.156f,5.66f,.053f,.053f,zinc,Metal,16);
            Shaft(descente,6.49f,-.156f,.191f,.063f,.143f,acier,Metal,16);
            foreach(float y in new[]{.84f,2.81f,4.98f})
            {
                B(descente,y,-.066f,.048f,.047f,.168f,acier,Metal);
                float rayon=y<1?.089f:.068f;
                Shaft(descente,y,-.156f,.064f,rayon,rayon,acier,Metal,16);
            }

            Group("Ateliers · vélos",1,-26,-90);
            Maconnerie(8);
            for(int i=-1;i<=1;i+=2)
            {
                Verriere(i*1.95f,i<0?0x7d959e:0x5f767e);
                Casement(i*1.95f,4.06f,1.47f,1.84f,Style.Stucco,0x394647,i<0?3:5);
            }

            // Conduit entre les deux baies, très près du mur le long des vélos.
            B(0,4.83f,-.04f,.74f,.63f,.093f,acier,Metal);
            B(0,4.83f,-.093f,.635f,.528f,.02f,fonte);
            for(int j=-3;j<=3;j++)B(0,4.828f+j*.069f,-.113f,.626f,.028f,.039f,zinc,Metal);
            Shaft(0,.25f,-.161f,4.27f,.082f,.082f,zinc,Metal,20);
            Tube(V(0,.26f,-.161f),V(0,.19f,.015f),.081f,.081f,zinc,Metal,20);
            B(0,4.51f,-.12f,.28f,.128f,.257f,acier,Metal);
            for(int j=0;j<4;j++)Shaft(0,.25f+j*1.21f,-.161f,.047f,.095f,.095f,acier,Metal,16);
        }
    }
}
