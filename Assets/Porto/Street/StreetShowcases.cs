namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        void PublicInterior(CityPlan.Lot lot)
        {
            if(lot.name=="Chez Alma")Alma(lot);
            else if(lot.name=="La Rotonde")Rotonde(lot);
            else if(lot.name=="Bar du Port")PortBistro(lot);
            else if(lot.name=="Le Silo")SiloClub(lot);
            else if(lot.name=="Velours")Velours(lot);
            else if(lot.name=="Casino Bellevue")Bellevue(lot);
            else if(lot.Agency)Agency(lot);
            else if(lot.name=="Armurerie")Blason(lot);
            else if(lot.name=="Le Casse")Bagagerie(lot);
            else if(lot.name=="Poste")Poste(lot);
            else if(lot.name=="Outillage")Outillage(lot);
            else if(lot.name=="Garage")GarageOuvert(lot);
            else if(lot.name=="Serres du Canal")SerresOuvertes(lot);
            else if(lot.name=="Commissariat")CommissariatOuvert(lot);
            else if(lot.name=="Les Archives")ArchivesOuvertes(lot);
            else if(lot.name=="Maison de quartier"){MaisonForges(lot);MobilierForges();}
            else throw new System.InvalidOperationException(lot.name);
        }
    }
}
