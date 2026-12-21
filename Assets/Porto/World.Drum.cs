using System.Collections.Generic;

namespace Porto
{
    public sealed partial class World
    {
        // Lot de démonstration D109. Les mondes habituels n’en reçoivent jamais.
        public const int SampleUnits=108;
        public int drumUnits;
        public bool DrumTrial=>loft && drumUnits>0;
        public bool Occupied(Member m,int index)=>m.HoldsLoose(index)||At(m.id,index)!=null;
        bool Available(string id,int index)=>At(id,index)==null && Person(id)?.HoldsLoose(index)!=true;

        public string WithdrawBlock(Member m)
        {
            if(!DrumTrial || !ShopOpen)return "Fût indisponible";
            if(!m.Allows(Member.Furniture))return "Accès au mobilier refusé";
            if(drumUnits<10)return "Moins de 1 g. Le reste est conservé.";
            if(m.looseGrams==0 && Space(m.id,1)<0)return "Libère une case dans ton sac";
            return null;
        }
        public string WithdrawLoose(Member m,int grams,int expected)
        {
            if(expected!=drumUnits)return "Stock modifié. Vérifie la quantité.";
            if(grams<1 || grams>drumUnits/10)return "Quantité indisponible";
            string error=WithdrawBlock(m);
            if(error!=null)return error;
            if(m.looseGrams==0)m.loosePocket=Space(m.id,1)+1;
            m.looseGrams+=grams;
            drumUnits-=10*grams;
            return null;
        }
        public string MoveLoose(Member m,int dest)
        {
            if(m.looseGrams<=0 || dest<0 || dest>=Capacity || At(m.id,dest)!=null)
                return "Choisis une case libre";
            m.loosePocket=dest+1;
            return null;
        }
        bool ValidDrum(HashSet<string> used)
        {
            if(drumUnits<0 || drumUnits>SampleUnits || drumUnits>0&&!loft)return false;
            int sum=drumUnits;
            foreach(var m in people)
            {
                if(m.looseGrams<0 || m.looseGrams>SampleUnits/10 || m.loosePocket<0 || m.loosePocket>Capacity ||
                   (m.looseGrams==0)!=(m.loosePocket==0))return false;
                if(m.looseGrams==0)continue;
                if(!used.Add(m.id+"/"+(m.loosePocket-1)))return false;
                sum+=m.looseGrams*10;
            }
            return sum==(DrumTrial?SampleUnits:0);
        }
    }
}
