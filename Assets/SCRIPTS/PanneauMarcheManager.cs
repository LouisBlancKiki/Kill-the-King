using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using TMPro;
using UnityEngine;
using static Elements;

public class PanneauMarcheManager : MonoBehaviour
{
    // MANAGER
    [Header("<b><color=#FFDC99>MANAGER</color></b>")]
    public GameManager GM;

    [Space(10)]

    // PANNEAU
    [Header("<b><color=#FFDC99>PANNEAU</color></b>")]
    public GameObject panneauMarche;

    [Space(10)]

    // SPRITES
    [Header("<b><color=#FFDC99>SPRITES</color></b>")]
    public Sprite sprite_BoutonRessource_Nourriture;
    public Sprite sprite_BoutonRessource_Bois;
    public Sprite sprite_BoutonRessource_Pierre;
    public Sprite sprite_BoutonRessource_Charbon;
    public Sprite sprite_BoutonRessource_Metal;

    [Space(10)]

    // BOUTONS RESSOURCE
    [Header("<b><color=#FFDC99>BOUTONS RESSOURCE</color></b>")]
    public List<GameObject> liste_BoutonRessource;
    public Vector3 boutonRessource_positionSelect;
    public float boutonRessource_tailleSelect;

    [Space(10)]

    // VALEURS RESSOURCES
    [Header("<b><color=#FFDC99>VALEURS RESSOURCES</color></b>")]
    public int valeur_Nourriture;
    public int valeur_Bois;
    public int valeur_Pierre;
    public int valeur_Charbon;
    public int valeur_Metal;

    [Space(10)]

    // CADRE RESSOURCES
    [Header("<b><color=#FFDC99>CADRE RESSOURCES</color></b>")]
    public GameObject icone_Cadre_RessourceSelectionee;
    public GameObject fond_Cadre_RessourceSelectionee;

    [Space(10)]

    // RESSOURCES SELECTIONNEE
    [Header("<b><color=#FFDC99>RESSOURCES SELECTIONNEE</color></b>")]
    public Ressource ressourceSelectionee;
    public int nb_ressourceSelectionee;
    public TMP_Text txt_Nb_ressourceSelectionee;

    [Space(10)]

    // BOUTON
    [Header("<b><color=#FFDC99>BOUTON</color></b>")]
    public GameObject bouton_Negocier;

    [Space(10)]

    // PRIX
    [Header("<b><color=#FFDC99>PRIX</color></b>")]
    public int prixTotalNegocie;
    public TMP_Text txt_prixTotalNegocie;

    [Space(10)]

    // ANIMATION
    [Header("<b><color=#FFDC99>ANIMATION</color></b>")]
    float dureeDescente = 0.35f;
    float dureeRemontee = 0.12f;
    float decalageHauteur = 0.8f;
    float amplitudeRebond = 0.15f;
    float tempsIntervale = 0.1f;


    void Start()
    {
        panneauMarche.SetActive(false);
        
        foreach (GameObject bouton in liste_BoutonRessource)
        {
            Bouton_Marche_Ressource BMR = bouton.GetComponent<Bouton_Marche_Ressource>();
            BMR.positionDefaut = bouton.transform.localPosition;
            BMR.tailleDefaut = bouton.transform.localScale;
        }
    }

    // ============================================================
    // OUVERTURE PANNEAU
    // ============================================================

    public void Ouvrir_PanneauMarche()
    {
        DefinirRessourceSelectionnee(Ressource.Nourriture);

        panneauMarche.transform.position = GM.PAM.zone_Action_Actif.transform.position;

        foreach (GameObject bouton in liste_BoutonRessource)
        {
            Bouton_Marche_Ressource BMR = bouton.GetComponent<Bouton_Marche_Ressource>();

            BMR.positionSelect = BMR.positionDefaut + boutonRessource_positionSelect;
            BMR.tailleSelect = BMR.tailleDefaut * boutonRessource_tailleSelect;

            bouton.transform.localPosition = BMR.positionDefaut + Vector3.up * decalageHauteur;
        }

        panneauMarche.SetActive(true);

        StartCoroutine(Animer_Ouverture_PanneauMarche_Coroutine());
    }

    public IEnumerator Animer_Ouverture_PanneauMarche_Coroutine()
    {
        foreach (GameObject bouton in liste_BoutonRessource)
        {
            StartCoroutine(AnimerBouton_Coroutine(bouton, dureeDescente, dureeRemontee, decalageHauteur, amplitudeRebond));
            yield return new WaitForSeconds(tempsIntervale);
        }
    }

    private IEnumerator AnimerBouton_Coroutine(GameObject bouton, float dureeDescente, float dureeRemontee, float decalageHauteur, float amplitudeRebond)
    {
        Vector3 positionOriginale = bouton.transform.localPosition + Vector3.down * decalageHauteur;
        Vector3 positionDepart = bouton.transform.localPosition;
        Vector3 positionDepassee = positionOriginale + Vector3.down * amplitudeRebond;

        // PHASE 1 : DESCENTE DE PLUS EN PLUS RAPIDE
        float temps = 0f;

        while (temps < dureeDescente)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeDescente);
            float acceleration = progression * progression;

            bouton.transform.localPosition = Vector3.Lerp(positionDepart, positionDepassee, acceleration);

            yield return null;
        }

        // PHASE 2 : REMONTÉE ÉLASTIQUE
        temps = 0f;

        while (temps < dureeRemontee)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeRemontee);
            float progressionElastique = 1f - Mathf.Pow(1f - progression, 3f);

            bouton.transform.localPosition = Vector3.Lerp(positionDepassee, positionOriginale, progressionElastique);

            yield return null;
        }

        bouton.transform.localPosition = positionOriginale;
    }

    // ============================================================
    // FERMETURE PANNEAU
    // ============================================================

    public void Fermer_PanneauMarche()
    {
        panneauMarche.SetActive(false);
        DeselectionnerTousLesBoutonsRessource();
    }

    // ============================================================
    // DESELECTION DE TOUS LES BOUTONS RESSOURCE
    // ============================================================

    public void DeselectionnerTousLesBoutonsRessource()
    {
        foreach (GameObject boutonCible in liste_BoutonRessource)
        {
            boutonCible.GetComponent<Bouton_Marche_Ressource>().DeselectionnerBouton();
        }
    }

    // ============================================================
    // DEFINIR RESSOURCE SELECTIONNEE
    // ============================================================

    public void DefinirRessourceSelectionnee(Ressource ressourceCible)
    {
        ressourceSelectionee = ressourceCible;
        DeselectionnerTousLesBoutonsRessource();
        GameObject boutonCible = liste_BoutonRessource.Find(go => go.GetComponent<Bouton_Marche_Ressource>().ressource == ressourceCible);
        boutonCible.GetComponent<Bouton_Marche_Ressource>().SelectionnerBouton();

        DefinirIconeRessourceSelectionee(ressourceCible);
        nb_ressourceSelectionee = 1;
        txt_Nb_ressourceSelectionee.text = nb_ressourceSelectionee.ToString();
        DefinirPrixTotalNegocie();
    }

    public void DefinirIconeRessourceSelectionee(Ressource ressourceCible)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        switch (ressourceCible)
        {
            case Ressource.Nourriture:
                icone_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().sprite = GM.icone_Ressource_Nourriture;
                fond_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().color = GM.couleur_Ressource_Nourriture;
                break;

            case Ressource.Bois:
                icone_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().sprite = GM.icone_Ressource_Bois;
                fond_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().color = GM.couleur_Ressource_Bois;
                break;

            case Ressource.Pierre:
                icone_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().sprite = GM.icone_Ressource_Pierre;
                fond_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().color = GM.couleur_Ressource_Pierre;
                break;

            case Ressource.Charbon:
                icone_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().sprite = GM.icone_Ressource_Charbon;
                fond_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().color = GM.couleur_Ressource_Charbon;
                break;

            case Ressource.Metal:
                icone_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().sprite = GM.icone_Ressource_Metal;
                fond_Cadre_RessourceSelectionee.GetComponent<SpriteRenderer>().color = GM.couleur_Ressource_Metal;
                break;
        }
    }

    public void DefinirNbRessourceSelectionee(int indice)
    {
        nb_ressourceSelectionee = Mathf.Clamp(nb_ressourceSelectionee + indice, 1, 25);
        txt_Nb_ressourceSelectionee.text = nb_ressourceSelectionee.ToString();
        DefinirPrixTotalNegocie();
    }

    // ============================================================
    // DEFINIR PRIX TOTAL
    // ============================================================

    public void DefinirPrixTotalNegocie()
    {
        int valeurResourceCible = 0;

        switch (ressourceSelectionee)
        {
            case Ressource.Nourriture:
                valeurResourceCible = valeur_Nourriture;
                break;

            case Ressource.Bois:
                valeurResourceCible = valeur_Bois;
                break;

            case Ressource.Pierre:
                valeurResourceCible = valeur_Pierre;
                break;

            case Ressource.Charbon:
                valeurResourceCible = valeur_Charbon;
                break;

            case Ressource.Metal:
                valeurResourceCible = valeur_Metal;
                break;
        }

        prixTotalNegocie = nb_ressourceSelectionee * valeurResourceCible;
        txt_prixTotalNegocie.text = prixTotalNegocie.ToString();
        
        

        bool accesBoutonNegocier;
        
        if (prixTotalNegocie <= GM.SM.ObtenirScore(GM.joueurActif).scorePiece /*&& !GM.PCM.panneau_Commande.activeSelf*/)
        {
            accesBoutonNegocier = true;
        }
        else
        {
            accesBoutonNegocier = false;
        }
        
        DefinirAccesBoutonNegocier(accesBoutonNegocier);
    }

    public void DefinirAccesBoutonNegocier(bool acces)
    {
        if (acces)
        {
            bouton_Negocier.GetComponent<BoxCollider2D>().enabled = true;
            bouton_Negocier.GetComponent<SpriteRenderer>().color = GM.BM.couleur_Bout_Accessible;
        }
        else
        {
            bouton_Negocier.GetComponent<BoxCollider2D>().enabled = false;
            bouton_Negocier.GetComponent<SpriteRenderer>().color = GM.BM.couleur_Bout_Inaccessible;
        }
    }

    // ============================================================
    // PANNEAU VALIDATION
    // ============================================================

    public void DemanderAffichagePanneauValidation()
    {
        NomCarte nomCarteCible = NomCarte.Colporteur_Nourriture;

        switch (ressourceSelectionee)
        {
            case Ressource.Nourriture:
                nomCarteCible = NomCarte.Colporteur_Nourriture;
                break;

            case Ressource.Bois:
                nomCarteCible = NomCarte.Colporteur_Bois;
                break;

            case Ressource.Pierre:
                nomCarteCible = NomCarte.Colporteur_Pierre;
                break;

            case Ressource.Charbon:
                nomCarteCible = NomCarte.Colporteur_Charbon;
                break;

            case Ressource.Metal:
                nomCarteCible = NomCarte.Colporteur_Metal;
                break;
        }

        GM.PVM.OuvertureDuPanneauValidation(nomCarteCible, nb_ressourceSelectionee);
    }
}
