using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using static Elements;


public class PlateauManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;

    [Space(10)]

    // PARAMETRES DU PLATEAU
    [Header("<b><color=#FFDC99>PARAMETRES DU PLATEAU</color></b>")]
    public int nbColonnes;
    public int nbLignes;
    public float largeur_Case;
    public float hauteur_Case;
    public Vector3 plateauAncrage;
    public Case[,] grillePlateau; // tableau pour stocker les cases
    public GameObject casePlateau_Prefab;
    public Tuiles_DataBase tuilesDatabase;
    public Terrains_DataBase terrainsDatabase;

    [Space(10)]

    public Case caseSelectionnee;

    [Space(10)]

    // PARAMETRES DE PLACEMENT DES GISEMENTS
    
    HashSet<Vector2Int> casesAvecGisement = new HashSet<Vector2Int>();

    [Space(10)]
    [Header("<b><color=#FFDC99>ACCESSOIRES DU PLATEAU</color></b>")]
    public GameObject pictoCarte;
    public ParticleSystem PS_ExplosionCase;


    // ============================================================
    // INITIALISATION DU PLATEAU DE JEU
    // ============================================================
    public void InitialiserPlateauDeJeu()
    {
        Debug.Log("<b><color=#ACFF80> --> Initialisation du plateau de jeu</color></b>");
        grillePlateau = CreerGrilleDeCase(nbColonnes, nbLignes);
        ConstruirePlateaudeDepart();
    }

    public Case[,] CreerGrilleDeCase(int colonnes, int lignes)
    {
        Case[,] nouvelleGrille = new Case[colonnes, lignes];

        for (int x = 0; x < colonnes; x++)
        {
            for (int y = 0; y < lignes; y++)
            {
                GameObject caseGO = caseGO = Instantiate(casePlateau_Prefab);
                Case caseScript = caseGO.GetComponent<Case>();

                caseScript.GM = GM;

                caseScript.grille_X = x;
                caseScript.grille_Y = y;
                caseScript.position_X = x * largeur_Case;
                caseScript.position_Y = y * hauteur_Case;

                Vector3 positionCase = new Vector3(caseScript.position_X, -caseScript.position_Y, 0) + plateauAncrage;
                caseGO.transform.position = positionCase;

                caseScript.case_Cadre_Couleur_Joueur = caseGO.transform.Find("Cadre_Couleur_Joueur").gameObject;
                caseScript.case_Cadre_Couleur_Joueur.GetComponent<SpriteRenderer>().color = GM.couleur_Game;

                caseScript.case_LumSelect = caseGO.transform.Find("case_LumSelect").gameObject;
                caseScript.DefinirSelectionable(false);

                GM.RM.AjouterCaseAuRegistre(Joueur.Game, caseScript);

                nouvelleGrille[x, y] = caseScript;
            }
        }

        return nouvelleGrille;
    }

    void ConstruirePlateaudeDepart()
    {
        PlacerTerrainPrairieEnDebutDePartie();
        PlacerLes3GisementsEnDebutDePartie();
        //PlacerTerrainGisementEnDebutDePartie();

        PlacerTuilesChateauEnDebutDePartie(Joueur.P1);
        PlacerTuilesChateauEnDebutDePartie(Joueur.P2);
    }

    void PlacerTerrainPrairieEnDebutDePartie()
    {
        for (int x = 0; x < grillePlateau.GetLength(0); x++)
        {
            for (int y = 0; y < grillePlateau.GetLength(1); y++)
            {
                Case caseCible = grillePlateau[x, y];

                if (caseCible.estOccupee)
                    continue;

                caseCible.InitialiserNouveauTerrain(TypeTerrain.Prairie);
            }
        }
    }

    void PlacerTuilesChateauEnDebutDePartie(Joueur proprietaire)
    {
        int colonne;

        // joueur 1 à gauche
        if (proprietaire == Joueur.P1)
        {
            colonne = 0;
        }
        // joueur 2 à droite
        else
        {
            colonne = nbColonnes - 1;
        }

        Case caseChateau_Haut = grillePlateau[colonne, 1];
        Case caseChateau_Centre = grillePlateau[colonne, 2];
        Case caseChateau_Bas = grillePlateau[colonne, 3];

        caseChateau_Haut.InitialiserNouvelleTuile(proprietaire, TypeTuile.AileDeChateau);
        caseChateau_Centre.InitialiserNouvelleTuile(proprietaire, TypeTuile.Chateau);
        caseChateau_Bas.InitialiserNouvelleTuile(proprietaire, TypeTuile.AileDeChateau);
    }

    public void PlacerLes3GisementsEnDebutDePartie()
    {
        PLacerGisement(TypeTerrain.GisementDePierre,1);
        PLacerGisement(TypeTerrain.GisementDeCharbon,2);
        PLacerGisement(TypeTerrain.GisementDeMetal,3);

        PLacerGisement(TypeTerrain.GisementDePierre, 8);
        PLacerGisement(TypeTerrain.GisementDeCharbon, 7);
        PLacerGisement(TypeTerrain.GisementDeMetal, 6);
    }

    public void PLacerGisement(TypeTerrain GisementCible,int colonneCible)
    {
        int ligneCible = UnityEngine.Random.Range(0, nbLignes);
        grillePlateau[colonneCible, ligneCible].InitialiserNouveauTerrain(GisementCible);
    }
    
    /*void PlacerTerrainGisementEnDebutDePartie()
    {
        HashSet<Vector2Int> casesUtilisees = new HashSet<Vector2Int>();

        // ZONE 1 : ligne 0, colonnes 0 à 4
        PlacerGisementsDansLesZones(0, 0, 0, 4, -1, false, casesUtilisees);

        // ZONE 2 : ligne 0, colonnes 5 à 9
        PlacerGisementsDansLesZones(0, 0, 5, 9, 1, false, casesUtilisees);

        // ZONE 3 : lignes 1 à 3, colonnes 1 à 4
        PlacerGisementsDansLesZones(2, 3, 1, 4, -1, true, casesUtilisees);

        // ZONE 4 : lignes 1 à 3, colonnes 5 à 9
        PlacerGisementsDansLesZones(2, 3, 5, 9, 1, true, casesUtilisees);

        // ZONE 5 : ligne 4, colonnes 0 à 4
        PlacerGisementsDansLesZones(4, 4, 0, 4, -1, false, casesUtilisees);

        // ZONE 6 : ligne 4, colonnes 5 à 9
        PlacerGisementsDansLesZones(4, 4, 5, 9, 1, false, casesUtilisees);
    }*/

    /*void PlacerGisementsDansLesZones(int ligneMin, int ligneMax, int colonneMin, int colonneMax, int pierreSens, bool uneCaseParLigne, HashSet<Vector2Int> casesUtilisees)
    {
        List<Vector2Int> casesDisponibles = new List<Vector2Int>();

        // Récupérer les cases libres de la zone
        for (int y = ligneMin; y <= ligneMax; y++)
        {
            for (int x = colonneMin; x <= colonneMax; x++)
            {
                Vector2Int position = new Vector2Int(x, y);

                if (!grillePlateau[x, y].estOccupee && !casesUtilisees.Contains(position))
                    casesDisponibles.Add(position);
            }
        }

        // Mélanger les cases disponibles
        for (int i = casesDisponibles.Count - 1; i > 0; i--)
        {
            int index = UnityEngine.Random.Range(0, i + 1);
            Vector2Int temporaire = casesDisponibles[i];
            casesDisponibles[i] = casesDisponibles[index];
            casesDisponibles[index] = temporaire;
        }

        // Sélectionner 3 cases différentes
        List<Vector2Int> casesChoisies = new List<Vector2Int>();

        foreach (Vector2Int position in casesDisponibles)
        {
            if (uneCaseParLigne && casesChoisies.Exists(p => p.y == position.y))
                continue;

            casesChoisies.Add(position);

            if (casesChoisies.Count == 3)
                break;
        }

        List<TypeTerrain> gisements = new List<TypeTerrain>
    {
        TypeTerrain.GisementDePierre,
        TypeTerrain.GisementDeCharbon,
        TypeTerrain.GisementDeMetal
    };

        // Placer la pierre sur la colonne extrême
        int indexPierre = 0;

        for (int i = 1; i < casesChoisies.Count; i++)
        {
            if ((pierreSens == -1 && casesChoisies[i].x < casesChoisies[indexPierre].x) ||
                (pierreSens == 1 && casesChoisies[i].x > casesChoisies[indexPierre].x))
            {
                indexPierre = i;
            }
        }

        Vector2Int positionPierre = casesChoisies[indexPierre];

        grillePlateau[positionPierre.x, positionPierre.y].InitialiserNouveauTerrain(TypeTerrain.GisementDePierre);
        casesUtilisees.Add(positionPierre);
        casesChoisies.RemoveAt(indexPierre);
        gisements.Remove(TypeTerrain.GisementDePierre);

        // Placer le charbon et le métal aléatoirement
        foreach (Vector2Int position in casesChoisies)
        {
            int index = UnityEngine.Random.Range(0, gisements.Count);
            TypeTerrain type = gisements[index];

            grillePlateau[position.x, position.y].InitialiserNouveauTerrain(type);
            casesUtilisees.Add(position);
            gisements.RemoveAt(index);
        }
    }
    */
    
    // ============================================================
    // ACCES AU DONNEES DES TUILES
    // ============================================================
    
    public Case GetCase_GrillePlateau(int x, int y)
    {
        return grillePlateau[x, y];
    }

    public Terrain_Data GetTerrainData(TypeTerrain type)
    {
        Terrain_Data data = terrainsDatabase.liste_Terrains.Find(t => t.type == type);

        if (data == null)
            Debug.LogError("Aucune TerrainData pour : " + type);

        return data;
    }

    public Tuile_Data GetTuileData(TypeTuile type)
    {
        Tuile_Data data = tuilesDatabase.liste_Tuiles.Find(t => t.type == type);

        if (data == null)
            Debug.LogError("Aucune TuileData pour : " + type);

        return data;
    }

    // ============================================================
    // SELECTION DE CASE
    // ============================================================

    public bool EstUneCaseAdjacenteA(Case caseCible, Predicate<Case> condition = null)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0)
                    continue;

                int voisinX = caseCible.grille_X + dx;
                int voisinY = caseCible.grille_Y + dy;

                if (voisinX < 0 || voisinX >= grillePlateau.GetLength(0) ||
                    voisinY < 0 || voisinY >= grillePlateau.GetLength(1))
                    continue;

                Case caseReferente = grillePlateau[voisinX, voisinY];

                if (condition == null || condition(caseReferente))
                    return true;
            }
        }

        return false;
    }

    public void RendreSelectionableLesCasesLibresAutourDeCaseCentrale(Case caseCentrale)
    {
        caseCentrale.GetComponent<Case>().DefinirSelectionable(false);

        for (int x = 0; x < GM.PM.grillePlateau.GetLength(0); x++)
        {
            for (int y = 0; y < GM.PM.grillePlateau.GetLength(1); y++)
            {
                Case caseCible = grillePlateau[x, y];

                if (EstUneCaseAdjacenteA(caseCible, caseReferente => caseReferente == caseCentrale)
                    && !caseCible.estOccupee)
                {
                    caseCible.GetComponent<Case>().DefinirSelectionable(true);
                }
            }
        }
    }

    public void DefinirCasesSelectionables(ActionPersonnage actionCible)
    {
        int colonnes = grillePlateau.GetLength(0);
        int lignes = grillePlateau.GetLength(1);

        Debug.Log($"<b><color=#ACFF80> --> Eclairage des cases selectionables pour l'action : {GM.PAM.actionSelectionee} </color></b>");
        

        //RendreToutesLesCases_NonSelectionables();
        switch (actionCible)
        {
            case ActionPersonnage.Semer :
            case ActionPersonnage.Planter:
            case ActionPersonnage.Construire_Canon:
            case ActionPersonnage.Construire_Chapelle:
            case ActionPersonnage.Construire_Entrepot:
            case ActionPersonnage.Construire_Forge:
            case ActionPersonnage.Construire_Maison:
            case ActionPersonnage.Construire_Marche:
            case ActionPersonnage.Construire_Monument:
            case ActionPersonnage.Construire_Moulin:
            case ActionPersonnage.Construire_Rempart:
            case ActionPersonnage.Construire_Taverne:
            case ActionPersonnage.Construire_Sanctuaire:

                for (int x = 0; x < colonnes; x++)
                {
                    for (int y = 0; y < lignes; y++)
                    {
                        Case caseCible = grillePlateau[x, y];

                        if (EstUneCaseAdjacenteA(caseCible, caseReferente => caseReferente.estOccupee && caseReferente.case_Proprietaire == GM.joueurActif)
                            && !caseCible.estOccupee && !caseCible.estUnGisement)
                        {
                            caseCible.GetComponent<Case>().DefinirSelectionable(true);
                        }
                    }
                }
                break;

            case ActionPersonnage.Creuser:
                
                for (int x = 0; x < colonnes; x++)
                {
                    for (int y = 0; y < lignes; y++)
                    {
                        Case caseCible = grillePlateau[x, y];

                        if (EstUneCaseAdjacenteA(caseCible, caseReferente => caseReferente.estOccupee && caseReferente.case_Proprietaire == GM.joueurActif) 
                            && caseCible.estUnGisement && !caseCible.estOccupee)
                        {
                            caseCible.GetComponent<Case>().DefinirSelectionable(true);
                        }
                    }
                }
                break;

            case ActionPersonnage.Recolter:

                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Champ && caseCible.niveau >= GetTuileData(caseCible.case_TypeTuile).tuileNiveauMinimumRecoltable)
                    {
                        caseCible.DefinirSelectionable(true);
                    }

                    if (caseCible.case_TypeTuile == TypeTuile.Moulin && EstUneCaseAdjacenteA(caseCible, caseReferente => caseReferente.case_TypeTuile == TypeTuile.Champ && caseReferente.case_Proprietaire == GM.joueurActif && caseReferente.niveau >= GetTuileData(caseReferente.case_TypeTuile).tuileNiveauMinimumRecoltable))
                    {
                        caseCible.DefinirSelectionable(true);
                    }
                }
                break;

            case ActionPersonnage.Couper:

                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Foret && caseCible.niveau >= GetTuileData(caseCible.case_TypeTuile).tuileNiveauMinimumRecoltable)
                    {
                        caseCible.DefinirSelectionable(true);
                    }
                }
                break;

            case ActionPersonnage.Extraire:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.MineDePierre || caseCible.case_TypeTuile == TypeTuile.MineDeCharbon || caseCible.case_TypeTuile == TypeTuile.MineDeMetal)
                    {
                        if (caseCible.niveau >= GetTuileData(caseCible.case_TypeTuile).tuileNiveauMinimumRecoltable)
                        {
                            caseCible.DefinirSelectionable(true);
                        }
                    }
                }
                break;

            case ActionPersonnage.Bombarder:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Canon && !caseCible.GetComponent<Canon>().estEnraye)
                    {
                        caseCible.DefinirSelectionable(true);
                    }
                }

                break;

            case ActionPersonnage.Manoeuvrer:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Canon && !caseCible.GetComponent<Canon>().estEnraye)
                    {
                        if (EstUneCaseAdjacenteA(caseCible, c => !c.estOccupee))
                        {
                            caseCible.DefinirSelectionable(true);
                        }
                    }
                }
                break;

            case ActionPersonnage.Reparer:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Canon)
                    {
                        if (caseCible.GetComponent<Canon>().estEnraye)
                        {
                            caseCible.DefinirSelectionable(true);
                        }
                    }
                }
                break;

            case ActionPersonnage.Demolir:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile != TypeTuile.Chateau && caseCible.case_TypeTuile != TypeTuile.AileDeChateau)
                    {
                        caseCible.DefinirSelectionable(true);
                    }
                }
                break;
        }
    }

    public void RendreToutesLesCases_NonSelectionables()
    {
        Debug.Log($"<b><color=#ACFF80> --> Toutes les cases sont rendues non séléctionnable  </color></b>");
        int colonnes = grillePlateau.GetLength(0);
        int lignes = grillePlateau.GetLength(1);
        for (int x = 0; x < colonnes; x++)
        {
            for (int y = 0; y < lignes; y++)
            {
                grillePlateau[x, y].GetComponent<Case>().DefinirSelectionable(false);
            }
        }
        caseSelectionnee = null;
    }

    public void DefinirCaseSelectionnee(Case caseCible)
    {
        Debug.Log($"<b><color=#ACFF80> --> case séléctionée : {caseCible.case_TypeTuile} ( X: {caseCible.grille_X} / Y: {caseCible.grille_Y}) </color></b>");
        caseSelectionnee = caseCible;
    }

    // ============================================================
    // ACTIONS
    // ============================================================

    public IEnumerator PlacerTuile(Case caseCible, TypeTuile tuileCible)
    {
        Debug.Log($"<b><color=#ACFF80> --> La tuile de type : {tuileCible} est placé sur la case ( X: {caseCible.grille_X} / Y: {caseCible.grille_Y})</color></b>");
        caseCible.case_Proprietaire = GM.joueurActif;
        GM.RM.TransfererCaseDeRegistre(caseCible, GM.joueurActif);
        GM.SM.ModifierNombreDeBatiment(GM.joueurActif, tuileCible, 1);
        caseCible.InitialiserNouvelleTuile(caseCible.case_Proprietaire, tuileCible);
        caseCible.AnimerPoseNouvelleTuile();
        yield return null;
    }

    public void SupprimerTuile(Joueur joueurCible, Case caseCible)
    {
        caseCible.niveau = 0;
        caseCible.case_vie = 0;
        caseCible.case_Proprietaire = Joueur.Game;
        GM.RM.TransfererCaseDeRegistre(caseCible, Joueur.Game);

        TypeTuile tuileCible = caseCible.case_TypeTuile;
        caseCible.InitialiserNouvelleTuile(caseCible.case_Proprietaire, TypeTuile.Vide);

        GM.SM.ModifierNombreDeBatiment(joueurCible, tuileCible, -1);
    }

    public void ExplosionCase(Joueur joueurCible,Case caseCible)
    {
        PS_ExplosionCase.transform.position = caseCible.transform.position;
        Instantiate(PS_ExplosionCase);
    }

    public void DeplacerTuile(Case caseDepartCible,Case caseDestinationCible)
    {
        StartCoroutine (PlacerTuile(caseDestinationCible, caseDepartCible.case_TypeTuile));
        caseDestinationCible.niveau = caseDepartCible.niveau;
        caseDestinationCible.case_vie = caseDepartCible.case_vie;
        caseDestinationCible.MiseAJourVisuelCase();

        StartCoroutine(caseDepartCible.FaireDisparaitreTuile());

    }
}
