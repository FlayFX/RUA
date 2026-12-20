using UnityEngine;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Small enamel hanging signs, legible from either direction. The marks
        // depict the displays without adding text or interactive wayfinding.
        void Medallion(float x,Trade kind,int enamel)
        {
            const float y=2.965f, z=-1.516f;
            void Disk(float depth,float radius,int c,FinishType mat)
                => Tube(V(x-depth,y,z),V(x+depth,y,z),radius,radius,c,mat,36);
            if (ArtPass.Level>0)
            {
                B(x,3.321f,-.774f,.092f,.09f,1.609f,Iron);
                Disk(.054f,.381f,enamel,Clay);
            }
            else
            {
                Tube(V(x,3.438f,.041f),V(x,3.438f,z-.303f),.026f,.026f,Iron,Metal,9);
                Tube(V(x,3.268f,-.12f),V(x,3.438f,-.82f),.022f,.022f,Iron,Metal,8);
                Oval(V(x,3.438f,z-.303f),Vector3.one*.05f,Brass,Metal,8);
                for(int s=-1;s<=1;s+=2)
                    Shaft(x,y+.281f,z+s*.152f,.213f,.013f,.013f,Brass,Metal,6);
                Disk(.044f,.366f,Ink,Metal);
                Disk(.049f,.344f,Brass,Metal);
                Disk(.054f,.316f,enamel,Display);
            }

            for(int side=-1;side<=1;side+=2)
            {
                Vector3 P(float a,float b) => V(x+side*.059f,y+b,z+side*a);
                void Line(float a,float b,float c,float d)
                    => Tube(P(a,b),P(c,d),.016f,.016f,0xffdb94,Display,6);
                switch(kind)
                {
                    case Trade.Pastry:
                        Line(-.148f,.036f,.1f,.036f);
                        Line(-.148f,.036f,-.083f,-.121f);
                        Line(.1f,.036f,.046f,-.121f);
                        Line(-.163f,-.122f,.138f,-.122f);
                        Line(.09f,.033f,.169f,.023f);
                        Line(.169f,.023f,.169f,-.051f);
                        Line(.169f,-.051f,.079f,-.075f);
                        Line(-.033f,.086f,-.058f,.142f);
                        Line(-.058f,.142f,-.022f,.204f);
                        break;
                    case Trade.Books:
                        Line(0,-.144f,0,.089f);
                        for(int k=-1;k<=1;k+=2)
                        {
                            Line(0,.089f,k*.179f,.141f);
                            Line(k*.179f,.141f,k*.179f,-.088f);
                            Line(k*.179f,-.088f,0,-.144f);
                        }
                        break;
                    case Trade.Ceramics:
                        Line(-.091f,.168f,.091f,.168f);
                        Line(-.078f,-.168f,.078f,-.168f);
                        for(int k=-1;k<=1;k+=2)
                        {
                            Line(k*.052f,.168f,k*.052f,.091f);
                            Line(k*.052f,.091f,k*.129f,-.019f);
                            Line(k*.129f,-.019f,k*.078f,-.168f);
                        }
                        break;
                    case Trade.Records:
                        Line(-.088f,-.108f,-.088f,.125f);
                        Line(-.088f,.125f,.131f,.172f);
                        Line(.131f,.172f,.131f,-.06f);
                        Oval(P(-.133f,-.109f),V(.012f,.054f,.068f),Cream,Display,10);
                        Oval(P(.086f,-.063f),V(.012f,.054f,.068f),Cream,Display,10);
                        break;
                    case Trade.Florist:
                        Line(0,-.181f,0,.094f);
                        for(int k=-1;k<=1;k+=2)
                        {
                            Line(0,-.071f,k*.157f,.064f);
                            Oval(P(k*.147f,.083f),V(.013f,.069f,.043f),Cream,Display,10);
                        }
                        Oval(P(0,.142f),V(.013f,.083f,.053f),Cream,Display,10);
                        break;
                }
            }
        }
    }
}
