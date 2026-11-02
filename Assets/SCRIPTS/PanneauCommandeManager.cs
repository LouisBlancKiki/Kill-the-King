using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D;
using static Elements;

public class PanneauCommandeManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;

    [Space(10)]

    // PANNEAU COMMANDE
    [Header("<b><color=#FFDC99>PANNEAU COMMANDE</color></b>")]
    public GameObject panneau_commande;
    public TMP_Text txt_Titre_Panneau_Commande;
    public GameObject cartePosition;
    public Carte carteCommandee;
    public GameObject visuelCarteCommandee;
    public int prixCommande;
    public TMP_Text txt_PrixCommande;
    Vector3 scale_Panneau_Commande;

    void Start()
    {
        panneau_commande.SetActive(false);
        scale_Panneau_Commande = panneau_commande.transform.localScale;
    }

    // ============================================================
    // CREATION DE NOUVELLE CARTE
    // ============================================================

    public void InstancierCarteCommandee(Joueur joueurCible, NomCarte nomCarte, int nbRessourceCible)
    {
        Carte_Data carteData = GM.DM.cartes_DataBase.TrouverCarteDansDataBase(nomCarte);

        if (carteData == null)
        {
            Debug.LogError($"<b><color=#FF0000>!!! Impossible de créer la carte commandée : {nomCarte} introuvable dans la Database !</color></b>");
            return;
        }

        // CREATION DE LA CARTE
        carteCommandee = new Carte(carteData, joueurCible);
        carteCommandee.nombreDeRessources = nbRessourceCible;

        // CREATION DU VISUEL
        visuelCarteCommandee = Instantiate(carteData.carteGameObject, cartePosition.transform);
        carteCommandee.gameObject = visuelCarteCommandee;

        // INITIALISATION DU VISUEL
        CarteInteraction carteInteraction = visuelCarteCommandee.AddComponent<CarteInteraction>();
        carteInteraction.carte = carteCommandee;
        carteInteraction.MM = GM.MM;

        SpriteRenderer sr = visuelCarteCommandee.GetComponent<SpriteRenderer>();
        sr.sprite = carteData.sprite_Carte;
        sr.sortingLayerName = "Panneau";
        sr.sortingOrder = 1;

        visuelCarteCommandee.GetComponent<BoxCollider2D>().enabled = false;

        carteCommandee.AfficherTxtNbRessource(carteCommandee.nombreDeRessources);

        // AJOUT AU REGISTRE
        GM.RM.AjouterCarteAuRegistre(joueurCible, carteCommandee);
    }

    // ============================================================
    // PANNEAU COMMANDE
    // ============================================================

    public void AfficherPanneauCommande(string titreCible, int prixCible, NomCarte nomCarteCible, int nbRessourceCible)
    {
        GM.PMM.DefinirAccesBoutonNegocier(false);

        txt_Titre_Panneau_Commande.text = titreCible;
        prixCommande = prixCible;
        txt_PrixCommande.text = prixCommande.ToString();

        InstancierCarteCommandee(Joueur.Game, nomCarteCible, nbRessourceCible);

        StartCoroutine(AfficherPanneauCommande_Coroutine(panneau_commande));
    }

    public IEnumerator AfficherPanneauCommande_Coroutine(GameObject tableau)
    {
        Vector3 scaleFinale = scale_Panneau_Commande;
        Vector3 scaleDepart = scaleFinale * 0.1f;
        Vector3 scaleDepassee = scaleFinale * 1.1f;

        tableau.SetActive(true);
        tableau.transform.localScale = scaleDepart;

        
        // ==========================================
        // AGRANDISSEMENT
        // ==========================================

        float temps = 0f;
        float duree = 0.2f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float t = temps / duree;
            float mouvement = 1f - Mathf.Pow(1f - t, 3f);

            tableau.transform.localScale = Vector3.Lerp(scaleDepart, scaleDepassee, mouvement);

            yield return null;
        }

        // ==========================================
        // RETOUR À LA TAILLE NORMALE
        // ==========================================

        temps = 0f;
        duree = 0.12f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float t = temps / duree;
            float mouvement = 1f - Mathf.Pow(1f - t, 2f);

            tableau.transform.localScale = Vector3.Lerp(scaleDepassee, scaleFinale, mouvement);

            yield return null;
        }

        tableau.transform.localScale = scaleFinale;
    }

    public void MasquerPanneauCommande()
    {
        GM.PMM.DefinirAccesBoutonNegocier(true);
        StartCoroutine(MasquerPanneauCommande_Coroutine(panneau_commande));
    }

    public IEnumerator MasquerPanneauCommande_Coroutine(GameObject tableau)
    {
        Vector3 scaleDepart = tableau.transform.localScale;
        Vector3 scaleFinale = Vector3.zero;

        float temps = 0f;
        float duree = 0.15f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float t = temps / duree;
            float mouvement = t * t * t;

            tableau.transform.localScale = Vector3.Lerp(scaleDepart, scaleFinale, mouvement);

            yield return null;
        }

        tableau.transform.localScale = scaleFinale;
        tableau.SetActive(false);
    }

    public void PayerCommande() 
    {
        GM.SM.ModifierScore(GM.joueurActif, Ressource.Piece, -prixCommande);
        AjouterCarteCommandeeALaDefausse(carteCommandee);
        MasquerPanneauCommande();
        GM.PAM.ValiderFinAction();
    }

    public void AnnulerCommande()
    {
        MasquerPanneauCommande();
        Destroy(visuelCarteCommandee,0.2f);
    }

    public void AjouterCarteCommandeeALaDefausse(Carte carteCible)
    {
        GM.DM.AjouterCarteALaDefausse(GM.joueurActif, carteCible);
    }
}