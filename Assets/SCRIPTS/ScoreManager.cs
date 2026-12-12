using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static Elements;

public class ScoreManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;

    [Space(10)]

    [Header("<b><color=#FFDC99>SCORE DES JOUEURS</color></b>")]
    public ScoreJoueur score_P1 = new ScoreJoueur();
    [Space(10)]
    public ScoreJoueur score_P2 = new ScoreJoueur();


    [Space(10)]

    // STOCKS 
    [Header("<b><color=#FFDC99>STOCKS</color></b>")]
    public GameObject stock_Prefab;
    public float posInit_Stock;
    public float espacement_Stock;
    [Space(10)]
    public int nbDeStocksMax;
    public int nbDeSegmentsParStock;
    [Space(10)]
    private List<GameObject> liste_Stocks_Nourriture_P1 = new List<GameObject>();
    private List<GameObject> liste_Stocks_Bois_P1 = new List<GameObject>();
    private List<GameObject> liste_Stocks_Pierre_P1 = new List<GameObject>();
    private List<GameObject> liste_Stocks_Charbon_P1 = new List<GameObject>();
    private List<GameObject> liste_Stocks_Metal_P1 = new List<GameObject>();
    [Space(10)]
    private List<GameObject> liste_Stocks_Nourriture_P2 = new List<GameObject>();
    private List<GameObject> liste_Stocks_Bois_P2 = new List<GameObject>();
    private List<GameObject> liste_Stocks_Pierre_P2 = new List<GameObject>();
    private List<GameObject> liste_Stocks_Charbon_P2 = new List<GameObject>();
    private List<GameObject> liste_Stocks_Metal_P2 = new List<GameObject>();

    [Space(10)]

    // SEGMENTS
    [Header("<b><color=#FFDC99>SEGMENTS</color></b>")]
    public GameObject segment_Prefab;
    public float posInit_Segment;
    public float espacement_Segment;
    public Vector3 tailleSegment;
    [Space(10)]
    private List<GameObject> liste_Segments_Nourriture_P1 = new List<GameObject>();
    private List<GameObject> liste_Segments_Bois_P1 = new List<GameObject>();
    private List<GameObject> liste_Segments_Pierre_P1 = new List<GameObject>();
    private List<GameObject> liste_Segments_Charbon_P1 = new List<GameObject>();
    private List<GameObject> liste_Segments_Metal_P1 = new List<GameObject>();
    [Space(10)]
    private List<GameObject> liste_Segments_Nourriture_P2 = new List<GameObject>();
    private List<GameObject> liste_Segments_Bois_P2 = new List<GameObject>();
    private List<GameObject> liste_Segments_Pierre_P2 = new List<GameObject>();
    private List<GameObject> liste_Segments_Charbon_P2 = new List<GameObject>();
    private List<GameObject> liste_Segments_Metal_P2 = new List<GameObject>();
    [Space(10)]
    public float dureeAnimationSegment;
    [Space(10)]
    private Dictionary<List<GameObject>, Coroutine> animationsSegments = new Dictionary<List<GameObject>, Coroutine>();

    [Space(10)]

    // PARAMETRES COMPTEUR PIECES
    [Header("<b><color=#FFDC99>PARAMETRES COMPTEUR PIECES</color></b>")]
    public float tempsEntreChaquePiece ;

    [Space(10)]

    // COMPTEUR PIECES P1
    [Header("<b><color=#FFDC99>COMPTEUR PIECES P1</color></b>")]
    public TMP_Text txt_nbPieces_P1;

    [Space(10)]

    // COMPTEUR PIECES P2
    [Header("<b><color=#FFDC99>COMPTEUR PIECES P2</color></b>")]
    public TMP_Text txt_nbPieces_P2;

    [Space(10)]

    // BARRE RESSOURCE P1
    [Header("<b><color=#FFDC99>BARRE RESSOURCE P1</color></b>")]

    public GameObject barreRessource_Nourriture_P1;
    public GameObject barreRessource_Bois_P1;
    public GameObject barreRessource_Pierre_P1;
    public GameObject barreRessource_Charbon_P1;
    public GameObject barreRessource_Metal_P1;
    
    [Space(10)]

    // BARRE RESSOURCE P2
    [Header("<b><color=#FFDC99>BARRE RESSOURCE P2</color></b>")]

    public GameObject barreRessource_Nourriture_P2;
    public GameObject barreRessource_Bois_P2;
    public GameObject barreRessource_Pierre_P2;
    public GameObject barreRessource_Charbon_P2;
    public GameObject barreRessource_Metal_P2;

    [Space(10)]

    //SPRITES ICONES RESSOURCES
    [Header("<b><color=#FFDC99>SPRITES ICONES RESSOURCES</color></b>")]
    public Sprite iconeRessource_Nourriture;
    public Sprite iconeRessource_Bois;
    public Sprite iconeRessource_Pierre;
    public Sprite iconeRessource_Charbon;
    public Sprite iconeRessource_Metal;

    [Space(10)]

    //JETONS RESSOURCES
    [Header("<b><color=#FFDC99>JETONS RESSOURCES</color></b>")]
    public GameObject jetonRessource_Prefab;

    [Space(10)]

    public Sprite sprite_Jeton_Nourriture;
    public Sprite sprite_Jeton_Bois;
    public Sprite sprite_Jeton_Pierre;
    public Sprite sprite_Jeton_Charbon;
    public Sprite sprite_Jeton_Metal;
    public Sprite sprite_Jeton_Piece;

    // ============================================================
    // INITIALISATION DES TABLEAUX DE SCORE
    // ============================================================
    public void InitialiserBarreRessource()
    {
        AfficherIconeBarreRessource();
        InstancierTousLesStocks();
        MiseAJourNbStock(Joueur.P1);
        MiseAJourNbStock(Joueur.P2);
    }

    public void AfficherScoreDebutDePartie(Joueur joueurCible, Ressource ressourceCible, int quantite)
    {
        ScoreJoueur score = ObtenirScore(joueurCible);
        score.scorePiece = quantite;

        if (ressourceCible == Ressource.Piece)
        {
            TMP_Text txtCible;
            if (joueurCible == Joueur.P1)
            {
                txtCible = txt_nbPieces_P1;
            }
            else if (joueurCible == Joueur.P2)
            {
                txtCible = txt_nbPieces_P2;
            }
            else
            {
                return;
            }

            txtCible.text = score.scorePiece.ToString();
            return;
        }
    }

    public void AfficherIconeBarreRessource()
    {
        ConfigurerIconesBarreRessource(barreRessource_Nourriture_P1, GM.couleur_Ressource_Nourriture, iconeRessource_Nourriture);
        ConfigurerIconesBarreRessource(barreRessource_Bois_P1, GM.couleur_Ressource_Bois, iconeRessource_Bois);
        ConfigurerIconesBarreRessource(barreRessource_Pierre_P1, GM.couleur_Ressource_Pierre, iconeRessource_Pierre);
        ConfigurerIconesBarreRessource(barreRessource_Charbon_P1, GM.couleur_Ressource_Charbon, iconeRessource_Charbon);
        ConfigurerIconesBarreRessource(barreRessource_Metal_P1, GM.couleur_Ressource_Metal, iconeRessource_Metal);

        ConfigurerIconesBarreRessource(barreRessource_Nourriture_P2, GM.couleur_Ressource_Nourriture, iconeRessource_Nourriture);
        ConfigurerIconesBarreRessource(barreRessource_Bois_P2, GM.couleur_Ressource_Bois, iconeRessource_Bois);
        ConfigurerIconesBarreRessource(barreRessource_Pierre_P2, GM.couleur_Ressource_Pierre, iconeRessource_Pierre);
        ConfigurerIconesBarreRessource(barreRessource_Charbon_P2, GM.couleur_Ressource_Charbon, iconeRessource_Charbon);
        ConfigurerIconesBarreRessource(barreRessource_Metal_P2, GM.couleur_Ressource_Metal, iconeRessource_Metal);
    }

    public void ConfigurerIconesBarreRessource(GameObject barre, Color couleur, Sprite icone)
    {
        barre.transform.Find("porteIcone_BarreRessource").GetComponent<SpriteRenderer>().color = couleur;
        barre.transform.Find("iconeRessource").GetComponent<SpriteRenderer>().sprite = icone;
    }

    public void InstancierTousLesStocks()
    {
        InstancierStocksEtSegments(barreRessource_Nourriture_P1, liste_Stocks_Nourriture_P1, liste_Segments_Nourriture_P1, GM.couleur_Ressource_Nourriture);
        InstancierStocksEtSegments(barreRessource_Bois_P1, liste_Stocks_Bois_P1, liste_Segments_Bois_P1, GM.couleur_Ressource_Bois);
        InstancierStocksEtSegments(barreRessource_Pierre_P1, liste_Stocks_Pierre_P1, liste_Segments_Pierre_P1, GM.couleur_Ressource_Pierre);
        InstancierStocksEtSegments(barreRessource_Charbon_P1, liste_Stocks_Charbon_P1, liste_Segments_Charbon_P1, GM.couleur_Ressource_Charbon);
        InstancierStocksEtSegments(barreRessource_Metal_P1, liste_Stocks_Metal_P1, liste_Segments_Metal_P1, GM.couleur_Ressource_Metal);

        InstancierStocksEtSegments(barreRessource_Nourriture_P2, liste_Stocks_Nourriture_P2, liste_Segments_Nourriture_P2, GM.couleur_Ressource_Nourriture);
        InstancierStocksEtSegments(barreRessource_Bois_P2, liste_Stocks_Bois_P2, liste_Segments_Bois_P2, GM.couleur_Ressource_Bois);
        InstancierStocksEtSegments(barreRessource_Pierre_P2, liste_Stocks_Pierre_P2, liste_Segments_Pierre_P2, GM.couleur_Ressource_Pierre);
        InstancierStocksEtSegments(barreRessource_Charbon_P2, liste_Stocks_Charbon_P2, liste_Segments_Charbon_P2, GM.couleur_Ressource_Charbon);
        InstancierStocksEtSegments(barreRessource_Metal_P2, liste_Stocks_Metal_P2, liste_Segments_Metal_P2, GM.couleur_Ressource_Metal);
    }

    public void InstancierStocksEtSegments(GameObject barreRessourceCible, List<GameObject> listeStocks, List<GameObject> listeSegments, Color couleurRessource)
    {
        for (int i = 0; i < nbDeStocksMax; i++)
        {
            GameObject stock = Instantiate(stock_Prefab, barreRessourceCible.transform);
            stock.transform.localPosition = new Vector3((i * espacement_Stock) + posInit_Stock, 0f, 0f);
            stock.SetActive(false);
            listeStocks.Add(stock);

            for (int j = 0; j < nbDeSegmentsParStock; j++)
            {
                GameObject segment = Instantiate(segment_Prefab, stock.transform);
                segment.transform.localPosition = new Vector3(posInit_Segment + (j * espacement_Segment), 0f, 0f);
                segment.GetComponent<SpriteRenderer>().color = couleurRessource;
                segment.SetActive(false);
                listeSegments.Add(segment);
            }
        }
    }

    public ScoreJoueur ObtenirScore(Joueur joueurCible)
    {
        switch (joueurCible)
        {
            case Joueur.P1:
                return score_P1;

            case Joueur.P2:
                return score_P2;

            default:
                return null;
        }
    }

    // ============================================================
    // AFFICHER LES SCORES EN DEBUT DE PARTIE
    // ============================================================
    public void InitialiserScoreRessourcesDebutDePartie(Joueur joueurCible)
    {
        if(GM.devTest)
        {
            AfficherScoreDebutDePartie(joueurCible, Ressource.Piece, GM.nbPieces_DevTest);

            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Nourriture, GM.nbNourritures_DevTest));
            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Bois, GM.nbBois_DevTest));
            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Pierre, GM.nbPierres_DevTest));
            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Charbon, GM.nbCharbons_DevTest));
            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Metal, GM.nbMetals_DevTest));
        }
        else
        {
            AfficherScoreDebutDePartie(joueurCible, Ressource.Piece, GM.nbPieces_DebutDePartie);

            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Nourriture, GM.nbNourritures_DebutDePartie));
            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Bois, GM.nbBois_DebutDePartie));
            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Pierre, GM.nbPierres_DebutDePartie));
            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Charbon, GM.nbCharbons_DebutDePartie));
            StartCoroutine(ModifierScore_Coroutine(joueurCible, Ressource.Metal, GM.nbMetals_DebutDePartie));
        }
            
    }

    // ============================================================
    // GESTION DES STOCK DES ENTREPOTS
    // ============================================================

    public int CapaciteStockageDesEntrepots(Joueur joueurCible)
    {
        int nbEntrepots = ObtenirScore(joueurCible).nbEntrepots;
        return (nbEntrepots + 1) * nbDeSegmentsParStock;
    }

    public void MiseAJourNbStock(Joueur joueurCible)
    {
        ScoreJoueur scoreJoueurCible = ObtenirScore(joueurCible);
        if (scoreJoueurCible == null) return;

        int nbEntrepots = scoreJoueurCible.nbEntrepots;
        int capaciteStockage = CapaciteStockageDesEntrepots(joueurCible);

        List<GameObject>[] listesStocks;
        Ressource[] ressources = { Ressource.Nourriture, Ressource.Bois, Ressource.Pierre, Ressource.Charbon, Ressource.Metal };

        if (joueurCible == Joueur.P1)
        {
            listesStocks = new List<GameObject>[] { liste_Stocks_Nourriture_P1, liste_Stocks_Bois_P1, liste_Stocks_Pierre_P1, liste_Stocks_Charbon_P1, liste_Stocks_Metal_P1 };
        }
        else
        {
            listesStocks = new List<GameObject>[] { liste_Stocks_Nourriture_P2, liste_Stocks_Bois_P2, liste_Stocks_Pierre_P2, liste_Stocks_Charbon_P2, liste_Stocks_Metal_P2 };
        }

        for (int i = 0; i < ressources.Length; i++)
        {
            AfficherStocks(listesStocks[i], nbEntrepots);

            List<GameObject> segments = ObtenirListeSegments(joueurCible, ressources[i]);

            switch (ressources[i])
            {
                case Ressource.Nourriture:
                    AjusterScoreAuCapaciteDeStockage(ref scoreJoueurCible.scoreNourriture, capaciteStockage, segments);
                    break;
                case Ressource.Bois:
                    AjusterScoreAuCapaciteDeStockage(ref scoreJoueurCible.scoreBois, capaciteStockage, segments);
                    break;
                case Ressource.Pierre:
                    AjusterScoreAuCapaciteDeStockage(ref scoreJoueurCible.scorePierre, capaciteStockage, segments);
                    break;
                case Ressource.Charbon:
                    AjusterScoreAuCapaciteDeStockage(ref scoreJoueurCible.scoreCharbon, capaciteStockage, segments);
                    break;
                case Ressource.Metal:
                    AjusterScoreAuCapaciteDeStockage(ref scoreJoueurCible.scoreMetal, capaciteStockage, segments);
                    break;
            }
        }

        Debug.Log($"<b><color=#FF5500> /// Mise a jour du nombre de stock de {joueurCible}</color></b>");
    }

    public void AjusterScoreAuCapaciteDeStockage(ref int scoreRessource, int capaciteStockage, List<GameObject> listeSegments)
    {
        int ancienScore = scoreRessource;
        int nouveauScore = Mathf.Clamp(ancienScore, 0, capaciteStockage);

        if (ancienScore == nouveauScore) return;

        scoreRessource = nouveauScore;

        StartCoroutine(AnimerSegments(ancienScore, nouveauScore, listeSegments));
    }

    public void AfficherStocks(List<GameObject> listeStocks, int nbEntrepots)
    {
        int nbStocks = Mathf.Clamp(nbEntrepots + 1, 1, listeStocks.Count);

        for (int i = 0; i < listeStocks.Count; i++)
        {
            listeStocks[i].SetActive(i < nbStocks);
        }
    }

    // ============================================================
    // MODIFICATION DU NOMBRE DE BATIMENT
    // ============================================================

    public void ModifierNombreDeBatiment(Joueur joueurCible, TypeTuile batimenCible, int quantiteDeBatiment)
    {
        ScoreJoueur score = ObtenirScore(joueurCible);

        if (score == null) return;

        int nbBatimentCible = 0;

        switch (batimenCible)
        {
            case TypeTuile.Chateau:
                score.nbChateaux += quantiteDeBatiment;
                nbBatimentCible = score.nbChateaux;
                break;

            case TypeTuile.AileDeChateau:
                score.nbAilesDeChateaux += quantiteDeBatiment;
                nbBatimentCible = score.nbAilesDeChateaux;
                break;

            case TypeTuile.Entrepot:
                score.nbEntrepots += quantiteDeBatiment;
                nbBatimentCible = score.nbEntrepots; 
                break;

            case TypeTuile.Marche:
                score.nbMarches += quantiteDeBatiment;
                nbBatimentCible = score.nbMarches;
                break;

            case TypeTuile.Taverne:
                score.nbTavernes += quantiteDeBatiment;
                nbBatimentCible = score.nbTavernes;
                break;

            case TypeTuile.Maison:
                score.nbMaisons += quantiteDeBatiment;
                nbBatimentCible = score.nbMaisons;
                break;

            case TypeTuile.Forge:
                score.nbForges += quantiteDeBatiment;
                nbBatimentCible = score.nbForges;
                break;

            case TypeTuile.Chapelle:
                score.nbChapelles += quantiteDeBatiment;
                nbBatimentCible = score.nbChapelles;
                break;

            case TypeTuile.Sanctuaire:
                score.nbSanctuaires += quantiteDeBatiment;
                nbBatimentCible = score.nbSanctuaires;
                break;

            case TypeTuile.Flambeau:
                score.nbFlambeaux += quantiteDeBatiment;
                nbBatimentCible = score.nbFlambeaux;
                break;

            case TypeTuile.Canon:
                score.nbCanons += quantiteDeBatiment;
                nbBatimentCible = score.nbCanons;
                break;

            default:
                Debug.Log($"<b><color=#FF5500> !!! Pas de comptage atribué au nombre de {batimenCible}</color></b>");
                break;
        }

        //nbBatimentCible += quantite;
        if(batimenCible == TypeTuile.Entrepot)
        {
            MiseAJourNbStock(joueurCible);
        }
        

        if (quantiteDeBatiment > 0)
        {
            Debug.Log($"<b><color=#FF5500> --> {joueurCible} ajoute {quantiteDeBatiment} {batimenCible} à son score ( nombre total de tuile de {batimenCible} = {nbBatimentCible} )</color></b>");
        }
        else
        {
            Debug.Log($"<b><color=#FF5500> --> {joueurCible} enlève {quantiteDeBatiment} {batimenCible} à son score ( nombre total de tuile de {batimenCible} = {nbBatimentCible} )</color></b>");
        }
    }

    // ============================================================
    // PAYER LE COUT EN RESSOURCE DE LA CARTE 
    // ============================================================

    public IEnumerator PayerCoutRessourceCarte_Coroutine(Carte carteCible)
    {
        Debug.Log($"<b><color=#FF5500> --> Paiement des ressources de la carte {carteCible.carteData.nom} </color></b>");

        if (carteCible.carteData.coutEnNourriture < 0)
        {
            yield return StartCoroutine(ModifierScore_Coroutine(GM.joueurActif,Ressource.Nourriture, carteCible.carteData.coutEnNourriture, carteCible.gameObject));
        }

        if (carteCible.carteData.coutEnBois < 0)
        {
            yield return StartCoroutine(ModifierScore_Coroutine(GM.joueurActif, Ressource.Bois, carteCible.carteData.coutEnBois, carteCible.gameObject));
        }

        if (carteCible.carteData.coutEnPierre < 0)
        {
            yield return StartCoroutine(ModifierScore_Coroutine(GM.joueurActif, Ressource.Pierre, carteCible.carteData.coutEnPierre, carteCible.gameObject));
        }

        if (carteCible.carteData.coutEnCharbon < 0)
        {
            yield return StartCoroutine(ModifierScore_Coroutine(GM.joueurActif, Ressource.Charbon, carteCible.carteData.coutEnCharbon, carteCible.gameObject));
        }

        if (carteCible.carteData.coutEnMetal < 0)
        {
            yield return StartCoroutine(ModifierScore_Coroutine(GM.joueurActif, Ressource.Metal, carteCible.carteData.coutEnMetal, carteCible.gameObject));
        }
    }

    // ============================================================
    // RECEVOIR LES RESSOURCEs DE LA CARTE 
    // ============================================================

    public IEnumerator RecevoirCoutRessourceCarte_Coroutine(Carte carteCible)
    {
        Debug.Log($"<b><color=#FF5500> --> Gain des ressources de la carte {carteCible.carteData.nom} ( {carteCible.nombreDeRessourcesTransportees} {carteCible.ressourceTransportees} ) </color></b>");
        yield return StartCoroutine(ModifierScore_Coroutine(GM.joueurActif, carteCible.ressourceTransportees, carteCible.nombreDeRessourcesTransportees, carteCible.gameObject));
    }

    // ============================================================
    // MODIFICATION DU SCORE
    // ============================================================

    public IEnumerator ModifierScore_Coroutine(Joueur joueurCible, Ressource ressourceCible, int quantite, GameObject objetEmetteur = null)
    {
        ScoreJoueur score = ObtenirScore(joueurCible);

        if (score == null) yield break;

        int ancienScore;
        int nouveauScore;

        if (ressourceCible == Ressource.Piece)
        {
            ancienScore = score.scorePiece;
            score.scorePiece = Mathf.Clamp(score.scorePiece + quantite, 0, GM.limiteDePiece);
            nouveauScore = score.scorePiece;
            yield return StartCoroutine(DemanderEmissionDeJetonRessource(quantite, ressourceCible, objetEmetteur));
            MiseAJourNombreDePieces(joueurCible, ancienScore, nouveauScore);
            yield break;
        }

        int capaciteStockage = CapaciteStockageDesEntrepots(joueurCible);
        
        switch (ressourceCible)
        {
            case Ressource.Nourriture:
                ancienScore = score.scoreNourriture;
                nouveauScore = Mathf.Clamp(ancienScore + quantite, 0, capaciteStockage);
                score.scoreNourriture = nouveauScore;
                break;

            case Ressource.Bois:
                ancienScore = score.scoreBois;
                nouveauScore = Mathf.Clamp(ancienScore + quantite, 0, capaciteStockage);
                score.scoreBois = nouveauScore;
                break;

            case Ressource.Pierre:
                ancienScore = score.scorePierre;
                nouveauScore = Mathf.Clamp(ancienScore + quantite, 0, capaciteStockage);
                score.scorePierre = nouveauScore;
                break;

            case Ressource.Charbon:
                ancienScore = score.scoreCharbon;
                nouveauScore = Mathf.Clamp(ancienScore + quantite, 0, capaciteStockage);
                score.scoreCharbon = nouveauScore;
                break;

            case Ressource.Metal:
                ancienScore = score.scoreMetal;
                nouveauScore = Mathf.Clamp(ancienScore + quantite, 0, capaciteStockage);
                score.scoreMetal = nouveauScore;
                break;

            default:
                ancienScore = 0;
                nouveauScore = 0;
                break;
        }

        Debug.Log($"<b><color=#FF5500> --> {joueurCible} modifie son score de {quantite} {ressourceCible} ( nouveau score  : {nouveauScore} )</color></b>");

        List<GameObject> listeSegments = ObtenirListeSegments(joueurCible, ressourceCible);

        StartCoroutine(DemanderEmissionDeJetonRessource(quantite, ressourceCible, objetEmetteur));

        yield return StartCoroutine(AnimerSegments(ancienScore, nouveauScore, listeSegments));

        GM.MM.DefinirAccessibiliteDeToutesLesCartesDeLaMain();
    }

    // ============================================================
    // GESTION DES JETONS RESSOURCES
    // ============================================================
    public IEnumerator DemanderEmissionDeJetonRessource(int quantite, Ressource ressourceCible, GameObject objetEmetteur)
    {
        if (objetEmetteur != null)
        {
            Vector3 positionEmetteur = objetEmetteur.transform.position;

            for (int i = 0; i < Mathf.Abs(quantite); i++)
            {
                StartCoroutine(InstancierJetonRessource_Coroutine(ressourceCible, objetEmetteur, i, positionEmetteur));

                yield return new WaitForSeconds(GM.tempsEntreChaqueJetonRessource);
            }
        }
    }
    public IEnumerator InstancierJetonRessource_Coroutine(Ressource ressourceCible, GameObject objetEmetteur, int numJeton, Vector3 positionEmetteur)
    {
        if (ressourceCible == Ressource.Aucune)
        {
            yield break;
        }

        Sprite spriteJeton = null;
        GameObject jeton;

        switch (ressourceCible)
        {
            case Ressource.Piece:
                spriteJeton = sprite_Jeton_Piece;
                break;
            case Ressource.Nourriture:
                spriteJeton = sprite_Jeton_Nourriture;
                break;
            case Ressource.Bois:
                spriteJeton = sprite_Jeton_Bois;
                break;
            case Ressource.Pierre:
                spriteJeton = sprite_Jeton_Pierre;
                break;
            case Ressource.Charbon:
                spriteJeton = sprite_Jeton_Charbon;
                break;
            case Ressource.Metal:
                spriteJeton = sprite_Jeton_Metal;
                break;
            default:
                spriteJeton = null;
                break;
        }

        jeton = jetonRessource_Prefab;
        jeton = Instantiate(jetonRessource_Prefab);
        jeton.GetComponent<SpriteRenderer>().sprite = spriteJeton;
        jeton.transform.position = objetEmetteur.transform.position + (Vector3.up * (objetEmetteur.GetComponent<SpriteRenderer>().sprite.bounds.size.y / 2f));

        yield return StartCoroutine(LancerJeton_Coroutine(jeton, numJeton, objetEmetteur, positionEmetteur));

        Destroy(jeton);
    }

    public IEnumerator LancerJeton_Coroutine(GameObject jetonCible, int numJeton, GameObject objetEmetteur, Vector3 positionEmetteur)
    {
        Transform transformJeton = jetonCible.transform;
        SpriteRenderer sr_Jeton = jetonCible.GetComponent<SpriteRenderer>();
        SpriteRenderer sr_ObjetEmetteur = objetEmetteur.GetComponent<SpriteRenderer>();

        Vector3 positionDepart = positionEmetteur;
        Vector3 tailleDepart = transformJeton.localScale;
        Color couleur = sr_Jeton.color;

        sr_Jeton.color = new Color(couleur.r, couleur.g, couleur.b, 1f);
        sr_Jeton.sortingOrder = numJeton;

        // PARAMETRES
        float facteurGrossissement = 1.5f;
        float hauteur = sr_ObjetEmetteur.bounds.size.y + Random.Range(0.3f, 1.5f);
        float dureeTotale = 0.25f * hauteur;

        float deportHorizontal = Random.Range(0.2f, 0.9f);

        if (Random.value < 0.5f)
            deportHorizontal *= -1f;

        Vector3 tailleMaximum = tailleDepart * facteurGrossissement;

        // TRAJECTOIRE COMPLETE
        float progression = 0f;

        while (progression < 1f)
        {
            progression += Time.deltaTime / dureeTotale;
            float t = Mathf.Clamp01(progression);

            // TRAJECTOIRE EN CLOCHE
            float progressionHorizontal = t;
            float progressionVertical = 4f * t * (1f - t);

            transformJeton.position = positionDepart + new Vector3(deportHorizontal * progressionHorizontal, hauteur * progressionVertical, 0f);

            // GROSSISSEMENT
            transformJeton.localScale = Vector3.Lerp(tailleDepart, tailleMaximum, progressionVertical);

            // FONDU UNIQUEMENT SUR LES 40 DERNIERS % DE LA DESCENTE
            float progressionAlpha = Mathf.InverseLerp(0.6f, 1f, t);
            sr_Jeton.color = new Color(couleur.r, couleur.g, couleur.b, 1f - progressionAlpha);

            yield return null;
        }

        // REMISE EN POSITION FINALE
        transformJeton.position = positionDepart;
        transformJeton.localScale = tailleDepart;
        sr_Jeton.color = new Color(couleur.r, couleur.g, couleur.b, 0f);
    }

    // ============================================================
    // GESTION DES SEGMENTS
    // ============================================================

    public List<GameObject> ObtenirListeSegments(Joueur joueurCible, Ressource ressourceCible)
    {
        switch (joueurCible)
        {
            case Joueur.P1:
                switch (ressourceCible)
                {
                    case Ressource.Nourriture: return liste_Segments_Nourriture_P1;
                    case Ressource.Bois: return liste_Segments_Bois_P1;
                    case Ressource.Pierre: return liste_Segments_Pierre_P1;
                    case Ressource.Charbon: return liste_Segments_Charbon_P1;
                    case Ressource.Metal: return liste_Segments_Metal_P1;
                }
                break;

            case Joueur.P2:
                switch (ressourceCible)
                {
                    case Ressource.Nourriture: return liste_Segments_Nourriture_P2;
                    case Ressource.Bois: return liste_Segments_Bois_P2;
                    case Ressource.Pierre: return liste_Segments_Pierre_P2;
                    case Ressource.Charbon: return liste_Segments_Charbon_P2;
                    case Ressource.Metal: return liste_Segments_Metal_P2;
                }
                break;
        }

        return null;
    }

    public IEnumerator AnimerSegments(int ancienScore, int nouveauScore, List<GameObject> listeSegments)
    {
        if (nouveauScore > ancienScore)
        {
            for (int i = ancienScore; i < nouveauScore; i++)
            {
                GameObject segment = listeSegments[i];
                SpriteRenderer sprite = segment.GetComponent<SpriteRenderer>();

                segment.SetActive(true);
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0f);

                StartCoroutine(PopLeSegment(segment, sprite, true));
            }
        }
        else if (nouveauScore < ancienScore)
        {
            for (int i = ancienScore - 1; i >= nouveauScore; i--)
            {
                GameObject segment = listeSegments[i];
                SpriteRenderer sprite = segment.GetComponent<SpriteRenderer>();

                StartCoroutine(PopLeSegment(segment, sprite, false));
            }
        }
        yield return null;
    }

    public IEnumerator PopLeSegment(GameObject segment, SpriteRenderer sprite, bool apparition)
    {
        Color couleur = sprite.color;
        float alphaDepart = apparition ? 0f : 1f;
        float alphaFin = apparition ? 1f : 0f;

        Vector3 tailleDepart = apparition ? Vector3.zero : tailleSegment;
        Vector3 tailleFin = apparition ? tailleSegment : Vector3.zero;

        sprite.color = new Color(couleur.r, couleur.g, couleur.b, alphaDepart);
        segment.transform.localScale = tailleDepart;

        float progression = 0f;

        while (progression < 1f)
        {
            progression += Time.deltaTime / dureeAnimationSegment;
            float t = Mathf.Clamp01(progression);

            sprite.color = new Color(couleur.r, couleur.g, couleur.b, Mathf.Lerp(alphaDepart, alphaFin, t));
            segment.transform.localScale = Vector3.Lerp(tailleDepart * 3.5f, tailleFin * 3.5f, t);

            yield return null;
        }

        sprite.color = new Color(couleur.r, couleur.g, couleur.b, alphaFin);
        segment.transform.localScale = tailleFin;

        if( !apparition)
        {
            segment.SetActive(false);
        }
    }

    // ============================================================
    // GESTION DES PIECES
    // ============================================================

    public void MiseAJourNombreDePieces(Joueur joueurCible, int ancienScore, int nouveauScore)
    {
        TMP_Text txtCible;
        if ( joueurCible  == Joueur.P1)
        {
            txtCible = txt_nbPieces_P1;
        }
        else if (joueurCible == Joueur.P2)
        {
            txtCible = txt_nbPieces_P2;
        }
        else
        {
            return;
        }
        StartCoroutine(AnimerScorePieces(txtCible, ancienScore, nouveauScore));
    }

    public IEnumerator AnimerScorePieces (TMP_Text txtCible,int ancienScore, int nouveauScore)
    {
        int scoreActuel = ancienScore;
        txtCible.text = scoreActuel.ToString();

        while (scoreActuel != nouveauScore)
        {
            if (scoreActuel < nouveauScore)
            {
                scoreActuel++;
            }
            else
            {
                scoreActuel--;
            }

            txtCible.text = scoreActuel.ToString();

            yield return new WaitForSeconds(tempsEntreChaquePiece);
        }
    }
}
