using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using TMPro;
using UnityEngine;
using static Elements;

public class PanneauMarcheManager : MonoBehaviour
{
    public GameManager GM;

    public Sprite sprite_BoutonRessource_Nourriture;
    public Sprite sprite_BoutonRessource_Bois;
    public Sprite sprite_BoutonRessource_Pierre;
    public Sprite sprite_BoutonRessource_Charbon;
    public Sprite sprite_BoutonRessource_Metal;

    public List<GameObject> liste_BoutonRessource;

    public Vector3 boutonRessource_positionSelect;
    public float boutonRessource_tailleSelect;

    public int valeur_Nourriture;
    public int valeur_Bois;
    public int valeur_Pierre;
    public int valeur_Charbon;
    public int valeur_Metal;

    public Ressource ressourceSelectionee;

    public GameObject icone_Cadre_RessourceSelectionee;
    public GameObject fond_Cadre_RessourceSelectionee;

    public int nb_ressourceSelectionee;
    public TMP_Text txt_Nb_ressourceSelectionee;

    public GameObject bouton_Negocier;
    public int prixTotalNegocie;
    public TMP_Text txt_prixTotalNegocie;



    public void DefinirRessourceSelectionnee(Ressource ressourceCible)
    {
        ressourceSelectionee = ressourceCible;
        DeselectionnerTousLesBoutonRessource();
        GameObject boutonCible = liste_BoutonRessource.Find(go => go.GetComponent<Bouton_Marche_Ressource>().ressource == ressourceCible);
        boutonCible.GetComponent<Bouton_Marche_Ressource>().SelectionnerBouton();

        DefinirIconeRessourceSelectionee(ressourceCible);
        nb_ressourceSelectionee = 1;
        txt_Nb_ressourceSelectionee.text = nb_ressourceSelectionee.ToString();
        DefinirPrixTotalNegocie();
    }

    public void DeselectionnerTousLesBoutonRessource()
    {
        foreach (GameObject boutonCible in liste_BoutonRessource)
        {
            boutonCible.GetComponent<Bouton_Marche_Ressource>().DeselectionnerBouton();
        }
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

        if (prixTotalNegocie <= GM.SM.ObtenirScore(GM.joueurActif).scorePiece && !GM.PCM.panneau_commande.activeSelf)
        {
            accesBoutonNegocier = true;
        }
        else
        {
            accesBoutonNegocier = false;
        }
        Debug.Log("acces : " + accesBoutonNegocier);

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

    public void DemanderAffichagePanneauCommande()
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

        GM.PCM.AfficherPanneauCommande("Importer", prixTotalNegocie, nomCarteCible, nb_ressourceSelectionee);
    }
}
