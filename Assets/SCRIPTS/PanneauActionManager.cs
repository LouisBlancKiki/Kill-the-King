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
    // MANAGERS
    [Header("<b><color=#FFDC99>ACTION</color></b>")]
    public ActionPersonnage actionSelectionee;

    public Coroutine coroutine_AffichagePanneauAction;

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
    public GameObject conteneur_Boutons_Action_Actif;
    [Space(10)]
    public GameObject conteneur_Boutons_Action_P1;
    public GameObject conteneur_Boutons_Action_P2;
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

    // INFOS ACTION
    [Header("<b><color=#FFDC99>INFOS ACTION</color></b>")]

    public GameObject info_Action_P1;
    public GameObject info_Action_P2;
    [Space(10)]
    public GameObject info_Action_Actif;

    Case caseCanonAManoeuvrer;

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
            case NomCarte.Inquisiteur:
            case NomCarte.Mendiant:
            case NomCarte.Artilleur:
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
                coroutine_AffichagePanneauAction = StartCoroutine(Demander_Ouverture_PanneauImporter_Coroutine(carteCible.ressourceTransportees, carteCible.nombreDeRessourcesTransportees));
                break;
        }
    }

    public void MasquerPanneauAction()
    {
        Debug.Log($"<b><color=#FFFF00> --> Masquage du panneau action </color></b>");

        if (coroutine_AffichagePanneauAction != null)
        {
            StopCoroutine(coroutine_AffichagePanneauAction);
            coroutine_AffichagePanneauAction = null;
        }

        MasquerEnteteAction();
        MasquerInfoAction();
        DetruireTousLesBoutonsAction(); 
        GM.PMM.Fermer_PanneauMarche();
        GM.PIM.Fermer_PanneauImporter();
        GM.PRM.Fermer_PanneauRecrut();
        GM.PJM.AnnulerJugement();
        GM.PM.RendreToutesLesCases_NonSelectionables();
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

            GameObject bouton = Instantiate(bouton_Action_Prefab, position, Quaternion.identity, conteneur_Boutons_Action_Actif.transform);

            Bouton_Action boutonAction = bouton.GetComponent<Bouton_Action>();

            boutonAction.GM = GM;

            boutonAction.action = carteCible.carteData.liste_Action[i];
            boutonAction.type_action = ObtenirTypeAction(boutonAction.action);

            boutonAction.sprite_Desselectionne = carteCible.carteData.liste_Sprite_Bouton_Action[i];
            boutonAction.sprite_Selectionne = carteCible.carteData.liste_Sprite_BoutonSelect_Action[i];
            boutonAction.sprite_Info_Action = carteCible.carteData.liste_Sprite_Info_Action[i];
            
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

    public bool Action_Possible(ActionPersonnage actionCible)
    {
        switch (actionCible)
        {
            case ActionPersonnage.Semer:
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

                for (int x = 0; x < GM.PM.grillePlateau.GetLength(0); x++)
                {
                    for (int y = 0; y < GM.PM.grillePlateau.GetLength(1); y++)
                    {
                        Case caseCible = GM.PM.grillePlateau[x, y];
                        if (GM.PM.EstUneCaseAdjacenteA(caseCible, caseReferente => caseReferente.estOccupee && caseReferente.case_Proprietaire == GM.joueurActif))
                            return true;
                    }
                }

                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucune case libre adjacente.</color></b>");
                return false;

            case ActionPersonnage.Creuser:
                for (int x = 0; x < GM.PM.grillePlateau.GetLength(0); x++)
                {
                    for (int y = 0; y < GM.PM.grillePlateau.GetLength(1); y++)
                    {
                        Case caseCible = GM.PM.grillePlateau[x, y];
                        if (GM.PM.EstUneCaseAdjacenteA(caseCible, caseReferente => caseReferente.estOccupee && caseReferente.case_Proprietaire == GM.joueurActif)
                            && caseCible.estUnGisement == true)
                            return true;
                    }
                }

                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucune case libre adjacente.</color></b>");
                return false;

            case ActionPersonnage.Recolter:

                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Champ && caseCible.niveau >= GM.PM.GetTuileData(caseCible.case_TypeTuile).tuileNiveauMinimumRecoltable)
                    {
                        return true;
                    }
                    if (caseCible.case_TypeTuile == TypeTuile.Moulin && GM.PM.EstUneCaseAdjacenteA(caseCible, caseReferente => caseReferente.case_TypeTuile == TypeTuile.Champ && caseReferente.case_Proprietaire == GM.joueurActif && caseReferente.niveau >= GM.PM.GetTuileData(caseReferente.case_TypeTuile).tuileNiveauMinimumRecoltable))
                    {
                        return true;
                    }

                }
                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucun champ et aucun moulin recoltable.</color></b>");
                return false;

            case ActionPersonnage.Couper:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Foret && caseCible.niveau >= GM.PM.GetTuileData(caseCible.case_TypeTuile).tuileNiveauMinimumRecoltable)
                    {
                        return true;
                    }
                }
                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucune fôret recoltable.</color></b>");
                return false;

            case ActionPersonnage.Extraire:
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

            case ActionPersonnage.Bombarder:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Canon && caseCible.GetComponent<Canon>().estEnraye == false)
                    {
                        return true;
                    }
                }
                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucun canon opérationel.</color></b>");
                return false;

            case ActionPersonnage.Manoeuvrer:
                for (int x = 0; x < GM.PM.grillePlateau.GetLength(0); x++)
                {
                    for (int y = 0; y < GM.PM.grillePlateau.GetLength(1); y++)
                    {
                        Case caseCible = GM.PM.grillePlateau[x, y];
                        if (GM.PM.EstUneCaseAdjacenteA(caseCible, caseReferente => caseReferente.case_TypeTuile == TypeTuile.Canon && caseReferente.case_Proprietaire == GM.joueurActif && !caseReferente.GetComponent<Canon>().estEnraye)
                            && !caseCible.estOccupee)
                            return true;
                    }
                }
                Debug.Log($"<b><color=#9966EE>-X- Action {actionCible} inaccessible : aucun canon ne peut effectuer de mouvement.</color></b>");
                return false;

            case ActionPersonnage.Reparer:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile == TypeTuile.Canon && caseCible.GetComponent<Canon>().estEnraye == true)
                    {
                        return true;
                    }
                }
                Debug.Log($"<b><color=#9966EE> -X- Action {actionCible} inaccessible : aucun canon à réparer </color></b>");
                return false;

            case ActionPersonnage.Demolir:
                foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
                {
                    if (caseCible.case_TypeTuile != TypeTuile.Chateau && caseCible.case_TypeTuile != TypeTuile.AileDeChateau)
                    {
                        return true;
                    }
                }
                Debug.Log($"<b><color=#9966EE> -X- Action {actionCible} inaccessible : aucun batiment à démolir </color></b>");
                return false;

            case ActionPersonnage.Condamner:
                foreach (Carte carteCible in GM.DM.liste_Main_Actif)
                {
                    if (carteCible.carteData.condamnable )
                    {
                        return true;
                    }
                }
                Debug.Log($"<b><color=#9966EE> -X- Action {actionCible} inaccessible : aucune cartes n'est condamnable </color></b>");
                return false;


        }

        return true;
    }

    // ============================================================
    // DETRUIRE BOUTONS ACTION
    // ============================================================

    public void DetruireTousLesBoutonsAction()
    {
        // DeselectionnerBoutonAction();

        for (int i = conteneur_Boutons_Action_Actif.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(conteneur_Boutons_Action_Actif.transform.GetChild(i).gameObject);
        }
    }

    // ============================================================
    // DEFINIR ACTION SELECTIONEE
    // ============================================================

    public void DefinirActionSelectionnee(ActionPersonnage actionCible)
    {
        Debug.Log($"<b><color=#FFFF00> --> Action séléctionnée : {actionCible}</color></b>");
        actionSelectionee = actionCible;
    }

    // ============================================================
    // SELECTION ET DESELECTION DES BOUTONS ACTIONS
    // ============================================================

    public void SelectionnerBoutonAction(Bouton_Action boutonActionCible)
    {
        if (boutonActionCible == null) return;

        if (boutonActionSelectionne == boutonActionCible)
        {
            DeselectionnerBoutonAction();
            return;
        }

        DeselectionnerBoutonAction();

        boutonActionSelectionne = boutonActionCible;
        boutonActionSelectionne.Selectionner();

        DefinirActionSelectionnee(boutonActionCible.action);

        AfficherInfoAction(boutonActionSelectionne);

        switch (boutonActionSelectionne.type_action)
        {
            case TypeActionPersonnage.Plateau:

                GM.PM.DefinirCasesSelectionables(actionSelectionee);
                break;

            case TypeActionPersonnage.Jugement:
                
                GM.MM.AffichageDesSceauxDeJugement(actionSelectionee);
                break;
        }
    }

    public void DeselectionnerBoutonAction()
    {
        if (boutonActionSelectionne == null) return;

        boutonActionSelectionne.Deselectionner();
        boutonActionSelectionne = null;

        DefinirActionSelectionnee(ActionPersonnage.Aucune);

        MasquerInfoAction();

        GM.PM.RendreToutesLesCases_NonSelectionables();

        GM.PTCM.Masquer_PanneauTirCanon();
        
        GM.PJM.AnnulerJugement();
    }

    // ============================================================
    // AFFICHAGE INFO ACTIONS
    // ============================================================

    public void AfficherInfoAction(Bouton_Action boutonCible)
    {
        info_Action_Actif.GetComponent<SpriteRenderer>().sprite = boutonCible.sprite_Info_Action;
    }

    public void MasquerInfoAction()
    {
        info_Action_Actif.GetComponent<SpriteRenderer>().sprite = null;
    }

    // ============================================================
    // DEMANDE D'ACTIONS
    // ============================================================

    public void DemanderActionSurLaCase(ActionPersonnage actionCible,Case caseCible = null)
    {
        if (caseCible != null)
        {
            Debug.Log($"<b><color=#FFFF00> --> Demande d'action : {actionCible}, sur la case : {caseCible.case_TypeTuile} ( X: {caseCible.grille_X} / Y: {caseCible.grille_Y})  </color></b>");
        }
        else
        {
            Debug.Log($"<b><color=#FFFF00> --> Demande d'action : {actionCible} ( pas de case ciblée )  </color></b>");
        }

        switch (actionCible)
            {
                case ActionPersonnage.Semer:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Champ));
                    break;

                case ActionPersonnage.Recolter:
                    StartCoroutine(ExecuterAction_Recolter(caseCible));
                    break;

                case ActionPersonnage.Planter:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Foret));
                    break;

                case ActionPersonnage.Couper:
                    StartCoroutine(ExecuterAction_Couper(caseCible));
                    break;

                case ActionPersonnage.Creuser:
                    if (caseCible.case_TypeTerrain == TypeTerrain.GisementDePierre)
                    {
                        StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.MineDePierre));
                    }
                    else if (caseCible.case_TypeTerrain == TypeTerrain.GisementDeCharbon)
                    {
                        StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.MineDeCharbon));
                    }
                    else if (caseCible.case_TypeTerrain == TypeTerrain.GisementDeMetal)
                    {
                        StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.MineDeMetal));
                    }
                    break;

                case ActionPersonnage.Extraire:
                    StartCoroutine(ExecuterAction_Extraire(caseCible));
                    break;

                case ActionPersonnage.Construire_Maison:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Maison));
                    break;

                case ActionPersonnage.Construire_Marche:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Marche));
                    break;

                case ActionPersonnage.Construire_Taverne:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Taverne));
                    break;

                case ActionPersonnage.Construire_Entrepot:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Entrepot));
                    break;

                case ActionPersonnage.Construire_Forge:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Forge));
                    break;

                case ActionPersonnage.Construire_Moulin:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Moulin));
                    break;

                case ActionPersonnage.Construire_Chapelle:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Chapelle));
                    break;

                case ActionPersonnage.Construire_Sanctuaire:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Sanctuaire));
                    break;

                case ActionPersonnage.Construire_Rempart:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Rempart));
                    break;

                case ActionPersonnage.Construire_Canon:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Canon));
                    break;

                case ActionPersonnage.Construire_Monument:
                    StartCoroutine(ExecuterAction_Construire(caseCible, TypeTuile.Flambeau));
                    break;

                case ActionPersonnage.Bombarder:
                    StartCoroutine(ExecuterAction_Bombarder(caseCible));
                    break;

                case ActionPersonnage.Manoeuvrer:
                    StartCoroutine(ExecuterAction_Manoeuvrer(caseCible));
                    break;

                case ActionPersonnage.Reparer:
                    StartCoroutine(ExecuterAction_Reparer(caseCible));
                    break;

                case ActionPersonnage.Demolir:
                    StartCoroutine(ExecuterAction_Demolir(caseCible));
                    break;

                case ActionPersonnage.Promouvoir:
                    StartCoroutine(ExecuterAction_Promouvoir());
                    break;

                case ActionPersonnage.Bannir:
                    StartCoroutine(ExecuterAction_Bannir());
                    break;

                case ActionPersonnage.Condamner:
                    StartCoroutine(ExecuterAction_Condamner());
                    break;
            }
    }

    // ============================================================
    // EXECUTION D'ACTIONS
    // ============================================================

    public IEnumerator ExecuterAction_Construire (Case caseCible, TypeTuile tuileAConstruire)
    {
        if (caseCible.case_TypeTuile == TypeTuile.Vide)
        {
            Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

            yield return StartCoroutine(GM.PM.PlacerTuile(caseCible, tuileAConstruire));

            if (tuileAConstruire == TypeTuile.MineDePierre)
            {
                yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Pierre, GM.PM.GetTuileData(tuileAConstruire).nbRessourcesRecolte, caseCible.case_Cadre_Couleur_Joueur));

            }

            if (tuileAConstruire == TypeTuile.MineDeCharbon)
            {
                yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Charbon, GM.PM.GetTuileData(tuileAConstruire).nbRessourcesRecolte, caseCible.case_Cadre_Couleur_Joueur));

            }
            
            if (tuileAConstruire == TypeTuile.MineDeMetal)
            {
                yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Metal, GM.PM.GetTuileData(tuileAConstruire).nbRessourcesRecolte, caseCible.case_Cadre_Couleur_Joueur));

            }

            ValiderFinAction();
        }
    }

    public IEnumerator ExecuterAction_Recolter (Case caseCible)
    {
        if (caseCible.case_TypeTuile == TypeTuile.Champ)
        {
            if (caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.Champ).tuileNiveauMinimumRecoltable)
            {
                Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

                StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Nourriture, GM.PM.GetTuileData(TypeTuile.Champ).nbRessourcesRecolte, caseCible.case_Cadre_Couleur_Joueur));

                //yield return StartCoroutine(caseCible.FaireDisparaitreTuile());
                yield return StartCoroutine(caseCible.RemettreAZeroLeNiveauDeLaCase());
                
            }

            ValiderFinAction();
        }
        else if (caseCible.case_TypeTuile == TypeTuile.Moulin)
        {
            foreach (Case caseDuRegistre in GM.RM.ObtenirRegistreCases(GM.joueurActif))
            {
                if (caseDuRegistre.case_TypeTuile == TypeTuile.Champ
                    && GM.PM.EstUneCaseAdjacenteA(caseCible))
                {
                    if (caseDuRegistre.niveau >= GM.PM.GetTuileData(TypeTuile.Champ).tuileNiveauMinimumRecoltable)
                    {
                        Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseDuRegistre.case_TypeTuile} </color></b>");

                        StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Nourriture, GM.PM.GetTuileData(TypeTuile.Champ).nbRessourcesRecolte, caseDuRegistre.case_Cadre_Couleur_Joueur));

                        //yield return StartCoroutine(caseDuRegistre.FaireDisparaitreTuile());
                        yield return StartCoroutine(caseCible.RemettreAZeroLeNiveauDeLaCase());
                    }
                }
            }

            ValiderFinAction();
        }
    }

    public IEnumerator ExecuterAction_Couper (Case caseCible)
    {
        if (caseCible.case_TypeTuile == TypeTuile.Foret)
        {
            if (caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.Foret).tuileNiveauMinimumRecoltable)
            {
                Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

                int nbBoisRecolte = Mathf.Abs(Mathf.FloorToInt(caseCible.niveau)) * GM.PM.GetTuileData(TypeTuile.Foret).nbRessourcesRecolte;

                StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Bois, nbBoisRecolte, caseCible.case_Cadre_Couleur_Joueur));

                //yield return StartCoroutine(caseCible.FaireDisparaitreTuile());
                yield return StartCoroutine(caseCible.RemettreAZeroLeNiveauDeLaCase());

                ValiderFinAction();
            }
        }

    }

    public IEnumerator ExecuterAction_Extraire (Case caseCible)
    {
        if (caseCible.case_TypeTuile == TypeTuile.MineDePierre && caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.MineDePierre).tuileNiveauMinimumRecoltable)
        {
            Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

            yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Pierre, GM.PM.GetTuileData(TypeTuile.MineDePierre).nbRessourcesRecolte, caseCible.case_Cadre_Couleur_Joueur));

            ValiderFinAction();
        }
        else if (caseCible.case_TypeTuile == TypeTuile.MineDeCharbon && caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.MineDeCharbon).tuileNiveauMinimumRecoltable)
        {
            Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

            yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Charbon, GM.PM.GetTuileData(TypeTuile.MineDeCharbon).nbRessourcesRecolte, caseCible.case_Cadre_Couleur_Joueur));

            ValiderFinAction();
        }
        else if (caseCible.case_TypeTuile == TypeTuile.MineDeMetal && caseCible.niveau >= GM.PM.GetTuileData(TypeTuile.MineDeMetal).tuileNiveauMinimumRecoltable)
        {
            Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

            yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Metal, GM.PM.GetTuileData(TypeTuile.MineDeMetal).nbRessourcesRecolte, caseCible.case_Cadre_Couleur_Joueur));

            ValiderFinAction();
        }
        else yield break;
    }

    public IEnumerator ExecuterAction_Bombarder (Case caseCible)
    {
        Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

        GM.PTCM.Ouvrir_PanneauTirCanon(caseCible);
        yield return null;
    }

    public IEnumerator ExecuterAction_Manoeuvrer (Case caseCible)
    {
        if (caseCanonAManoeuvrer == null)
        {
            if (caseCible.case_TypeTuile != TypeTuile.Canon) yield break;

            Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

            caseCanonAManoeuvrer = caseCible;

            GM.PM.RendreSelectionableLesCasesLibresAutourDeCaseCentrale(caseCanonAManoeuvrer);

            Debug.Log($"Canon sélectionné : {caseCanonAManoeuvrer}");

            yield break;
        }

        else if (caseCible.case_TypeTuile == TypeTuile.Vide)
        {
            Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

            Debug.Log($"Déplacement du canon : {caseCanonAManoeuvrer}");

            GM.PM.DeplacerTuile(caseCanonAManoeuvrer, caseCible);

            caseCanonAManoeuvrer = null;

            ValiderFinAction();
        }
    }

    public IEnumerator ExecuterAction_Reparer (Case caseCible)
    {
        Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

        GM.PTCM.ReparerCanon(caseCible);
        ValiderFinAction();
        yield break;
    }

    public IEnumerator ExecuterAction_Demolir (Case caseCible)
    {
        if (caseCible.case_TypeTuile != TypeTuile.Vide)
        {
            Debug.Log($"<b><color=#FFFF00> --> Exécution action sur case {caseCible.case_TypeTuile} </color></b>");

            yield return StartCoroutine(caseCible.FaireDisparaitreTuile());
            ValiderFinAction();
        } 
    }

    public IEnumerator ExecuterAction_Promouvoir ()
    {
        Debug.Log($"<b><color=#FFFF00> --> Exécution action Promouvoir </color></b>");

        yield return StartCoroutine(GM.MM.PromouvoirCarte_Coroutine(GM.MM.carteAJuger_Data));
    }

    public IEnumerator ExecuterAction_Bannir ()
    {
        Debug.Log($"<b><color=#FFFF00> --> Exécution action Bannir </color></b>");

        yield return StartCoroutine(GM.MM.BannirCarte_Coroutine(GM.MM.carteAJuger_Data));
    }

    public IEnumerator ExecuterAction_Condamner ()
    {
        Debug.Log($"<b><color=#FFFF00> --> Exécution action Condamner </color></b>");
        
        yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Piece, Mathf.Abs( GM.MM.carteAJuger_Data.carteData.prixEnPiece), GM.MM.carteAJuger));

        yield return StartCoroutine (GM.MM.CondamnerCarte_Coroutine(GM.MM.carteAJuger_Data));
    }

    // ============================================================
    // FIN D'ACTION
    // ============================================================

    public void ValiderFinAction()
    {
        Debug.Log($"<b><color=#FFFF00> ----- Fin d'action validée ( {actionSelectionee} ) ----- </color></b>");
        GM.interaction_Verrouillee = true;
        StartCoroutine(ValiderFinAction_Coroutine());
    }

    public IEnumerator ValiderFinAction_Coroutine()
    {
        yield return new WaitForSeconds(GM.tempsAvantFinAction);

        GM.DepenserUneActionAuJoueurActif();

        if (GM.MM.carteSelectionnee.estAnoblie)
        {
            GM.MM.extraPioche++;
            yield return StartCoroutine(GM.MM.AfficherEclatDeNoblesse());
        }

        if (GM.MM.carteSelectionnee.carteData.type == TypeCarte.Personnage)
        {
            yield return StartCoroutine(GM.SM.PayerCoutRessourceCarte_Coroutine(GM.MM.carteSelectionnee));

            yield return StartCoroutine(GM.MM.Defausser_CarteSelectionnee_Coroutine(GM.MM.carteSelectionnee));
        }
        else
        {
            yield return StartCoroutine(GM.SM.RecevoirCoutRessourceCarte_Coroutine(GM.MM.carteSelectionnee));

            yield return StartCoroutine(GM.MM.Ecarter_CarteSelectionnee_Coroutine(GM.MM.carteSelectionnee));
        }

        GM.MM.VerifierSiExtraPioche();

        actionSelectionee = ActionPersonnage.Aucune;

        GM.interaction_Verrouillee = false;

        GM.MM.DefinirAccessibiliteDeToutesLesCartesDeLaMain();

        GM.VerifierSiLeJoueurActifPeutJouerUneCarte();

        GM.VerifierSiLeJoueurActifAEncoreDesActions();
    }
}
