using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.Events;
using static Elements;

public class GameManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public AccueilManager AM;
    public InterfaceManager IM;
    public PlateauManager PM;
    public DeckManager DM;
    public MainManager MM;
    public BoutonManager BM;
    public ScoreManager SM;
    public RegistreManager RM;
    public AnimationCarteManager ACM;
    public BoutonFinDeTourManager BFTM;
    public TimerManager TM;

    [Space(10)]

    [Header("<b><color=#FFDC99>PANNEAUX MANAGERS</color></b>")]
    public PanneauTourManager PTM;
    public PanneauActionManager PAM;
    public PanneauMarcheManager PMM;
    public PanneauImporterManager PIM;
    public PanneauRecrutManager PRM;
    public PanneauValidationManager PVM;
    public PanneauCollecterManager PCM;
    public PanneauTirCanonManager PTCM;
    public PanneauJugementManager PJM;
    public PanneauFinManager PFM;
    

    [Space(10)]

    // MODE DEV
    public GameObject mode_Dev;

    [Space(10)]

    // COULEURS JOUEURS
    [Header("<b><color=#FFDC99>COULEURS JOUEURS</color></b>")]
    public Color[] listeCouleurJoueur;

    [Space(10)]

    // GAME
    [Header("<b><color=#FFDC99>GAME</color></b>")]
    public Color couleur_Game;
    private Joueur _joueurActif;
    public Joueur joueurActif
    {
        get => _joueurActif;
        set
        {
            _joueurActif = value;
            MiseAJourJoueurActif();
        }
    }
    public bool interaction_Verrouillee;

    [Space(10)]

    // JOUEUR ACTIF
    [Header("<b><color=#FFDC99>JOUEUR ACTIF</color></b>")]
    public Color couleur_JoueurActif;
    public int prochainJoueur;
    public int nbActionJoueurActif;
    
    [Space(10)]

    // P1
    [Header("<b><color=#FFDC99>P1</color></b>")]
    public Color couleur_P1;
    public Sprite imageJoueur_P1;
    public string nomJoueur_P1;
    public GameObject boutonFinDeTour_P1;
    public int PointsDeVie_P1;
    

    [Space(10)]

    // P2
    [Header("<b><color=#FFDC99>P2</color></b>")]
    public Color couleur_P2;
    public Sprite imageJoueur_P2;
    public string nomJoueur_P2;
    public GameObject boutonFinDeTour_P2;
    public int PointsDeVie_P2;

    [Space(10)]

    // TEST AU DEVELOPPEMENT
    [Header("<b><color=#FFDC99>TEST AU DEVELOPPEMENT</color></b>")]
    public bool devTest;

    [Space(10)]
    // COMPO DU DECK TEST AU DEVELOPPEMENT
    [Header("<b><color=#FFDC99>COMPO DU DECK TEST AU DEVELOPPEMENT</color></b>")]
    public int nbCarte_Paysan_DevTest;
    public int nbCarte_Bucheron_DevTest;
    public int nbCarte_Mineur_DevTest;
    public int nbCarte_Marchand_DevTest;
    public int nbCarte_Tavernier_DevTest;
    public int nbCarte_Charpentier_DevTest;
    public int nbCarte_Batisseur_DevTest;
    public int nbCarte_Architecte_DevTest;
    public int nbCarte_Forgeron_DevTest;
    public int nbCarte_Aumonier_DevTest;
    public int nbCarte_Inquisiteur_DevTest;
    public int nbCarte_Mendiant_DevTest;
    public int nbCarte_Artilleur_DevTest;

    [Space(10)]

    // RESSOURCES RESSOURCES TEST AU DEVELOPPEMENT
    [Header("<b><color=#FFDC99>RESSOURCES TEST AU DEVELOPPEMENT</color></b>")]
    public int nbPieces_DevTest;
    public int nbNourritures_DevTest;
    public int nbBois_DevTest;
    public int nbPierres_DevTest;
    public int nbCharbons_DevTest;
    public int nbMetals_DevTest;

    [Space(10)]

    // DONNEES DE DEBUT DE TOUR
    [Header("<b><color=#FFDC99>DONNEES DE DEBUT DE TOUR TEST AU DEVELOPPEMENT</color></b>")]
    public int nbCartePiocheesAuDebutDuTour_DevTest;
    public int nbActionAuDebutDuTour_DevTest;

    [Space(10)]

    // COMPO DU DECK AU DEBUT DE PARTIE
    [Header("<b><color=#FFDC99>COMPO DU DECK AU DEBUT DE PARTIE</color></b>")]
    public int nbCarte_Paysan_AuDebutDePartie;
    public int nbCarte_Bucheron_AuDebutDePartie;
    public int nbCarte_Mineur_AuDebutDePartie;
    public int nbCarte_Marchand_AuDebutDePartie;
    public int nbCarte_Tavernier_AuDebutDePartie;
    public int nbCarte_Charpentier_AuDebutDePartie;
    public int nbCarte_Batisseur_AuDebutDePartie;
    public int nbCarte_Architecte_AuDebutDePartie;
    public int nbCarte_Forgeron_AuDebutDePartie;
    public int nbCarte_Aumonier_AuDebutDePartie;
    public int nbCarte_Inquisiteur_AuDebutDePartie;
    public int nbCarte_Mendiant_AuDebutDePartie;
    public int nbCarte_Artilleur_AuDebutDePartie;

    [Space(10)]

    // RESSOURCES AU DEBUT DE PARTIE
    [Header("<b><color=#FFDC99>RESSOURCES AU DEBUT DE PARTIE</color></b>")]
    public int nbPieces_DebutDePartie;
    public int nbNourritures_DebutDePartie;
    public int nbBois_DebutDePartie;
    public int nbPierres_DebutDePartie;
    public int nbCharbons_DebutDePartie;
    public int nbMetals_DebutDePartie;

    [Space(10)]

    // DONNEES DE DEBUT DE TOUR
    [Header("<b><color=#FFDC99>DONNEES DE DEBUT DE TOUR</color></b>")]
    public int nbCartePiocheesAuDebutDuTour;
    public int nbActionAuDebutDuTour;
    public Ressource ressourceSenechal;
    public int nbRessourcesSenechal;

    [Space(10)]

    // PLAFOND 
    [Header("<b><color=#FFDC99>LIMITES </color></b>")]
    public int limiteDeTirage;
    public int limiteDeCarte;
    public int limiteDeAction;
    public int limiteDePiece;
    public int limiteDeRessource;

    [Space(10)]

    // RESSOURCES
    [Header("<b><color=#FFDC99>RESSOURCES </color></b>")]
    public Color couleur_Ressource_Nourriture;
    public Color couleur_Ressource_Bois;
    public Color couleur_Ressource_Pierre;
    public Color couleur_Ressource_Charbon;
    public Color couleur_Ressource_Metal;

    public Sprite icone_Ressource_Nourriture;
    public Sprite icone_Ressource_Bois;
    public Sprite icone_Ressource_Pierre;
    public Sprite icone_Ressource_Charbon;
    public Sprite icone_Ressource_Metal;
    [Space(10)]

    // CHATEAU
    [Header("<b><color=#FFDC99>DONNEES DE DEBUT DE PARTIE</color></b>")]
    public int pointDeVieChateauMax;

    [Space(10)]

    [Header("<b><color=#FFDC99>TEMPS</color></b>")]
    public float tempsEntreChaquePioche;
    public float tempsEntreChaqueDefausse;
    public float tempsDeplacementDesCartes;
    public float tempsAvantDebutDeTour;
    public float tempsAvantFinAction;
    public float tempsDePauseAprésRecyclageDefausse;
    public float tempsPauseApresAchat;
    public float tempsFlottementCarteCollectee;
    public float tempsEntreChaqueMendiant;
    public float tempsAvantDefausseDeFinDeTour;
    public float tempsAvantChangementDeJoueur;
    public float tempsEntreChaqueJetonRessource;
    public float tempsApresTransformationDeCarteApresJugement;
    public float tempsEntreChaqueBougie;
    //[Space(10)]

    //EVENT
    //[Header("<b><color=#FFDC99>EVENT</color></b>")]
    public event System.Action Event_TourSuivant;

    //>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
    void Start()
    {
        interaction_Verrouillee = true;
        AM.pageAcceuil.SetActive(true);
        joueurActif = Joueur.Game;
        //prochainJoueur = 2;
        prochainJoueur = UnityEngine.Random.Range(1, 3);
    }
    // ============================================================
    // MODE DEV
    // ============================================================

    private void Update()
    {
        mode_Dev.SetActive(Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl));

        if (Input.GetKeyDown(KeyCode.K))
        {
            /*
            GameObject carte = MM.carteAJuger;

            if (carte != null)
                ACM.DecapiterCarte(carte);
            */
        }
    }

    // ============================================================
    // JOUEUR ACTF
    // ============================================================

    public void RedeinirLeJoueurActif(int joueurSuivant)
    {
        if (joueurSuivant == 1)
        {
            joueurActif = Joueur.P1;
            prochainJoueur = 2;
        }

        else if (joueurSuivant == 2)
        {
            joueurActif = Joueur.P2;
            prochainJoueur = 1;
        }
    }

    private void MiseAJourJoueurActif()
    {
        if (joueurActif == Joueur.P1)
        {
            couleur_JoueurActif = couleur_P1;

            DM.zone_Deck_Actif = DM.zone_Deck_P1;
            DM.deck_Actif = DM.deck_P1;
            DM.liste_Deck_Actif = DM.liste_Deck_P1;
            
            DM.zone_Defaussse_Actif = DM.zone_Defausse_P1;
            DM.defausse_Actif = DM.defausse_P1;
            DM.liste_Defausse_Actif = DM.liste_Defausse_P1;

            DM.zone_Main_Actif = DM.zone_Main_P1;
            DM.main_Actif = DM.main_P1;
            DM.liste_Main_Actif = DM.liste_Main_P1;

            DM.decalage_EpaisseurDeck_Actif = DM.decalage_EpaisseurDeck_P1;

            PAM.entete_Action_Actif = PAM.entete_Action_P1;
            PAM.zone_Action_Actif = PAM.zone_Action_P1;
            PAM.conteneur_Boutons_Action_Actif = PAM.conteneur_Boutons_Action_P1;
            PAM.info_Action_Actif = PAM.info_Action_P1;
        }
        else
        {
            couleur_JoueurActif = couleur_P2;

            DM.zone_Deck_Actif = DM.zone_Deck_P2;
            DM.deck_Actif = DM.deck_P2;
            DM.liste_Deck_Actif = DM.liste_Deck_P2;

            DM.zone_Defaussse_Actif = DM.zone_Defausse_P2;
            DM.defausse_Actif = DM.defausse_P2;
            DM.liste_Defausse_Actif = DM.liste_Defausse_P2;

            DM.zone_Main_Actif = DM.zone_Main_P2;
            DM.main_Actif = DM.main_P2;
            DM.liste_Main_Actif = DM.liste_Main_P2;

            DM.decalage_EpaisseurDeck_Actif = DM.decalage_EpaisseurDeck_P2;

            PAM.entete_Action_Actif = PAM.entete_Action_P2;
            PAM.zone_Action_Actif = PAM.zone_Action_P2;
            PAM.conteneur_Boutons_Action_Actif = PAM.conteneur_Boutons_Action_P2;
            PAM.info_Action_Actif = PAM.info_Action_P2;
        }

        IM.AfficherEnvironnementJoueur(joueurActif);
        Debug.Log($"<b><color=#000000>/// JoueurActif = { joueurActif } </color></b>");
    }

    
    // ============================================================
    // DEBUT DE PARTIE
    // ============================================================

    private void DefinirIdentiteDesJoueurs()
    {
        // P1
        couleur_P1 = listeCouleurJoueur[AM.numCouleurSelectionee_P1 - 1];
        imageJoueur_P1 = AM.blason_Roi_P1.GetComponent<SpriteRenderer>().sprite;
        
        if (!string.IsNullOrWhiteSpace(AM.champNom_P1.text))
        {
            nomJoueur_P1 = AM.champNom_P1.text;
        }
        else
        {
            nomJoueur_P1 = "Joueur 1";
        }

        IM.barreDeVie_P1.transform.Find("barre").GetComponent<SpriteRenderer>().color = couleur_P1;

        PointsDeVie_P1 = PM.GetTuileData(TypeTuile.Chateau).pointDeVieMax;

        // P2
        couleur_P2 = listeCouleurJoueur[AM.numCouleurSelectionee_P2 - 1];
        imageJoueur_P2 = AM.blason_Roi_P2.GetComponent<SpriteRenderer>().sprite;

        if (!string.IsNullOrWhiteSpace(AM.champNom_P2.text))
        {
            nomJoueur_P2 = AM.champNom_P2.text;
        }
        else
        {
            nomJoueur_P2 = "Joueur 2";
        }

        IM.barreDeVie_P2.transform.Find("barre").GetComponent<SpriteRenderer>().color = couleur_P2;

        PointsDeVie_P2 = PM.GetTuileData(TypeTuile.Chateau).pointDeVieMax;
    }

    public void InitialiserNouvellePartie()
    {
        interaction_Verrouillee = true;

        DefinirIdentiteDesJoueurs();
        
        IM.Afficher_ProfilDesJoueurs();
        PM.InitialiserPlateauDeJeu();
        DM.InitialiserDeckDesJoueurs();
        SM.InitialiserBarreRessource();

        SM.InitialiserScoreRessourcesDebutDePartie(Joueur.P1);
        SM.InitialiserScoreRessourcesDebutDePartie(Joueur.P2);

        BFTM.Initialisation_BoutonFinDeTour(Joueur.P1);
        BFTM.Initialisation_BoutonFinDeTour(Joueur.P2);
        DefinirQuelBoutonFinDeTourEstActif();

        AM.OuvertureDesVoletsAcceuil();
        Invoke("ChangementDeJoueur", 1.5f);

        TM.LancerTimer();
    }

    // ============================================================
    // CHANGEMENT DE JOUEUR
    // ============================================================

    public void ChangementDeJoueur()
    {
        Debug.Log("<b><color=#000000>=== CHANGEMENT DE JOUEUR ===</color></b>");

        IM.nbTourDeJeu++;
        IM.Afficher_nbTourDeJeu();

        RedeinirLeJoueurActif(prochainJoueur);
        PTM.AfficherPanneauTour();
    }

    // ============================================================
    // ACCESSIBILITE DES BOUTONS
    // ============================================================

    public void DefinirQuelBoutonFinDeTourEstActif()
    {
        if (joueurActif == Joueur.P1)
        {
            boutonFinDeTour_P1.GetComponent<BoxCollider2D>().enabled = true;
            boutonFinDeTour_P1.GetComponent<SpriteRenderer>().color = BM.couleur_Bout_Accessible;
            //boutonFinDeTour_P1.GetComponent<Bouton_FinDeTour>().AfficherNbDeSupportLumaction(GetScoreActif().nbActions);
            //boutonFinDeTour_P1.GetComponent<Bouton_FinDeTour>().PS_etincelleBouton.SetActive(true);

            boutonFinDeTour_P2.GetComponent<BoxCollider2D>().enabled = false;
            boutonFinDeTour_P2.GetComponent<SpriteRenderer>().color = BM.couleur_Bout_Inaccessible;
            //boutonFinDeTour_P2.GetComponent<Bouton_FinDeTour>().PS_etincelleBouton.SetActive(false);
        }
        else if (joueurActif == Joueur.P2)
        {
            boutonFinDeTour_P2.GetComponent<BoxCollider2D>().enabled = true;
            boutonFinDeTour_P2.GetComponent<SpriteRenderer>().color = BM.couleur_Bout_Accessible;
            //boutonFinDeTour_P2.GetComponent<Bouton_FinDeTour>().AfficherNbDeSupportLumaction(GetScoreActif().nbActions);
            //boutonFinDeTour_P2.GetComponent<Bouton_FinDeTour>().PS_etincelleBouton.SetActive(true);

            boutonFinDeTour_P1.GetComponent<BoxCollider2D>().enabled = false;
            boutonFinDeTour_P1.GetComponent<SpriteRenderer>().color = BM.couleur_Bout_Inaccessible;
            //boutonFinDeTour_P1.GetComponent<Bouton_FinDeTour>().PS_etincelleBouton.SetActive(false);
        }
        else if (joueurActif == Joueur.Game)
        {
            boutonFinDeTour_P1.GetComponent<BoxCollider2D>().enabled = false;
            boutonFinDeTour_P1.GetComponent<SpriteRenderer>().color = BM.couleur_Bout_Inaccessible;
            //boutonFinDeTour_P1.GetComponent<Bouton_FinDeTour>().MasquerTousLesSupportsLumaction();
            //boutonFinDeTour_P1.GetComponent<Bouton_FinDeTour>().MasquerToutesLesLumieresLumaction();
            //boutonFinDeTour_P1.GetComponent<Bouton_FinDeTour>().PS_etincelleBouton.SetActive(false);

            boutonFinDeTour_P2.GetComponent<BoxCollider2D>().enabled = false;
            boutonFinDeTour_P2.GetComponent<SpriteRenderer>().color = BM.couleur_Bout_Inaccessible;
            //boutonFinDeTour_P2.GetComponent<Bouton_FinDeTour>().MasquerTousLesSupportsLumaction();
            //boutonFinDeTour_P2.GetComponent<Bouton_FinDeTour>().MasquerToutesLesLumieresLumaction();
            //boutonFinDeTour_P2.GetComponent<Bouton_FinDeTour>().PS_etincelleBouton.SetActive(false);
        }
    }

    // ============================================================
    // DEBUT DE TOUR
    // ============================================================

    public void ConfirmationJoueurPret()
    {
        StartCoroutine(InitialiserTourDuProchainJoueur_Coroutine());
    }

    public IEnumerator InitialiserTourDuProchainJoueur_Coroutine()
    {
        yield return StartCoroutine(RecevoirRessourceSenechal());

        yield return new WaitForSeconds(tempsAvantDebutDeTour);

        PTM.MasquerPanneauTour();

        DefinirQuelBoutonFinDeTourEstActif();

        DefinirNbActionJoueurActifAuDebutDuTour();

        Event_TourSuivant?.Invoke();

        yield return MM.DistributionDesCartesDebutDeTour_Coroutine();

        DebuterTourDuJoueur();
    }

    public void DebuterTourDuJoueur()
    {
        MM.DefinirAccessibiliteDeToutesLesCartesDeLaMain();
        interaction_Verrouillee = false;
        VerifierSiLeJoueurActifPeutJouerUneCarte();
    }

    public IEnumerator RecevoirRessourceSenechal()
    {
        yield return SM.StartCoroutine(SM.ModifierScore_Coroutine(joueurActif, ressourceSenechal, nbRessourcesSenechal, PTM.boutonDebutDeTour));
    }
    // ============================================================
    // VERIFICATION SI LE JOUEUR PEUT JOUER UNE CARTE
    // ============================================================

    public void VerifierSiLeJoueurActifPeutJouerUneCarte()
    {
        if (DM.liste_Main_Actif.Count == 0 || !DM.liste_Main_Actif.Exists(carte => carte.estAccessible && carte.carteData.nom != NomCarte.Mendiant))
        {
            DemanderLaFinDeTour();
        }
    }

    // ============================================================
    // GESTION DU NOMBRE D'ACTION
    // ============================================================

    public void DefinirNbActionJoueurActifAuDebutDuTour()
    {
        int nbActionDeBase = 1;

        if (devTest)
        {
            nbActionDeBase = nbActionAuDebutDuTour_DevTest;
        }
        else
        {
            nbActionDeBase = nbActionAuDebutDuTour;
        }

        nbActionDeBase = Mathf.Clamp(nbActionDeBase, 1, limiteDeAction);

        nbActionJoueurActif = nbActionDeBase + SM.ObtenirScore(joueurActif).nbFlambeaux;
        BFTM.AfficherNbBougies_BoutonFinDeTour(joueurActif, nbActionJoueurActif);
    }

    public void DepenserUneActionAuJoueurActif()
    {
        nbActionJoueurActif--;
        StartCoroutine(BFTM.ExtinctionFlamme_Coroutine(joueurActif));
    }

    public void VerifierSiLeJoueurActifAEncoreDesActions()
    {
        if(nbActionJoueurActif <= 0)
        {
            DemanderLaFinDeTour();
        }
        else
        {
            return;
        }
    }

    // ============================================================
    // FIN DE TOUR
    // ============================================================

    public void DemanderLaFinDeTour()
    {
        if (!interaction_Verrouillee)
        {
            interaction_Verrouillee = true;
            StartCoroutine(FinaliserLeTour_Coroutine());
        }
    }

    public IEnumerator FinaliserLeTour_Coroutine()
    {
        yield return StartCoroutine(MM.FaireMendierTousLesMendiants_Coroutine());

        yield return new WaitForSeconds(tempsAvantDefausseDeFinDeTour);

        yield return StartCoroutine(MM.DefausserToutesLesCartesDeLaMain_Coroutine());

        yield return StartCoroutine(BFTM.MasquerToutesLesBougies_BoutonFinDeTour(joueurActif));

        joueurActif = Joueur.Game;
        
        DefinirQuelBoutonFinDeTourEstActif();

        yield return new WaitForSeconds(tempsAvantChangementDeJoueur);

        ChangementDeJoueur();
    }

    // ============================================================
    // VIE DES JOUEURS
    // ============================================================

    public void MiseAJourPointsDeVieDuJoueur(Joueur joueurCible, int pointsDeVieDuChateauCible)
    {
        if ( joueurCible == Joueur.P1)
        {
             PointsDeVie_P1 = pointsDeVieDuChateauCible;
        }
        else if (joueurCible == Joueur.P2)
        {
            PointsDeVie_P2 = pointsDeVieDuChateauCible;
        }

        StartCoroutine(MiseAJourPointsDeVieDuJoueur_Coroutine(joueurCible));
    }

    public IEnumerator MiseAJourPointsDeVieDuJoueur_Coroutine(Joueur joueurCible)
    {
        yield return StartCoroutine(IM.MiseAJourBarreDeVie_Coroutine(joueurCible));

        VerificationDeVictoire();
    }

    // ============================================================
    // CONDITIONS DE VICTOIRE
    // ============================================================

    public void VerificationDeVictoire()
    {
        if (PointsDeVie_P1 <= 0)
        {
            AnnoncerLaVictoire(Joueur.P2);
        }
        else if (PointsDeVie_P2 <= 0)
        {
            AnnoncerLaVictoire(Joueur.P1);
        }
        else
        {
            return;
        }
    }

    public void AnnoncerLaVictoire(Joueur joueurCible)
    {
        interaction_Verrouillee = true;
        PFM.DeclarerVictoire(joueurCible);
    }
}
