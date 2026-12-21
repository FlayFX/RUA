using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        int DrumUnits=>world.drumUnits;
        int LooseGrams=>me.looseGrams;
        int lastDrum=-1;
        string drumHint;
        string DrumHint
        {
            get {
                if(lastDrum!=DrumUnits){lastDrum=DrumUnits;drumHint="Bassine · "+DrumWeight(DrumUnits);}
                return drumHint;
            }
        }
        int lastLoose=-1;
        string looseLabel;
        string LooseLabel
        {
            get {
                if(lastLoose!=LooseGrams){lastLoose=LooseGrams;looseLabel=lastLoose+" g";}
                return looseLabel;
            }
        }
        string DrumBlock=>Waiting("withdraw")?"Retrait en cours…":world.WithdrawBlock(me);

        static bool NearDrum(Vector3 pos)
        {
            var d=pos-Rooms.DrumBase;
            return Mathf.Abs(d.y)<.65f && d.z>-.38f && d.x<.49f && d.sqrMagnitude<4f;
        }
        void Withdraw(int grams)
        {
            if(page!=Page.Drum || DrumBlock!=null || !NearDrum(player.position))return;
            if(Act("withdraw",grams,DrumUnits)&&!party.Visiting)DrumFeedback(grams);
        }
        void DrumFeedback(int n)
        {
            if(page==Page.Drum && me.loosePocket<=9)selection=me.loosePocket-1;
            Notice("+"+n+" g   ·   "+LooseLabel+" sur toi");
        }
    }
}
