using System;
using System.Collections;
using System.Collections.Generic;
//using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static Elements;

public class DeckManager : MonoBehaviour
{
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;
    
    [Space(10)]

    [Header("<b><color=#FFDC99>DATABASE</color></b>")]
    public Cartes_DataBase cartes_DataBase;

    [Space(10)]

    [Header("<b><color=#FFDC99>SPRITES</color></b>")]
    public Sprite carte_Verso;
    public Sprite sceau_Promouvoir;
    public Sprite sceau_Bannir;
    public Sprite sceau_Condamner;


    [Space(10)]

    [Header("<b><color=#FFDC99>TOURBILLON</color></b>")]
    public Transform centre_Tourbillon;
    public float tempsEntreEjectionCartes;
    public float tempsDeplacementVersCercle;
    [Range(0f, 10f)]
    public int rayonCercleMelange;
    
    
    [Range(0f,360f)]
    public float vitesseTourbillon_Min;
    [Range(0f, 3600f)]
    public int vitesseTourbillon_Max;
    [Range(0f, 1000f)]
    public float accelerationTourbillon;
    [Range(0f,10f)]
    public int vitesseReductionRayon;
    [Range(0f, 1f)]
    public float tempsRetournementCarte;

    private int nombreCartesTerminees;

    [Space(10)]

    // P1
    [Header("<b><color=#FFDC99>P1</color></b>")]
    public Transform zone_Deck_P1;
    public GameObject deck_P1;
    public List<Carte> liste_Deck_P1 = new List<Carte>();
    [Space(10)]
    public Transform zone_Defausse_P1;
    public GameObject defausse_P1;
    public List<Carte> liste_Defausse_P1 = new List<Carte>();
    [Space(10)]
    public Transform zone_Main_P1;
    public GameObject main_P1;
    public List<Carte> liste_Main_P1 = new List<Carte>();
    [Space(10)]
    public Vector3 decalage_EpaisseurDeck_P1;

    [Space(10)]

    // P2
    [Header("<b><color=#FFDC99>P2</color></b>")]
    public Transform zone_Deck_P2;
    public GameObject deck_P2;
    public List<Carte> liste_Deck_P2 = new List<Carte>();
    [Space(10)]
    public Transform zone_Defausse_P2;
    public GameObject defausse_P2;
    public List<Carte> liste_Defausse_P2 = new List<Carte>();
    [Space(10)]
    public Transform zone_Main_P2;
    public GameObject main_P2;
    public List<Carte> liste_Main_P2 = new List<Carte>();
    [Space(10)]
    public Vector3 decalage_EpaisseurDeck_P2;

    [Space(10)]

    // NEUTRE
    [Header("<b><color=#FFDC99>ACTIF</color></b>")]
    public Transform zone_Deck_Actif;
    public GameObject deck_Actif;
    public List<Carte> liste_Deck_Actif;
    [Space(10)]
    public Transform zone_Defaussse_Actif;
    public GameObject defausse_Actif;
    public List<Carte> liste_Defausse_Actif;
    [Space(10)]
    public Transform zone_Main_Actif;
    public GameObject main_Actif;
    public List<Carte> liste_Main_Actif;
    [Space(10)]
    public Vector3 decalage_EpaisseurDeck_Actif;

    void Start()
    {
        
    }
    // ============================================================
    // INITIALISATION
    // ============================================================
    public void InitialiserDeckDesJoueurs()
    {
        CreerDeckDeDepart(Joueur.P1);
        CreerDeckDeDepart(Joueur.P2);
        MelangerDeck(Joueur.P1);
        MelangerDeck(Joueur.P2);
    }
    
    // ============================================================
    // CREATION DU DECK
    // ============================================================

    public void CreerDeckDeDepart( Joueur joueurCible)
    {
        Debug.Log($"<b><color=#80D8FF> --> Création  du deck de départ de {joueurCible}</color></b>");
        
        if (GM.devTest)
        {
            AjouterCartesAuDeck(joueurCible, NomCarte.Paysan, GM.nbCarte_Paysan_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Bucheron, GM.nbCarte_Bucheron_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Mineur, GM.nbCarte_Mineur_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Marchand, GM.nbCarte_Marchand_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Tavernier, GM.nbCarte_Tavernier_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Charpentier, GM.nbCarte_Charpentier_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Batisseur, GM.nbCarte_Batisseur_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Architecte, GM.nbCarte_Architecte_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Forgeron, GM.nbCarte_Forgeron_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Aumonier, GM.nbCarte_Aumonier_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Inquisiteur, GM.nbCarte_Inquisiteur_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Mendiant, GM.nbCarte_Mendiant_DevTest);
            AjouterCartesAuDeck(joueurCible, NomCarte.Artilleur, GM.nbCarte_Artilleur_DevTest);
        }
        else
        {
            AjouterCartesAuDeck(joueurCible, NomCarte.Paysan, GM.nbCarte_Paysan_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Bucheron, GM.nbCarte_Bucheron_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Mineur, GM.nbCarte_Mineur_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Marchand, GM.nbCarte_Marchand_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Tavernier, GM.nbCarte_Tavernier_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Charpentier, GM.nbCarte_Charpentier_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Batisseur, GM.nbCarte_Batisseur_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Architecte, GM.nbCarte_Architecte_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Forgeron, GM.nbCarte_Forgeron_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Aumonier, GM.nbCarte_Aumonier_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Inquisiteur, GM.nbCarte_Inquisiteur_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Mendiant, GM.nbCarte_Mendiant_AuDebutDePartie);
            AjouterCartesAuDeck(joueurCible, NomCarte.Artilleur, GM.nbCarte_Artilleur_AuDebutDePartie);
        }
            
    }

    public void AjouterCartesAuDeck(Joueur joueurCible, NomCarte nomCarte, int nbExemplaire)
    {
        List<Carte> liste_DeckCible;
        GameObject deckCible;
        Transform zone_DeckCible;

        if ( joueurCible == Joueur.P1)
        {
            liste_DeckCible = liste_Deck_P1;
            deckCible = deck_P1;
            zone_DeckCible = zone_Deck_P1;
        }
        else
        {
            liste_DeckCible = liste_Deck_P2;
            deckCible = deck_P2;
            zone_DeckCible = zone_Deck_P2;
        }

        Carte_Data carteData = cartes_DataBase.TrouverCarteDansDataBase(nomCarte);

        if (carteData == null)
        {
            Debug.LogError($"<b><color=#FF0000>!!! Impossible d'ajouter les cartes : {nomCarte} introuvable dans la Database !</color></b>");
            return; 
        }

        for (int i = 0; i < nbExemplaire; i++)
        {
            Carte carte = new Carte(carteData, joueurCible);
            liste_DeckCible.Add(carte);
            GM.RM.AjouterCarteAuRegistre(joueurCible, carte);
            CreerVisuelDeLaCarte(joueurCible, deckCible, zone_DeckCible, carte);
        }
    }

    public void CreerVisuelDeLaCarte(Joueur joueurCible, GameObject deckCible, Transform zone_DeckCible, Carte carte)
    {
        Debug.Log($"<b><color=#80D8FF> --> Visuel de carte créé : {carte.carteData.nom}  dans l'objet {deckCible.name}</color></b>");

        GameObject carteGO = Instantiate(carte.carteData.carteGameObject, zone_DeckCible.position, Quaternion.identity, deckCible.transform);

        carte.GM = GM;
        carte.gameObject = carteGO;

        CarteInteraction carteInteraction = carteGO.AddComponent<CarteInteraction>();
        carteInteraction.carte = carte;
        carteInteraction.GM = GM;

        carte.InitialiserCarte();
        carte.MiseAJourVisuelCarte(false, "Deck", 0);
        carteGO.GetComponent<BoxCollider2D>().enabled = false;
        carte.MasquerCarteLumSelect();
        carte.MasquerSceauJugement();
    }

    public void AjouterCarteALaDefausse(Joueur joueurCible, Carte carteCible)
    {
        List<Carte> liste_DefausseCible;
        GameObject defausseCible;
        Transform zone_DefausseCible;

        if (joueurCible == Joueur.P1)
        {
            liste_DefausseCible = liste_Defausse_P1;
            defausseCible = defausse_P1;
            zone_DefausseCible = zone_Defausse_P1;
        }
        else
        {
            liste_DefausseCible = liste_Defausse_P2;
            defausseCible = defausse_P2;
            zone_DefausseCible = zone_Defausse_P2;
        }

        carteCible.MiseAJourVisuelCarte(true, "PremierPlan", 100);
        
        StartCoroutine(DeplacerCarteVersDefausse_Coroutine(joueurCible, carteCible, defausseCible, zone_DefausseCible, liste_DefausseCible));

        Debug.Log($"<b><color=#80D8FF> --> la carte : {carteCible.carteData.nom} est ajoutée à {defausseCible.name}</color></b>");
    }

    public IEnumerator DeplacerCarteVersDefausse_Coroutine(Joueur joueurCible,Carte carteCible, GameObject defausseCible, Transform zone_DefausseCible, List<Carte> liste_DefausseCible)
    {
        Transform transformCarte = carteCible.gameObject.transform;

        Vector3 positionDepart = transformCarte.position;
        Vector3 positionFinale = zone_DefausseCible.position;

        transformCarte.SetParent(defausseCible.transform, true);

        float temps = 0f;
        float duree = GM.tempsDeplacementDesCartes;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float t = temps / duree;
            float mouvement = 1f - Mathf.Pow(1f - t, 3f);

            transformCarte.position = Vector3.Lerp(positionDepart, positionFinale, mouvement);

            yield return null;
        }

        transformCarte.position = positionFinale;

        carteCible.MiseAJourVisuelCarte(true, "Defausse", (GM.DM.liste_Defausse_Actif.Count) * 10);

        GM.RM.AjouterCarteAuRegistre(joueurCible, carteCible);
        liste_DefausseCible.Add(carteCible);
    }

    // ============================================================
    // MELANGE DU DECK
    // ============================================================

    public void MelangerDeck(Joueur joueurCible)
    {
        GameObject deckCible;
        List<Carte> liste_Deck_Cible;
        Vector3 decalage_EpaisseurDeck_Cible;
        Transform zone_Deck_Cible;

        if (joueurCible == Joueur.P1)
        {
            deckCible = deck_P1;
            liste_Deck_Cible = liste_Deck_P1;
            decalage_EpaisseurDeck_Cible = decalage_EpaisseurDeck_P1;
            zone_Deck_Cible = zone_Deck_P1;
        }
        else
        {
            deckCible = deck_P2;
            liste_Deck_Cible = liste_Deck_P2;
            decalage_EpaisseurDeck_Cible = decalage_EpaisseurDeck_P2;
            zone_Deck_Cible = zone_Deck_P2;
        }

        Debug.Log($"<b><color=#80D8FF> /// Mélange du deck de {joueurCible}, total : {liste_Deck_Cible.Count} cartes </color></b>");

        for (int i = 0; i < liste_Deck_Cible.Count; i++)
        {
            Carte temp = liste_Deck_Cible[i];
            int randomIndex = UnityEngine.Random.Range(i, liste_Deck_Cible.Count);
            liste_Deck_Cible[i] = liste_Deck_Cible[randomIndex];
            liste_Deck_Cible[randomIndex] = temp;

            liste_Deck_Cible[i].gameObject.transform.position = zone_Deck_Cible.position + (decalage_EpaisseurDeck_Cible * i);
            liste_Deck_Cible[i].gameObject.transform.SetParent(deckCible.transform);

            liste_Deck_Cible[i].MiseAJourVisuelCarte(false, "Deck", liste_Deck_Cible.IndexOf(liste_Deck_Cible[i]) * 10);
        }
    }

    // ============================================================
    // RECYCLAGE DE DEFAUSSE
    // ============================================================

    public IEnumerator DemnderRecyclageDefausse_Coroutine()
    {
        yield return StartCoroutine(RecyclageDefausse_Coroutine());
    }

    private IEnumerator RecyclageDefausse_Coroutine()
    {
        int nombreCartes = liste_Defausse_Actif.Count;
        nombreCartesTerminees = 0;

        for (int i = 0; i < nombreCartes; i++)
        {
            Carte carte = liste_Defausse_Actif[0];

            liste_Defausse_Actif.RemoveAt(0);
            liste_Deck_Actif.Add(carte);

            StartCoroutine(EnvoyerCarteVersCercleMelange_Coroutine(carte));

            yield return new WaitForSeconds(tempsEntreEjectionCartes);
        }

        while (nombreCartesTerminees < nombreCartes)
        {
            yield return null;
        }

        Debug.Log($"<b><color=#80D8FF>/// Toutes les cartes de la defausse de {GM.joueurActif} ont été renvoyées vers le deck !</color></b>");

        MelangerDeck(GM.joueurActif);
    }

    // ============================================================
    // ANIMATION RECYCLAGE
    // ============================================================

    private IEnumerator EnvoyerCarteVersCercleMelange_Coroutine(Carte carte)
    {
        Transform carteGO = carte.gameObject.transform;
        int indexCarte = liste_Deck_Actif.Count - 1;
        Vector3 centre = zone_Deck_Actif.position + (decalage_EpaisseurDeck_Actif * indexCarte);
        centre_Tourbillon.position = centre;

        Vector3 positionDepart = carteGO.position;

        Vector3 positionArrivee = centre + Vector3.up * rayonCercleMelange;

        Vector3 directionCourbe = Vector3.left;

        if (GM.joueurActif == Joueur.P2)
        {
            directionCourbe = Vector3.right;
        }

        Vector3 positionControle = centre + directionCourbe * rayonCercleMelange * 1f;

        float temps = 0f;

        Vector3 scaleOriginal = carteGO.localScale;

        float angleDepart = carteGO.eulerAngles.z;
        float angleFinal;

        if (GM.joueurActif == Joueur.P1)
        {
            angleFinal = angleDepart - 90f;
        }
        else
        {
            angleFinal = angleDepart + 90f;
        }

        while (temps < tempsDeplacementVersCercle)
        {
            temps += Time.deltaTime;

            float progression = temps / tempsDeplacementVersCercle;

            Vector3 point1 = Vector3.Lerp(positionDepart, positionControle, progression);
            Vector3 point2 = Vector3.Lerp(positionControle, positionArrivee, progression);

            carteGO.position = Vector3.Lerp(point1, point2, progression);

            carteGO.rotation = Quaternion.Euler(0f, 0f, Mathf.LerpAngle(angleDepart, angleFinal, progression));

            carteGO.localScale = new Vector3(Mathf.Lerp(scaleOriginal.x, 0f, progression), scaleOriginal.y, scaleOriginal.z);

            yield return null;
        }

        carteGO.position = positionArrivee;
        carteGO.rotation = Quaternion.Euler(0f, 0f, angleFinal);
        carteGO.localScale = new Vector3(0f, scaleOriginal.y, scaleOriginal.z);

        //carte.MiseAJourVisuelCarte(false, "Deck", 10);
        carte.MiseAJourVisuelCarte(false, "Deck", liste_Deck_Actif.IndexOf(carte) * 10);
        
        yield return StartCoroutine(FaireTournerCarte_Coroutine(carte, scaleOriginal, centre));
    }

    private IEnumerator FaireTournerCarte_Coroutine(Carte carte, Vector3 scaleOriginal, Vector3 centre)
    {
        Transform objet = carte.gameObject.transform;

        float angle = 90f;
        float vitesseActuelle = vitesseTourbillon_Min;
        float rayonActuel = rayonCercleMelange;

        float tempsRetour = 0f;

        while (rayonActuel > 0f)
        {
            tempsRetour += Time.deltaTime;

            float progressionRetour = Mathf.Clamp01(tempsRetour / tempsRetournementCarte);

            float scaleX = Mathf.Lerp(0f, scaleOriginal.x, progressionRetour);

            objet.localScale = new Vector3(scaleX, scaleOriginal.y, scaleOriginal.z);

            vitesseActuelle = Mathf.MoveTowards(vitesseActuelle, vitesseTourbillon_Max, accelerationTourbillon * Time.deltaTime);

            rayonActuel = Mathf.MoveTowards(rayonActuel, 0f, vitesseReductionRayon * Time.deltaTime);

            if (GM.joueurActif == Joueur.P1)
            {
                angle -= vitesseActuelle * Time.deltaTime;
            }
            else
            {
                angle += vitesseActuelle * Time.deltaTime;
            }

            float angleRadians = angle * Mathf.Deg2Rad;

            float x = centre.x + Mathf.Cos(angleRadians) * rayonActuel;
            float y = centre.y + Mathf.Sin(angleRadians) * rayonActuel;

            objet.position = new Vector3(x, y, objet.position.z);

            objet.rotation = Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }

        objet.position = centre;

        objet.rotation = Quaternion.Euler(0f, 0f, 0f);

        objet.localScale = scaleOriginal;

        nombreCartesTerminees++;
    }
}
