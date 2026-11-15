using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static Elements;

public class PanneauActionManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;

    [Space(10)]

    // ENTETE ACTION
    [Header("<b><color=#FFDC99>ENTETE ACTION</color></b>")]
    public GameObject entete_Action_Actif;
    [Space(10)]
    public GameObject entete_Action_P1;
    public GameObject entete_Action_P2;

    [Space(10)]

    // BOUTONS ACTION
    [Header("<b><color=#FFDC99>BOUTONS ACTION</color></b>")]
    public GameObject zone_Action_Actif;
    [Space(10)]
    public GameObject zone_Action_P1;
    public GameObject zone_Action_P2;
    [Space(10)]
    public GameObject bouton_Action_Prefab;
    [Space(10)]
    public GameObject bouton_Action_Actif;
    [Space(10)]
    public GameObject bouton_Action_P1;
    public GameObject bouton_Action_P2;
    [Space(10)]
    public float espaceEntreBoutonAction;
    [Space(10)]
    private Bouton_Action boutonActionSelectionne;
    [Space(10)]
    public float taille_bouton_Action_Selectionne;
    [Space(10)]
    public float duree_Pop_Bouton_Action;
    public float taille_Max_Pop_Bouton_Action;
    public float delai_Entre_Pop_Bouton_Action;
    [Space(10)]
    public Action actionSelectionee;
    [Space(10)]
    private Coroutine coroutine_AffichagePanneauAction;
    

    [Space(10)]

    // INFOS ACTION
    [Header("<b><color=#FFDC99>INFOS ACTION</color></b>")]

    public GameObject info_Action_P1;
    public GameObject info_Action_P2;
    [Space(10)]
    public GameObject info_Action_Actif;


    


    
    // ============================================================
    // PANNEAU ACTION
    // ============================================================
    public void AfficherPanneauAction(Carte carteCible)
    {
        Debug.Log($"<b><color=#FFFF00> --> Affichage du panneau action : {carteCible.carteData.nom}</color></b>");

        if (coroutine_AffichagePanneauAction != null)
        {
            StopCoroutine(coroutine_AffichagePanneauAction);
            coroutine_AffichagePanneauAction = null;
        }

        
        AfficherEnteteAction(carteCible);

        switch (carteCible.carteData.nom)
        {
            case NomCarte.Paysan:
            case NomCarte.Bucheron:
            case NomCarte.Mineur:
            case NomCarte.Charpentier:
            case NomCarte.Batisseur:
            case NomCarte.Architecte:
            case NomCarte.Forgeron:
            case NomCarte.Aumonier:
            case NomCarte.Magistrat:
            case NomCarte.Mendiant:
            case NomCarte.Artilleur:
            case NomCarte.Assassin:
                coroutine_AffichagePanneauAction = StartCoroutine(Demander_Affichage_BoutonActionPlateau_Coroutine(carteCible));
                break;
            case NomCarte.Marchand:
                coroutine_AffichagePanneauAction = StartCoroutine(Demander_Ouverture_PanneauMarche_Coroutine());
                break;
            case NomCarte.Tavernier:
                coroutine_AffichagePanneauAction = StartCoroutine(Demander_Ouverture_PanneauRecrut_Coroutine());
                break;
            case NomCarte.Colporteur_Nourriture:
            case NomCarte.Colporteur_Bois:
            case NomCarte.Colporteur_Pierre:
            case NomCarte.Colporteur_Charbon:
            case NomCarte.Colporteur_Metal:
                coroutine_AffichagePanneauAction = StartCoroutine(Demander_Ouverture_PanneauImporter_Coroutine(carteCible.ressource, carteCible.nombreDeRessources));

                break;
        }
    }

    public void MasquerPanneauAction()
    {
        if (coroutine_AffichagePanneauAction != null)
        {
            StopCoroutine(coroutine_AffichagePanneauAction);
            coroutine_AffichagePanneauAction = null;
        }

        MasquerEnteteAction();
        GM.PMM.Fermer_PanneauMarche();
        GM.PIM.Fermer_PanneauImporter();
        GM.PRM.Fermer_PanneauRecrut();
        Detruire_BoutonsActionPlateau();
    }

    // ============================================================
    // ENETE ACTIONS
    // ============================================================

    public void AfficherEnteteAction(Carte carteCible)
    {
        entete_Action_Actif.GetComponent<SpriteRenderer>().sprite = carteCible.carteData.sprite_EnteteAction;
    }

    public void MasquerEnteteAction()
    {
        entete_Action_Actif.GetComponent<SpriteRenderer>().sprite = null;
    }

    // ============================================================
    // PANNEAU MARCHE
    // ============================================================

    public IEnumerator Demander_Ouverture_PanneauMarche_Coroutine()
    {
        GM.PMM.Ouvrir_PanneauMarche();
        yield return null;
    }

    // ============================================================
    // PANNEAU COLPORTEUR
    // ============================================================

    public IEnumerator Demander_Ouverture_PanneauImporter_Coroutine(Ressource ressourceCible,int nbRessourceCible)
    {
        GM.PIM.Ouvrir_PanneauImporter(ressourceCible, nbRessourceCible);
        yield return null;
    }

    // ============================================================
    // PANNEAU RECRUT
    // ============================================================
    public IEnumerator Demander_Ouverture_PanneauRecrut_Coroutine()
    {
        GM.PRM.Ouvrir_PanneauRecrut();
        yield return null;
    }

    // ============================================================
    // BOUTONS ACTIONS PLATEAU
    // ============================================================

    public IEnumerator Demander_Affichage_BoutonActionPlateau_Coroutine(Carte carteCible)
    {
        int nbBoutons = carteCible.carteData.liste_Sprite_Bouton_Action.Count;
        Vector3 positionCentre = zone_Action_Actif.transform.position;

        for (int i = 0; i < nbBoutons; i++)
        {
            float decalage = espaceEntreBoutonAction + carteCible.carteData.liste_Sprite_Bouton_Action[i].bounds.size.x;
            float decalageX = (i - (nbBoutons - 1) / 2f) * decalage;
            Vector3 position = positionCentre + new Vector3(decalageX, 0f, 0f);

            GameObject bouton = Instantiate(bouton_Action_Prefab, position, Quaternion.identity, bouton_Action_Actif.transform);

            Bouton_Action boutonAction = bouton.GetComponent<Bouton_Action>();
            boutonAction.sprite_Desselectionne = carteCible.carteData.liste_Sprite_Bouton_Action[i];
            boutonAction.sprite_Selectionne = carteCible.carteData.liste_Sprite_BoutonSelect_Action[i];
            boutonAction.sprite_Info_Action = carteCible.carteData.liste_Sprite_Info_Action[i];
            boutonAction.action = carteCible.carteData.liste_Action[i];
            boutonAction.PAM = this;

            boutonAction.Deselectionner();

            boutonAction.DemarrerAnimationPop();

            Determiner_Accessibilite_BoutonAction(boutonAction);

            yield return new WaitForSeconds(delai_Entre_Pop_Bouton_Action);
        }
    }
    // ============================================================
    // DEFINIR ACCESSIBILITE DES BOUTONS ACTION
    // ============================================================

    public bool Determiner_Accessibilite_BoutonAction(Bouton_Action boutonActionCible)
    {
        if (Action_Possible(boutonActionCible.action))
        {
            boutonActionCible.gameObject.GetComponent<BoxCollider2D>().enabled = true;
            boutonActionCible.sr_Image.color = GM.BM.couleur_Bout_Accessible;
            return true;
        }
        else
        {
            boutonActionCible.gameObject.GetComponent<BoxCollider2D>().enabled = false;
            boutonActionCible.sr_Image.color = GM.BM.couleur_Bout_Inaccessible;
            return false;
        }
    }

    public bool Action_Possible(Action actionCible)
    {
        switch (actionCible)
        {
            case Action.Semer:
            case Action.Planter:
            case Action.Construire_Canon:
            case Action.Construire_Chapelle:
            case Action.Construire_Entrepot:
            case Action.Construire_Forge:
            case Action.Construire_Maison:
            case Action.Construire_Marche:
            case Action.Construire_Monument:
            case Action.Construire_Moulin:
            case Action.Construire_Rempart:
            case Action.Construire_Taverne:
            case Action.Construire_Tribunal:

                for (int x = 0; x < GM.PM.grillePlateau.GetLength(0); x++)
                {
                    for (int y = 0; y < GM.PM.grillePlateau.GetLength(1); y++)
                    {
                        if (GM.PM.EstInoccupeeEtAdjacenteAUneCaseOccupee(GM.PM.grillePlateau, x, y, GM.joueurActif))
                            return true;
                    }
                }

                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucune case libre adjacente.</color></b>");
                return false;

            case Action.Creuser:
                for (int x = 0; x < GM.PM.grillePlateau.GetLength(0); x++)
                {
                    for (int y = 0; y < GM.PM.grillePlateau.GetLength(1); y++)
                    {
                        if (GM.PM.EstInoccupeeEtAdjacenteAUneCaseOccupee(GM.PM.grillePlateau, x, y, GM.joueurActif) && GM.PM.grillePlateau[x,y].estUnGisement == true)
                            return true;
                    }
                }

                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucune case libre adjacente.</color></b>");
                return false;

            case Action.Recolter:

                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Champ && caseCible.niveau >= GM.PM.GetTuileData(caseCible.case_TypeTuile).tuileNiveauMinimumRecoltable)
                    {
                        return true;
                    }
                }
                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucun champ recoltable.</color></b>");
                return false;

            case Action.Couper:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Foret && caseCible.niveau >= GM.PM.GetTuileData(caseCible.case_TypeTuile).tuileNiveauMinimumRecoltable)
                    {
                        return true;
                    }
                }
                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucune fôret recoltable.</color></b>");
                return false;

            case Action.Extraire:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.MineDePierre || caseCible.case_TypeTuile == TypeTuile.MineDeCharbon || caseCible.case_TypeTuile == TypeTuile.MineDeMetal)
                    {
                        if(caseCible.niveau >= GM.PM.GetTuileData(caseCible.case_TypeTuile).tuileNiveauMinimumRecoltable)
                        {
                            return true;
                        }
                    }
                }
                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucune mine recoltable.</color></b>");
                return false;
        }

        return true;
    }

    // ============================================================
    // DETRUIRE BOUTONS ACTION
    // ============================================================

    public void Detruire_BoutonsActionPlateau()
    {
        DeselectionnerBoutonAction();

        for (int i = bouton_Action_Actif.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(bouton_Action_Actif.transform.GetChild(i).gameObject);
        }
    }

    // ============================================================
    // DEFINIR ACTION SELECTIONEE
    // ============================================================

    public void DefinirActionSelectionnee(Action actionCible)
    {
        actionSelectionee = actionCible;
    }

    // ============================================================
    // SELECTION ET DESELECTION DES BOUTONS ACTIONS
    // ============================================================

    public void SelectionnerBoutonAction(Bouton_Action boutonCible)
    {
        if (boutonCible == null) return;

        if (boutonActionSelectionne == boutonCible)
        {
            DeselectionnerBoutonAction();
            return;
        }

        DeselectionnerBoutonAction();

        boutonActionSelectionne = boutonCible;
        boutonActionSelectionne.Selectionner();

        DefinirActionSelectionnee(boutonCible.action);
        AfficherInfoAction(boutonActionSelectionne);
        GM.PM.DefinirCaseSelectionables();
    }

    public void DeselectionnerBoutonAction()
    {
        if (boutonActionSelectionne == null) return;

        boutonActionSelectionne.Deselectionner();
        boutonActionSelectionne = null;

        MasquerInfoAction();
        GM.PM.RendreToutesLesCases_NonSelectionables();
    }

    public void AfficherInfoAction(Bouton_Action boutonCible)
    {
        info_Action_Actif.GetComponent<SpriteRenderer>().sprite = boutonCible.sprite_Info_Action;
    }

    public void MasquerInfoAction()
    {
        info_Action_Actif.GetComponent<SpriteRenderer>().sprite = null;
    }

    public void ValiderAction(Case caseCible)
    {
        GM.interaction_Verrouillee = true;

        switch (actionSelectionee)
        {
            case Action.Semer:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Champ);
                break;

            case Action.Recolter:
                if(caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.Champ).tuileNiveauMinimumRecoltable)
                {
                    GM.SM.ModifierScore(GM.joueurActif, Ressource.Nourriture, GM.PM.GetTuileData(TypeTuile.Champ).nbRessourcesRecolte);
                    GM.PM.SuprimerTuile(caseCible);
                }
                break;

            case Action.Planter:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Foret);
                break;

            case Action.Couper:

                if (caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.Foret).tuileNiveauMinimumRecoltable)
                {
                    GM.SM.ModifierScore(GM.joueurActif, Ressource.Bois, GM.PM.GetTuileData(TypeTuile.Foret).nbRessourcesRecolte);
                    GM.PM.SuprimerTuile(caseCible);
                }
                break;

            case Action.Creuser:
                if (caseCible.case_TypeTerrain == TypeTerrain.GisementDePierre)
                {
                    GM.PM.PlacerTuile(caseCible, TypeTuile.MineDePierre);
                }
                else if (caseCible.case_TypeTerrain == TypeTerrain.GisementDeCharbon)
                {
                    GM.PM.PlacerTuile(caseCible, TypeTuile.MineDeCharbon);
                }
                else if (caseCible.case_TypeTerrain == TypeTerrain.GisementDeMetal)
                {
                    GM.PM.PlacerTuile(caseCible, TypeTuile.MineDeMetal);
                }
                else return;
                break;

            case Action.Extraire:

                if (caseCible.case_TypeTuile == TypeTuile.MineDePierre  && caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.MineDePierre).tuileNiveauMinimumRecoltable)
                {
                    GM.SM.ModifierScore(GM.joueurActif, Ressource.Pierre, GM.PM.GetTuileData(TypeTuile.MineDePierre).nbRessourcesRecolte);
                }
                else if (caseCible.case_TypeTuile == TypeTuile.MineDeCharbon && caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.MineDeCharbon).tuileNiveauMinimumRecoltable)
                {
                    GM.SM.ModifierScore(GM.joueurActif, Ressource.Charbon, GM.PM.GetTuileData(TypeTuile.MineDeCharbon).nbRessourcesRecolte);
                }
                else if (caseCible.case_TypeTuile == TypeTuile.MineDeMetal && caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.MineDeMetal).tuileNiveauMinimumRecoltable)
                {
                    GM.SM.ModifierScore(GM.joueurActif, Ressource.Metal, GM.PM.GetTuileData(TypeTuile.MineDeMetal).nbRessourcesRecolte);
                }
                break;

            case Action.Construire_Maison:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Maison);
                break;

            case Action.Construire_Marche:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Marche);
                break;

            case Action.Construire_Taverne:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Taverne);
                break;

            case Action.Construire_Entrepot:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Entrepot);
                break;

            case Action.Construire_Forge:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Forge);
                break;

            case Action.Construire_Moulin:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Moulin);
                break;

            case Action.Construire_Chapelle:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Chapelle);
                break;

            case Action.Construire_Tribunal:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Tribunal);
                break;

            case Action.Construire_Rempart:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Rempart);
                break;

            case Action.Construire_Canon:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Canon);
                break;

            case Action.Construire_Monument:
                GM.PM.PlacerTuile(caseCible, TypeTuile.Monument);
                break;
        }

        GM.PM.RendreToutesLesCases_NonSelectionables();
        ValiderFinAction();
    }

    // ============================================================
    // FIN D'ACTION
    // ============================================================

    public void ValiderFinAction()
    {
        StartCoroutine(ValiderFinAction_Coroutine());
    }

    public IEnumerator ValiderFinAction_Coroutine()
    {
        yield return new WaitForSeconds(GM.tempsAvantFinAction);

        if (GM.MM.carteSelectionnee.carteData.type == TypeCarte.Personnage)
        {
            yield return StartCoroutine(GM.MM.Defausser_CarteSelectionnee_Coroutine(GM.MM.carteSelectionnee));
        }
        else
        {
            yield return StartCoroutine(GM.MM.Ecarter_CarteSelectionnee_Coroutine(GM.MM.carteSelectionnee));
        }
        GM.MM.carteSelectionnee = null;

        GM.interaction_Verrouillee = false;

        GM.MM.DefinirAccessibiliteDesCarte();
    }
}
