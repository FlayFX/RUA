using System.Collections;
using System.IO;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Réserver cette mesure au lecteur isolé. Les modèles restent visibles et
        // le rendu de leurs ampoules ne change pas. Seuls les éclairages s'éteignent.
        IEnumerator LampSurfaces(string view,Vector3 lamp,Vector3 tube)
        {
            var sources=System.Array.FindAll(scenery.GetComponentsInChildren<Light>(),
                l=>l.name==Rooms.FurnishingLightName&&l.isActiveAndEnabled);
            Confirm(sources.Length==3,"Studio · trois sources mesurables");
            bool before=clean;
            clean=true;
            Texture2D lit=null,dark=null;
            try
            {
                yield return null;
                yield return new WaitForEndOfFrame();
                lit=ScreenCapture.CaptureScreenshotAsTexture();
                Confirm(lit!=null,"Studio · capture éclairée");
                string file=Path.Combine(proofDir,"ville-"+view);
                Directory.CreateDirectory(proofDir);
                File.WriteAllBytes(file+".png",lit.EncodeToPNG());
                var original=lit.GetPixels32();
                foreach(bool checkLamp in new[]{true,false})
                {
                    foreach(var source in sources)
                    {
                        bool floorLamp=Distance(source.transform.position,lamp)<.12f;
                        Confirm(floorLamp||Distance(source.transform.position,tube)<.12f,"Studio · groupe de sources");
                        source.gameObject.SetActive(floorLamp!=checkLamp);
                    }
                    yield return null;
                    yield return new WaitForEndOfFrame();
                    dark=ScreenCapture.CaptureScreenshotAsTexture();
                    Confirm(dark!=null,"Studio · capture témoin");
                    var dim=dark.GetPixels32();
                    Confirm(dim.Length==original.Length,"Studio · taille du rendu stable");
                    int brighter=0;
                    for(int i=0;i<dim.Length;i++)
                    {
                        var a=original[i];var b=dim[i];
                        if(a.r+a.g+a.b-b.r-b.g-b.b>30)brighter++;
                    }
                    string label=checkLamp?"lampadaire":"neon";
                    Debug.Log("RUA_PIXELS "+view+" "+label+" "+brighter+" / "+dim.Length);
                    File.WriteAllBytes(file+"-sans-"+label+".png",dark.EncodeToPNG());
                    Destroy(dark);dark=null;
                    Confirm(brighter>dim.Length/300,"Studio · éclairage visible du "+label+" ("+view+")");
                }
            }
            finally
            {
                foreach(var source in sources)if(source)source.gameObject.SetActive(true);
                if(lit)Destroy(lit);
                if(dark)Destroy(dark);
                clean=before;
            }
        }
    }
}
