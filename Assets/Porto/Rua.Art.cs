using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Porto
{
    public sealed partial class Rua
    {
        Transform scenery;
        ColorAdjustments color;
        Vignette vignette;
        Bloom bloom;
        int queuedStyle=-1;
        float lanternFill;
        bool artReview;
        string StyleName => ArtPass.Level==0 ? "Rendu d’origine" :
            ArtPass.Level+" / 5    "+ArtPass.Names[ArtPass.Level];

        void BuildScenery()
        {
            System.Array.Clear(venueExits,0,venueExits.Length);
            decorExit=decorTill=marketAisles=studioExit=null;
            scenery=new GameObject("Décor · "+ArtPass.Names[ArtPass.Level]).transform;
            scenery.SetParent(map,false);
            Rooms.SelectHome(world?.loft??true);
            Grade();
            Street.Build(scenery);
            Rooms.Build(scenery);
            if(Rooms.IsLoft)Rooms.DistrictSigns(scenery);
            Street.DressDecorShop(scenery);
            System.Array.Clear(dayStaff,0,dayStaff.Length);
            System.Array.Clear(danceFloor,0,danceFloor.Length);
            void AtDesk(int id,int look,Vector3 position,Citizen.Uniform attire=Citizen.Uniform.None)
            {
                var lot=guideLots[id];
                var staff=dayStaff[id]=Citizen.Create(scenery,look,attire);
                staff.name="Accueil · "+lot.name;
                var facing=Quaternion.Euler(0,lot.yaw,0);
                staff.transform.SetPositionAndRotation(lot.Front+facing*position,facing*Quaternion.Euler(0,180,0));
            }
            if(Rooms.IsLoft)
            {
                AtDesk(AlmaId,2,V(-.44f,.04f,6.53f),Citizen.Uniform.Bakery);
                AtDesk(RotondeId,3,V(1,.055f,7.73f),Citizen.Uniform.Brasserie);
                AtDesk(RealtyId,105416,V(0,.04f,6.39f));
                AtDesk(EmploymentId,105423,V(-.30f,.045f,6.6f),Citizen.Uniform.Advisor);
                AtDesk(PostId,105444,V(-.36f,.04f,6.53f),Citizen.Uniform.Mail);
                AtDesk(ToolsId,4,V(0,.04f,7.99f),Citizen.Uniform.Workshop);
                AtDesk(MotorsId,105433,V(.374f,.102f,7.33f),Citizen.Uniform.Advisor);
                AtDesk(GarageId,5,V(-5.1f,.04f,6.18f),Citizen.Uniform.Mechanic);
                AtDesk(NurseryId,6,V(0,.04f,7.33f),Citizen.Uniform.Gardener);
                AtDesk(BlasonId,105431,V(0,.04f,8.53f),Citizen.Uniform.Workshop);
                AtDesk(BagagerieId,105423,V(1.3f,.04f,7.95f),Citizen.Uniform.Advisor);
                AtDesk(PoliceId,7,V(-.42f,.04f,8.65f),Citizen.Uniform.Reception);
                AtDesk(BellevueId,105431,V(0,.04f,11.1f),Citizen.Uniform.Reception);
                AtDesk(VeloursId,105416,V(-4.66f,.04f,9.63f),Citizen.Uniform.Archivist);
                AtDesk(SiloId,7,V(0,.676f,11.085f),Citizen.Uniform.DJ);
                void Dancer(int i,int look,float x,float z,float yaw)
                {
                    var dancer=danceFloor[i]=Citizen.Create(scenery,look);
                    dancer.name="Le Silo · piste";
                    dancer.Dancing=true;
                    dancer.transform.SetPositionAndRotation(CityPlan.Silo.Front+V(x,.04f,z),Quaternion.Euler(0,yaw,0));
                    dancer.gameObject.SetActive(false);
                }
                Dancer(0,4,-3.46f,5.79f,56);
                Dancer(1,7,-2.14f,6.71f,-48);
                Dancer(2,6,2.48f,4.96f,-14);
                Dancer(3,9,3.77f,5.94f,-69);
                Dancer(4,10,3.34f,7.8f,-22);
                Dancer(5,5,-4.19f,7.77f,45);
                AtDesk(PortId,105442,V(-1.3f,.04f,9.25f),Citizen.Uniform.Brasserie);
                AtDesk(ArchivesId,8,V(0,.04f,6.96f),Citizen.Uniform.Archivist);
                AtDesk(ForgesId,105419,V(.36f,.04f,7.15f));
            }
            vendor=Citizen.Create(scenery,1);
            vendor.transform.position=Rooms.Vendor;
            vendor.transform.rotation=Quaternion.Euler(0,180,0);
            Rooms.ShopIdentity.Stamp(vendor.Chest,V(0,.252f,.154f),.134f,180,3.5f);
            parcel=Rooms.Furniture(1,scenery);
            parcel.transform.position=ParcelPoint;
            parcel.transform.localScale=Vector3.one*1.4f;
            if(Rooms.IsLoft)
                foreach(var collider in parcel.GetComponentsInChildren<Collider>())collider.enabled=false;
            parcel.SetActive(false);
            shownFinish=-1;
            if(Running)RefreshMap();
            Physics.SyncTransforms();
        }

        // Le décor et ses matériaux sont régénérés ensemble. Personnages, horloge,
        // contrôleur et session restent les mêmes. Aucun aller-retour vers le disque du monde.
        void SelectStyle(int value)
        {
            if(ghost){Notice("Termine le placement avant de changer de rendu");return;}
            if(value==ArtPass.Level)return;
            ArtPass.Select(value);
            RebuildDistrict();
            if(artReview || page==Page.Options)return;
            Notice("F7    ·    "+StyleName);
            OptionsSave();
        }

        void RebuildDistrict()
        {
            // Un changement de rendu au seuil ne doit pas créer une grille dans la capsule.
            int leaving=0;
            if(Running&&world.loft)
                foreach(int venue in CityPlan.TimedDoors)
                    if(!Street.GateClosed(venue)&&CityPlan.OnThreshold(guideLots[venue],player.position))
                        leaving=venue;
            scenery.gameObject.SetActive(false);
            Destroy(scenery.gameObject);
            decor.Clear();
            if(boundsGuide)Destroy(boundsGuide);
            if(gridGuide)Destroy(gridGuide);
            ReleaseGuide();
            boundsGuide=gridGuide=null;
            BuildScenery();
            if(Running&&world.loft)Street.UpdateGates(world,player.position,leaving);
        }

        void Grade()
        {
            int s=ArtPass.Level;
            float softness=s/5f;
            color.saturation.value=s switch {0=>-19,1=>-20,2=>-23,3=>6,4=>-12,_=>-35};
            color.contrast.value=s switch {0=>9,1=>5,2=>-3,3=>5,4=>0,_=>10};
            color.postExposure.value=s switch {0=>-.25f,1=>-.31f,2=>-.36f,3=>-.22f,4=>-.4f,_=>-.42f};
            color.postExposure.value+=exposure;
            bloom.active=halos;
            vignette.intensity.value=s==0?.195f:.165f-softness*.065f;
            bloom.intensity.value=s switch {0=>.12f,1=>.1f,2=>.13f,3=>.21f,4=>.105f,_=>.07f};
            sun.shadowStrength=s switch {0=>.82f,1=>.69f,2=>.50f,3=>.65f,4=>.41f,_=>.32f};
            lanternFill=s switch {0=>0,1=>0,2=>.04f,3=>.19f,4=>.14f,_=>.27f};
            RenderSettings.reflectionIntensity=Mathf.Lerp(.34f,.035f,softness);
            RenderSettings.fogDensity=s switch {0=>.0115f,1=>.014f,2=>.018f,3=>.0185f,4=>.022f,_=>.024f};
            sky.SetFloat("_Style",s);
        }

        void LightStyle(float day)
        {
            int s=ArtPass.Level;
            Color horizon=ArtPass.ColorOf(s switch {
                1=>0xb7a797,2=>0x8d9c9c,3=>0x8f9fae,4=>0x99798a,_=>0x566c86
            });
            Color high=ArtPass.ColorOf(s switch {
                1=>0xa6a5b0,2=>0x8faaa8,3=>0x96aed6,4=>0x9a88b4,_=>0x7498c1
            });
            RenderSettings.fogColor=Color.Lerp(ArtPass.ColorOf(s==4?0x322138:0x14253e),horizon,day);
            RenderSettings.ambientSkyColor=Color.Lerp(ArtPass.ColorOf(0x354569),high,day);
            RenderSettings.ambientEquatorColor=Color.Lerp(ArtPass.ColorOf(0x29395c),horizon*.92f,day);
            RenderSettings.ambientGroundColor=Color.Lerp(ArtPass.ColorOf(0x302940),horizon*.74f,day);
            sun.intensity*=Mathf.Lerp(.97f,s switch {1=>.9f,2=>.65f,3=>.92f,4=>.60f,_=>.47f},day);
            if(s==3)
            {
                float elevation=Running?Mathf.Sin((world.minute/60f-6)*Mathf.PI/15):.35f;
                sun.transform.rotation=Quaternion.Euler(9+30*Mathf.Max(0,elevation),140+(Running?world.minute/60f-16:4)*7,0);
                RenderSettings.fogDensity=.021f;
                sun.intensity*=1.2f;
            }
            sky.SetVector("_SunDirection",-sun.transform.forward);
            if(s>=3)
                sun.color=Color.Lerp(sun.color,ArtPass.ColorOf(s switch {
                    3=>0xffc698,4=>0xffada1,_=>0xd2e9ff
                }),day*.65f);
        }

        // Captures comparables sur une partie jetable. L'heure, le cadrage et les passants
        // sont fixés pour chaque vue. Le dernier retour à l'original vérifie la réversibilité.
        IEnumerator ArtReview()
        {
            artReview=true;
            simTime=16;
            Directory.CreateDirectory(Path.Combine(proofDir,"Styles"));
            yield return Shot("Styles/accueil");
            To(Page.Options);yield return Shot("Styles/parametres");Back();
            Begin(0);
            Confirm(Running && InWorld,"Partie de comparaison");
            SetWindowFocus(false);
            Confirm(InWorld && Paused,"Capture Windows sans menu Pause");
            SetWindowFocus(true);
            Confirm(InWorld && !Paused,"Reprise du jeu après la capture");
            Back();
            Confirm(page==Page.Pause,"Échap ouvre encore le menu");
            Back();
            Confirm(InWorld,"Retour au jeu");
            Warp(Station.Approach,0); Act("open");
            Confirm(world.unlocked,"Porte du 12");
            int revision=world.revision, cash=me.cash;
            string dir=Path.Combine(proofDir,"Styles");
            Directory.CreateDirectory(dir);
            IEnumerator Scene(string name,Vector3 point,float yaw,float tilt,int minute,bool hud=false)
            {
                clean=!hud;
                notice=0;tip="";focus="";
                world.minute=minute;
                Warp(point,yaw);
                pitch=tilt;
                yield return Shot("Styles/"+ArtPass.Level+"-"+name);
            }
            for(int n=0;n<=ArtPass.Count;n++)
            {
                SelectStyle(n);
                yield return null;
                Confirm(ArtPass.Level==n && revision==world.revision && me.cash==cash,"Décor local "+n);
                destination=0;
                yield return Scene("jardin",V(-6,.04f,-5.4f),-21,-5,955);
                yield return Scene("salon",Station.At(-8.41f,4.23f,-9.31f),113,4,955);
                yield return Scene("gare",V(-9.32f,.03f,-15.26f),215,-12,955);
                yield return Scene("place",V(-6,.03f,7.9f),-88,-3,1020);
                yield return Scene("sorties",V(16.5f,.03f,0),90,-9,1321);
                yield return Scene("soir",V(-6,.04f,-5.4f),-21,-5,1229);
                destination=3;
                yield return Scene("hud",V(-6,.04f,-5.4f),-21,-5,955,true);
                if(n==ArtPass.Default)
                {
                    To(Page.Pause);yield return Shot("Styles/pause");
                    To(Page.Options);yield return Shot("Styles/options");Back();Back();
                    destination=1;
                    yield return Scene("retour",V(29,.04f,-4.2f),-90,0,1130,true);
                    yield return Scene("logement",Station.At(-8.41f,4.23f,-9.31f),113,4,955,true);
                    To(Page.Inventory);yield return Shot("Styles/sac");To(Page.None);
                }
            }
            SelectStyle(0);
            yield return null;
            Confirm(ArtPass.Level==0 && world.unlocked && world.revision==revision,"Retour à la référence");
            Debug.Log("RUA_ART_OK");
            Application.Quit();
        }
    }
}
