using UnityEngine;

public static class Elements
{
    public enum Joueur
    {
        Game,
        P1,
        P2
    }
    public enum TypeTerrain
    {
        Prairie,
        GisementDePierre,
        GisementDeCharbon,
        GisementDeMetal,
        Vide
    }
    public enum TypeTuile
    {
        Chateau,
        AileDeChateau,
        Champ,
        Foret,
        MineDePierre,
        MineDeCharbon,
        MineDeMetal,
        Maison,
        Marche,
        Taverne,
        Entrepot,
        Forge,
        Moulin,
        Chapelle,
        Sanctuaire,
        Rempart,
        Canon,
        Flambeau,
        Vide
    }

    public enum TypeCarte
    {
        Ressource,
        Personnage,
    }

    public enum NomCarte
    {
        Colporteur_Nourriture,
        Colporteur_Bois,
        Colporteur_Pierre,
        Colporteur_Charbon,
        Colporteur_Metal,
        Paysan,        
        Bucheron,
        Mineur,
        Marchand,
        Tavernier,
        Charpentier,
        Batisseur,
        Architecte,
        Forgeron,
        Aumonier,
        Inquisiteur,
        Mendiant,
        Artilleur,
    }
    public enum Ressource
    {
        Nourriture,
        Bois,
        Pierre,
        Charbon,
        Metal,
        Piece,
        Aucune
    }
    public enum TypeActionPersonnage
    {
        Aucun,
        Plateau,
        Jugement,
        Autre
    }

    public enum ActionPersonnage
    {
        Semer,
        Recolter,
        Planter,
        Couper,
        Creuser,
        Extraire,
        Marchander,
        Recruter,
        Convertir,
        Celebrer,
        Promouvoir,
        Bannir,
        Bombarder,
        Manoeuvrer,
        Condamner,
        Construire_Maison,
        Construire_Marche,
        Construire_Taverne,
        Construire_Entrepot,
        Construire_Forge,
        Construire_Moulin,
        Construire_Chapelle,
        Construire_Sanctuaire,
        Construire_Rempart,
        Construire_Canon,
        Construire_Monument,
        Demolir,
        Ravitailler, 
        Reparer,
        Aucune
    }

    public static TypeActionPersonnage ObtenirTypeAction(ActionPersonnage actionCible)
    {
        switch (actionCible)
        {
            case ActionPersonnage.Semer:
            case ActionPersonnage.Recolter:
            case ActionPersonnage.Planter:
            case ActionPersonnage.Couper:
            case ActionPersonnage.Creuser:
            case ActionPersonnage.Extraire:
            case ActionPersonnage.Bombarder:
            case ActionPersonnage.Manoeuvrer:
            case ActionPersonnage.Demolir:
            case ActionPersonnage.Reparer:
            case ActionPersonnage.Convertir:
            case ActionPersonnage.Celebrer:
            case ActionPersonnage.Construire_Maison:
            case ActionPersonnage.Construire_Marche:
            case ActionPersonnage.Construire_Taverne:
            case ActionPersonnage.Construire_Entrepot:
            case ActionPersonnage.Construire_Forge:
            case ActionPersonnage.Construire_Moulin:
            case ActionPersonnage.Construire_Chapelle:
            case ActionPersonnage.Construire_Sanctuaire:
            case ActionPersonnage.Construire_Rempart:
            case ActionPersonnage.Construire_Canon:
            case ActionPersonnage.Construire_Monument:

                return TypeActionPersonnage.Plateau;

            case ActionPersonnage.Promouvoir:
            case ActionPersonnage.Bannir:
            case ActionPersonnage.Condamner:

                return TypeActionPersonnage.Jugement;

            case ActionPersonnage.Marchander:
            case ActionPersonnage.Recruter:
            case ActionPersonnage.Ravitailler:

                return TypeActionPersonnage.Autre;

            default:

                return TypeActionPersonnage.Aucun;
        }
    }
}



