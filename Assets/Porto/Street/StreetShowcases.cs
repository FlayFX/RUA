using UnityEngine;
using static UnityEngine.Mathf;
using Lot=Porto.CityPlan.Lot;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        static bool HasShowroom(Lot l)=>l.name=="Garage"||
            l.name=="Commissariat"||l.name=="Poste"||l.name=="Outillage"||l.name=="Agence immobilière"||l.name=="Centre d’emploi";

        // 3,60 m de profondeur réelle derrière le vitrage. Le rez-de-chaussée
        // conserve son volume de collision tant que le commerce n'est pas jouable.
        void Showroom(Lot l,int stone)
        {
            bool garage=l.name=="Garage",tools=l.name=="Outillage";
            bool jobs=l.name=="Centre d’emploi",police=l.name=="Commissariat",post=l.name=="Poste";
            float w=l.w,edge=w/2,bay=edge-1.52f;
            int frame=garage?0x5c2a20:tools?0x4f493b:police?0x19304a:post?0x273c58:jobs?0x1d3549:0x214944;
            int band=garage?0xb3432e:tools?0xd99439:post?0xf4b62a:police?0x6481ae:jobs?0x6da3a9:0xb7a477;
            int lamp=garage?0xcbedea:police?0xcce5ff:0xffe8bb;
            int wall=garage?0xa1a193:tools?0x828880:0xd2c7ad;
            B(0,1.8f,(l.d+3.6f)/2,w,3.6f,l.d-3.6f,wall);
            B(0,3.08f,1.79f,w,1.04f,3.62f,frame);
            B(0,.05f,1.71f,w,.1f,3.78f,garage?0x746e66:0x8a806f);
            B(0,3.043f,-.108f,w-.22f,.748f,.25f,frame);
            B(0,3.457f,-.16f,w-.05f,.062f,.37f,stone);
            B(0,2.635f,-.207f,w-.22f,.07f,.472f,Ink,Metal);
            B(0,2.585f,-.36f,w-.42f,.031f,.061f,lamp,Glow);
            // Porte en retrait, joints cachés par les profilés.
            B(0,1.32f,1.73f,2.14f,2.63f,3.64f,frame);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*(1.125f+bay/2);
                B((edge-.195f)*s,1.33f,1.664f,.39f,2.66f,3.86f,stone);
                B(.507f*s,1.36f,-.137f,.986f,2.4f,.093f,Ink,Metal);
                Quad(V(.507f*s-.426f,.32f,-.191f),V(.507f*s-.426f,2.454f,-.191f),
                     V(.507f*s+.426f,2.454f,-.191f),V(.507f*s+.426f,.32f,-.191f),0x1e272e,Gloss,0x6d8088);
                B(.507f*s,1.4f,-.2f,.85f,.043f,.033f,band);
                Shaft(s*.15f,.865f,-.29f,.504f,.024f,.024f,Chrome,Metal,16);
                foreach(float y in new[]{.882f,1.35f})B(s*.15f,y,-.239f,.038f,.04f,.115f,Iron,Metal);

                float u=x-bay/2,v=x+bay/2;
                Quad(V(u,.106f,3.585f),V(u,2.552f,3.585f),V(v,2.552f,3.585f),V(v,.106f,3.585f),
                     Tone(wall,.4f),Display,wall);
                B(x,.535f,3.56f,bay,.874f,.053f,frame);
                B(x,1.034f,3.56f,bay,.107f,.05f,band);
                B(x,.149f,-.112f,bay,.116f,.128f,frame,Metal);
                B(x,.218f,-.167f,bay,.025f,.072f,band,Metal);
                if(shopGlass)
                    Quad(V(u,.2f,-.1f),V(u,2.549f,-.1f),V(v,2.549f,-.1f),V(v,.2f,-.1f),Chalk,FinishType.StoreGlass);
                foreach(float b in new[]{u,v})
                {
                    B(b,1.324f,-.083f,.103f,2.54f,.2f,Ink,Metal);
                    B(b,1.333f,-.19f,.032f,2.52f,.024f,frame,Metal);
                }
                for(int j=0;j<3;j++)
                {
                    float z=.375f+j*1.359f;
                    B(x,2.511f,z,bay-.18f,.104f,.129f,Iron,Metal);
                    B(x,2.451f,z,bay-.31f,.028f,.089f,lamp,Glow);
                }
                owner.Lights.Showcase(group.TransformPoint(V(x,2.343f,.089f)),group.forward,garage||police);
                if(garage&&s>0)ServiceLift(x);
                else if(tools||garage)ShopTools(x,bay,garage);
                else if(police||post)CivicWindow(x,bay,police);
                else AgencyWindow(x,bay,jobs);
            }
        }

        void ServiceLift(float x)
        {
            // Pont ciseaux, deux rails porteurs sous les quatre roues.
            const int red=0xa03323;
            foreach(int side in new[]{-1,1})
            {
                float z=1.73f+.804f*side;
                B(x,.169f,z,4.08f,.14f,.455f,Ink,Metal);
                for(int t=-1;t<=1;t+=2)
                {
                    float dz=z+.09f*t;
                    Tube(V(x-t*1.577f,.248f,dz),V(x+t*1.577f,.693f,dz),.071f,.071f,red,Metal,14);
                    B(x+t*1.905f,.627f,z,.083f,.195f,.411f,0xe8b554,Metal);
                }
                Tube(V(x,.471f,z-.217f),V(x,.471f,z+.217f),.081f,.081f,Iron,Metal,16);
                B(x,.72f,z,4.463f,.166f,.499f,red,Metal);
                B(x,.813f,z,4.473f,.033f,.458f,0x3b3a37,Metal);
                for(int k=0;k<7;k++)B(x+(k-3)*.647f,.738f,z-.255f,.225f,.058f,.012f,0xe2b650);
            }
            B(x,2.354f,.042f,7.889f,.349f,.132f,Iron,Metal);
            for(int i=0;i<4;i++)B(x,2.208f+.081f*i,-.04f,7.852f,.05f,.05f,0x736e69,Metal);
            foreach(int s in new[]{-1,1})
            {
                float u=x+s*2.981f;
                B(u,1.009f,2.304f,.296f,1.842f,.341f,red,Metal);
                B(u,.181f,2.304f,.485f,.142f,.585f,Iron,Metal);
                B(u,1.664f,2.061f,.295f,.337f,.163f,0x413d3d,Metal);
                for(int j=-1;j<=1;j++)B(u+.072f*j,1.689f,1.971f,.042f,.053f,.04f,j==0?0xef5652:0xdad6b9,Display);
            }
        }

        void LiftCar(Lot l)
        {
            float offset=1.125f+(l.w*.5f-1.52f)/2;
            var center=l.Front+Quaternion.Euler(0,l.yaw,0)*V(offset,.83f,1.73f);
            Group("Pont élévateur",center.x,center.z,l.yaw);
            group.localPosition+=Vector3.up*center.y;
            Coachwork(1,0x427580,false);
        }
    }
}
