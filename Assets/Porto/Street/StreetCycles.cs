using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Dallage de la ville. Prévoir 1,90 × 1,20 m, les roues dans l'axe X.
        void BikeStand(float x,float z,float yaw,int seed)
        {
            Group("Arceaux · vélos de ville",x,z,yaw);
            const float floor=-.024f;
            Solid(0,floor+.525f,0,1.81f,1.05f,.92f);
            int enamel=(seed&3) switch { 0=>0x4a8980, 1=>0xbb7744, 2=>0x72969f, _=>0xaf5143 };
            int steel=(seed&3) switch { 0=>0xa34a39, 1=>0x45647a, 2=>0x87454a, _=>0x466655 };
            for(int side=-1;side<=1;side+=2)
            {
                // Les arceaux sont d'aplomb. Seuls les vélos s'appuient contre eux.
                int first=vertices.Count;
                CycleRail();
                int bike=vertices.Count;
                bool basket=side==((seed&4)==0 ? 1 : -1);
                CityCycle(basket?enamel:steel,basket,(seed&7)*.32f+side*.84f);
                var turn=Quaternion.Euler(0,side>0?0:180,0);
                var lean=turn*Quaternion.AngleAxis(6,Vector3.right);
                var offset=V(.044f*side,floor,-.34f*side);
                for(int i=first;i<vertices.Count;i++)
                {
                    var pose=i<bike?turn:lean;
                    vertices[i]=pose*vertices[i]+(i<bike?V(0,floor,0):offset);
                    normals[i]=pose*normals[i];
                }
                for(int wheel=-1;wheel<=1;wheel+=2)
                {
                    var foot=group.localRotation*(offset+V(wheel*.54f,0,0));
                    Contact(x+foot.x,z+foot.z,.18f,.16f);
                }
            }
        }

        // Tube continu. Chaque coude partage son anneau et ses normales avec le suivant.
        void CycleBend(int color,float radius,int sides,Vector3 reference,params Vector3[] path)
        {
            var uv=Swatch(color,color);
            var faces=indices[(int)Metal];
            for(int i=0;i<path.Length;i++)
            {
                var before=(path[i]-path[Max(0,i-1)]).normalized;
                var after=(path[Min(path.Length-1,i+1)]-path[i]).normalized;
                var axis=(before+after).normalized;
                var u=Vector3.Cross(reference,axis).normalized;
                var v=Vector3.Cross(u,axis);
                int start=vertices.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*2*PI/sides;
                    var n=u*Cos(a)+v*Sin(a);
                    Vertex(path[i]+radius*n,n,uv);
                    if(i==0)continue;
                    int p=start+j,q=start+(j+1)%sides;
                    faces.Add(p-sides);faces.Add(p);faces.Add(q);
                    faces.Add(p-sides);faces.Add(q);faces.Add(q-sides);
                }
            }
        }

        void CycleRail()
        {
            const float z=-.219f;
            var path=new Vector3[12];
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.344f;
                Shaft(x,0,z,.039f,.071f,.062f,Iron,Metal,8);
                Tube(V(x,.552f,z),V(x,.58f,z),.028f,.028f,Brass,Metal,8,false);
                path[side<0?0:11]=V(x,.017f,z);
                for(int i=0;i<=4;i++)
                {
                    float a=i*PI/8;
                    path[side<0?i+1:10-i]=V(side*(.253f+.091f*Cos(a)),.646f+.091f*Sin(a),z);
                }
            }
            CycleBend(0x586c70,.026f,8,Vector3.forward,path);

            // Antivol en U à cheval sur la traverse et le tube de selle.
            var p=V(-.196f,.737f,-.241f);
            var span=V(.047f,-.047f,0);
            Vector3 Lock(float a,float b)=>p+a*span+V(0,0,b);
            CycleBend(Tyre,.012f,6,V(1,1,0),Lock(-1,-.082f),Lock(-1,.042f),
                Lock(-.8f,.077f),Lock(-.36f,.091f),Lock(.36f,.091f),Lock(.8f,.077f),
                Lock(1,.042f),Lock(1,-.082f));
            Tube(Lock(-1.24f,-.082f),Lock(1.24f,-.082f),.021f,.021f,0xc58842,Metal,6);
        }

        void CityCycle(int paint,bool basket,float phase)
        {
            int leather=basket?0x743f29:0x302d2c;
            var rear=V(-.54f,.346f,0);
            var front=V(.54f,.346f,0);
            var axle=V(-.105f,.293f,0);
            var seat=V(-.254f,.789f,0);
            var fork=V(.412f,.737f,0);
            var head=V(.354f,.912f,0);
            CycleWheel(front,true,basket,paint);
            CycleWheel(rear,false,basket,paint);

            Tube(axle,seat,.021f,.018f,paint,Metal,8,false);
            Tube(seat,V(-.296f,.928f,0),.014f,.014f,Chrome,Metal,7,false);
            Tube(Vector3.Lerp(axle,seat,.91f),seat,.022f,.022f,Iron,Metal,8);
            Oval(V(-.3f,.943f,0),V(.102f,.043f,.09f),leather,Clay,10);
            Oval(V(-.207f,.942f,0),V(.109f,.031f,.044f),leather,Clay,8);
            B(-.309f,.87f,0,.046f,.038f,.057f,0xb23127,Metal);

            // Cadre col de cygne ou cadre diamant. Fourche cintrée et haubans dédoublés.
            if(basket)
            {
                CycleBend(paint,.027f,8,Vector3.forward,V(-.135f,.393f,0),V(-.022f,.413f,0),
                    V(.079f,.461f,0),V(.154f,.519f,0),V(.222f,.596f,0),V(.291f,.684f,0),V(.398f,.786f,0));
                CycleBend(paint,.014f,6,Vector3.forward,V(-.169f,.51f,0),V(-.013f,.54f,0),
                    V(.095f,.59f,0),V(.19f,.673f,0),V(.374f,.849f,0));
            }
            else
            {
                var lower=Vector3.Lerp(fork,head,.27f);
                Tube(axle,lower,.024f,.023f,paint,Metal,8,false);
                Tube(Vector3.Lerp(axle,seat,.93f),V(.368f,.869f,0),.017f,.017f,paint,Metal,8,false);
                Tube(Vector3.Lerp(axle,lower,.67f),Vector3.Lerp(axle,lower,.74f),.024f,.024f,Cream,Metal,8,false);
            }
            Tube(fork,head,.028f,.026f,paint,Metal,8);
            Tube(V(-.335f,.651f,-.045f),V(-.335f,.651f,.045f),.008f,.008f,Iron,Metal,4,false);
            Tube(Vector3.Lerp(fork,head,.67f),Vector3.Lerp(fork,head,.81f),.028f,.028f,Cream,Metal,8,false);
            for(int s=-1;s<=1;s+=2)
            {
                var rearEnd=rear+V(0,0,.052f*s);
                Tube(rearEnd,axle+V(0,0,.036f*s),.009f,.013f,paint,Metal,6,false);
                CycleBend(paint,.01f,5,Vector3.forward,rearEnd,V(-.335f,.651f,.045f*s),seat+V(0,-.016f,.011f*s));
                CycleBend(paint,.014f,6,Vector3.forward,front+V(0,0,.054f*s),
                    V(.495f,.41f,.052f*s),V(.461f,.516f,.048f*s),V(.42f,.691f,.04f*s),fork);
            }

            // Plateau, chaîne et pédales en opposition.
            Tube(axle-V(0,0,.084f),axle+V(0,0,.073f),.027f,.027f,Iron,Metal,7);
            Tube(axle-V(0,0,.062f),axle-V(0,0,.076f),.091f,.091f,Chrome,Metal,16);
            Tube(rear-V(0,0,.064f),rear-V(0,0,.075f),.039f,.039f,Iron,Metal,10);
            for(int s=-1;s<=1;s+=2)
            {
                Tube(rear+V(0,.037f*s,-.07f),axle+V(0,.09f*s,-.07f),.006f,.006f,Tyre,Metal,4,false);
                var pedal=axle+s*V(.158f*Cos(phase),.158f*Sin(phase),.082f);
                Tube(axle+V(0,0,.076f*s),pedal,.016f,.011f,Iron,Metal,6);
                B(pedal.x,pedal.y,.13f*s,.081f,.029f,.106f,Tyre);
                B(pedal.x,pedal.y,.134f*s,.083f,.012f,.07f,0xe39833,Metal);
            }

            // Potence, cintre relevé, freins et phare.
            CycleBend(Chrome,.017f,7,Vector3.forward,head,V(.332f,.98f,0),V(.35f,1.002f,0),V(.404f,1.01f,0));
            CycleBend(Chrome,.013f,6,Vector3.up,V(.329f,1.062f,-.211f),V(.364f,1.05f,-.17f),
                V(.398f,1.017f,-.112f),V(.404f,1.01f,-.065f),V(.404f,1.01f,.065f),
                V(.398f,1.017f,.112f),V(.364f,1.05f,.17f),V(.329f,1.062f,.211f));
            for(int s=-1;s<=1;s+=2)
            {
                Tube(V(.337f,1.06f,.203f*s),V(.258f,1.076f,.301f*s),.022f,.02f,leather,Clay,7);
                Tube(V(.36f,1.05f,.18f*s),V(.33f,1.055f,.298f*s),.01f,.006f,Iron,Metal,5);
                CycleBend(Tyre,.0035f,4,Vector3.forward,V(.36f,1.05f,.18f*s),V(.418f,1.007f,.165f*s),
                    V(.432f,.927f,.132f*s),V(.402f,.843f,.065f*s),fork);
            }
            Tube(fork,V(.49f,.746f,0),.024f,.039f,Iron,Metal,8);
            Tube(V(.49f,.746f,0),V(.506f,.748f,0),.034f,.027f,Chalk,Metal,8);
            if(basket)CycleBasket(front);
        }

        void CycleWheel(Vector3 hub,bool front,bool basket,int paint)
        {
            static Vector3 Ray(float a)=>V(Cos(a),Sin(a),0);
            var side=Vector3.forward;
            // Profil de révolution unique du pneu à la jante, puis du garde-boue.
            void Band(Vector3 a,Vector3 b,float r0,float z0,float n0,float h0,
                      float r1,float z1,float n1,float h1,int tint,FinishType finish)
            {
                Smooth(hub+a*r0+side*z0,hub+b*r0+side*z0,hub+b*r1+side*z1,hub+a*r1+side*z1,
                    a*n0+side*h0,b*n0+side*h0,b*n1+side*h1,a*n1+side*h1,tint,finish);
            }

            int wall=basket?0xb09a75:0x444343;
            for(int i=0;i<36;i++)
            {
                var a=Ray(i*PI/18);
                var b=Ray((i+1)*PI/18);
                Band(a,b,.346f,0,1,0, .338f,.016f,.6f,.8f,Tyre,Clay);
                Band(a,b,.338f,.016f,.6f,.8f, .318f,.021f,-.12f,.993f,Tyre,Clay);
                Band(a,b,.318f,.021f,-.12f,.993f, .307f,.014f,-.6f,.8f,wall,Clay);
                Band(a,b,.307f,.014f,0,1, .293f,.011f,0,1,Chrome,Metal);
                Band(a,b,.293f,.011f,-1,0, .293f,-.011f,-1,0,Iron,Metal);
                Band(a,b,.293f,-.011f,0,-1, .307f,-.014f,0,-1,Chrome,Metal);
                Band(a,b,.307f,-.014f,-.6f,-.8f, .318f,-.021f,-.12f,-.993f,wall,Clay);
                Band(a,b,.318f,-.021f,-.12f,-.993f, .338f,-.016f,.6f,-.8f,Tyre,Clay);
                Band(a,b,.338f,-.016f,.6f,-.8f, .346f,0,1,0,Tyre,Clay);
            }
            Tube(hub-side*.069f,hub+side*.069f,.024f,.024f,Chrome,Metal,8);
            for(int i=0;i<18;i++)
            {
                float a=i*PI/9+(front?.16f:0);
                float s=(i&1)==0 ? 1 : -1;
                var p=hub+Ray(a+.75f*s)*.017f+side*(.031f*s);
                var q=hub+Ray(a)*.296f;
                Tube(p,q,.0024f,.0024f,0x929ea2,Metal,3,false);
                if(i==(front?7:12))
                    Tube(Vector3.Lerp(p,q,.58f),Vector3.Lerp(p,q,.79f),.009f,.009f,0xe89634,Metal,4);
            }

            float start=front?.28f:.09f;
            int steps=front?14:18;
            int guard=basket?paint:0x4b565b;
            for(int i=0;i<steps;i++)
            {
                var a=Ray(PI*(start+i/18f));
                var b=Ray(PI*(start+(i+1)/18f));
                Band(a,b,.36f,-.027f,.8f,-.6f, .369f,0,1,0,guard,Metal);
                Band(a,b,.369f,0,1,0, .36f,.027f,.8f,.6f,guard,Metal);
                Band(a,b,.36f,.027f,-1,0, .36f,-.027f,-1,0,Iron,Metal);
            }
            for(int s=-1;s<=1;s+=2)
            {
                var a=Ray(PI*(s<0?start:start+steps/18f));
                Tri(hub+a*.36f+side*(s*.027f),hub+a*.369f,hub+a*.36f-side*(s*.027f),guard,Metal);
                Tube(hub+side*(s*.049f),hub+Ray(PI*.93f)*.362f+side*(s*.023f),.005f,.005f,Chrome,Metal,4,false);
            }
        }

        void CycleBasket(Vector3 hub)
        {
            // Panier ajouré en lattes de bois, plus large à l'ouverture.
            const int reed=0xbb8853;
            Vector3 Corner(int i,float t)=>V(.62f+((i&3)<2?1:-1)*(.119f+.026f*t),.803f+.208f*t,
                (((i+1)&2)==0?-1:1)*(.144f+.042f*t));
            B(.62f,.801f,0,.238f,.012f,.288f,0x84502e);
            for(int i=0;i<4;i++)
            {
                Tube(Corner(i,1),Corner(i+1,1),.011f,.011f,0x956136,Clay,6,false);
                for(int j=0;j<5;j++)
                {
                    float u=j/5f;
                    var a=Vector3.Lerp(Corner(i,0),Corner(i+1,0),u);
                    var b=Vector3.Lerp(Corner(i,1),Corner(i+1,1),u);
                    Tube(a,b,.005f,.006f,0x9d673f,Clay,4,false);
                }
                for(int j=0;j<3;j++)
                {
                    float t=.05f+.33f*j;
                    var a=Corner(i,t);var b=Corner(i,t+.18f);
                    var c=Corner(i+1,t+.18f);var d=Corner(i+1,t);
                    Quad(a,b,c,d,reed);
                    Quad(d,c,b,a,0x996035);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                Tube(hub+V(0,0,.057f*s),V(.613f,.8f,.123f*s),.007f,.007f,Iron,Metal,5,false);
                Tube(V(.38f,.839f,.014f*s),V(.498f,.839f,.063f*s),.009f,.009f,Iron,Metal,5,false);
            }
            B(.757f,.904f,0,.016f,.047f,.087f,0x835134);
        }
    }
}
