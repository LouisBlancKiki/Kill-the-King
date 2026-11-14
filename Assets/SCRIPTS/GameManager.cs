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

    [Space(10)]

    [Header("<b><color=#FFDC99>PANNEAUX MANAGERS</color></b>")]
    public PanneauTourManager PTM;
    public PanneauActionManager PAM;
    public PanneauMarcheManager PMM;
    public PanneauImporterManager PIM;
    public PanneauRecrutManager PRM;
    public PanneauValidationManager PVM;
    public PanneauCollecterManager PCM;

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
    public int prochainJoueur;
    public Sprite carteVerso;
    public bool interaction_Verrouillee;

    [Space(10)]

    [Header("<b><color=#FFDC99>TEMPS</color></b>")]
    public float tempsEntreChaquePioche;
    public float tempsEntreChaqueDefausse;
    public float tempsDeplacementDesCartes;
    public float tempsAvantFinAction;
    public float tempsDePauseAprésRecyclageDefausse;
    public float tempsPauseApresAchat;
    public float tempsFlottementCarteCollectee;

    [Space(10)]

    // P1
    [Header("<b><color=#FFDC99>P1</color></b>")]
    public Color couleur_P1;
    public Sprite imageJoueur_P1;
    public string nomJoueur_P1;
    public GameObject boutonFinDeTour_P1;

    [Space(10)]

    // P2
    [Header("<b><color=#FFDC99>P2</color></b>")]
    public Color couleur_P2;
    public Sprite imageJoueur_P2;
    public string nomJoueur_P2;
    public GameObject boutonFinDeTour_P2;

    [Space(10)]

    // COMPO DU DECK AU DEPART
    [Header("<b><color=#FFDC99>COMPO DU DECK AU DEBUT DE PARTIE</color></b>")]
    public int nbCarte_AuDepart_Paysan;
    public int nbCarte_AuDepart_Bucheron;
    public int nbCarte_AuDepart_Mineur;
    public int nbCarte_AuDepart_Marchand;
    public int nbCarte_AuDepart_Tavernier;
    public int nbCarte_AuDepart_Charpentier;
    public int nbCarte_AuDepart_Batisseur;
    public int nbCarte_AuDepart_Architecte;
    public int nbCarte_AuDepart_Forgeron;
    public int nbCarte_AuDepart_Aumonier;
    public int nbCarte_AuDepart_Magistrat;
    public int nbCarte_AuDepart_Mendiant;
    public int nbCarte_AuDepart_Artilleur;
    public int nbCarte_AuDepart_Assassin;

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

    // RESSOURCES AU DEPART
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

    [Space(10)]

    // CHATEAU
    [Header("<b><color=#FFDC99>RESSOURCES AU DEBUT DE PARTIE</color></b>")]
    public int pointDeVieChateauMax;

    [Space(10)]

    // PLAFOND 
    [Header("<b><color=#FFDC99>LIMITES </color></b>")]
    public int limiteDeTirage;
    public int limiteDeCarte;
    public int limiteDeAction;
    public int limiteDePiece;
    public int limiteDeRessource;

    // [Space(10)]
    
    //EVENT
    //[Header("<b><color=#FFDC99>EVENT</color></b>")]
    public event System.Action Event_TourSuivant;

    //>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
    void Start()
    {
        interaction_Verrouillee = true;
        AM.pageAcceuil.SetActive(true);
        joueurActif = Joueur.Game;
        prochainJoueur = 2;
        //prochainJoueur = Random.Range(1, 3);
    }
    // ============================================================
    // MODE DEV
    // ============================================================

    private void Update()
    {
        mode_Dev.SetActive(Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl));
    }

    // ============================================================
    // JOUEUR ACTF
    // ============================================================

    public void RedeinirLeJoueurActif()
    {
        if (prochainJoueur == 1)
        {
            joueurActif = Joueur.P1;
            prochainJoueur = 2;
        }

        else if (prochainJoueur == 2)
        {
            joueurActif = Joueur.P2;
            prochainJoueur = 1;
        }
    }

    private void MiseAJourJoueurActif()
    {
        if (joueurActif == Joueur.P1)
        {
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
            PAM.bouton_Action_Actif = PAM.bouton_Action_P1;
            PAM.info_Action_Actif = PAM.info_Action_P1;
        }
        else
        {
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
            PAM.bouton_Action_Actif = PAM.bouton_Action_P2;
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
    }

    public void InitialiserNouvellePartie()
    {
        DefinirIdentiteDesJoueurs();
        DefinirQuelBoutonFinDeTourEstActif();
        IM.Afficher_ProfilDesJoueurs();
        PM.InitialiserPlateauDeJeu();
        DM.InitialiserDeckDesJoueurs();
        SM.InitialiserBarreRessouurce();

        SM.InitialiserDonneesDebutDePartie(Joueur.P1);
        SM.InitialiserDonneesDebutDePartie(Joueur.P2);

        AM.OuvertureDesVoletsAcceuil();
        Invoke("ChangementDeJoueur", 1.5f);
    }

    // ============================================================
    // CHANGEMENT DE JOUEUR
    // ============================================================

    public void ChangementDeJoueur()
    {
        Debug.Log("<b><color=#000000>=== CHANGEMENT DE JOUEUR ===</color></b>");
        RedeinirLeJoueurActif();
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
        PTM.MasquerPanneauTour();
        Invoke("InitialiserTourDuProchainJoueur", 0.2f);
    }

    public void InitialiserTourDuProchainJoueur()
    {
        IM.nbTourDeJeu++;

        IM.Afficher_nbTourDeJeu();
        Event_TourSuivant?.Invoke();
        MM.DemanderDistributionDesCartes();
    }

    public void DebuterTourDuJoueur()
    {
        DefinirQuelBoutonFinDeTourEstActif();
        MM.DefinirAccessibiliteDesCarte();
        interaction_Verrouillee = false;
    }

    
    // ============================================================
    // FIN DE TOUR
    // ============================================================

    public void DemanderLaFinDeTour()
    {
        if (!interaction_Verrouillee)
        {
            interaction_Verrouillee = true;
            AttendreFinDeMouvementEtFinaliserLeTour();
        }
        
    }

    public void AttendreFinDeMouvementEtFinaliserLeTour()
    {
        StartCoroutine(AttendreFinDeMouvementEtFinaliserLeTour_Coroutine());
    }

    private IEnumerator AttendreFinDeMouvementEtFinaliserLeTour_Coroutine()
    {
        //yield return GD2P.StartCoroutine(GD2P.VerifieSiUneCarteBouge_Coroutine(GD2P.jeu_Main));
        yield return null;
        Invoke("FinaliserLeTour", 0.2f);
    }

    public void FinaliserLeTour()
    {
        StartCoroutine(FinaliserLeTour_Coroutine());
    }

    private IEnumerator FinaliserLeTour_Coroutine()
    {
        //PAM.FermerLePanneauAction();
        //PM.RendreToutesLesCases_NonSelectionables();

        //yield return StartCoroutine(GD2P.DefausserLaMainEnFinDeTour_Coroutine());

        //yield return StartCoroutine(GD2P.AttendreFinMouvementCartes_Coroutine());

        //boutonFinDeTour_P1.GetComponent<Bouton_FinDeTour>().AfficherNbDeSupportLumaction(0);
        // boutonFinDeTour_P2.GetComponent<Bouton_FinDeTour>().AfficherNbDeSupportLumaction(0);
        yield return StartCoroutine(MM.DefausserToutesLesCartesDeLaMain_Coroutine());
        joueurActif = Joueur.Game;
        DefinirQuelBoutonFinDeTourEstActif();
        
        yield return new WaitForSeconds(0.2f);

        ChangementDeJoueur();
    }
}
