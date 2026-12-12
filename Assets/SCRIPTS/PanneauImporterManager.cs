using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Elements;

public class PanneauImporterManager : MonoBehaviour
{
    // MANAGER
    [Header("<b><color=#FFDC99>MANAGER</color></b>")]
    public GameManager GM;
    [Space(10)]

    // PANNEAU
    [Header("<b><color=#FFDC99>PANNEAU</color></b>")]
    public GameObject panneauImporter;
    [Space(10)]

    // RESSOURCE IMPORTEE
    [Header("<b><color=#FFDC99>RESSOURCE IMPORTEE</color></b>")]
    public Ressource ressourceImportee;
    public int nb_RessourcesImportee;
    public TMP_Text txt_NbRessourcesImportee;
    public GameObject iconeRessourceImportee;

    [Space(10)]

    // PLACE LIBRE
    [Header("<b><color=#FFDC99>PLACE LIBRE</color></b>")]
    public int nb_PlacesLibres;
    public TMP_Text txt_NbPlacesLibres;


    void Start()
    {
        panneauImporter.SetActive(false);
    }

    // ============================================================
    // OUVERTURE PANNEAU
    // ============================================================
    public void Ouvrir_PanneauImporter(Ressource ressourceCible, int nbRessourceCible)
    {
        panneauImporter.transform.position = GM.PAM.zone_Action_Actif.transform.position;
        panneauImporter.SetActive(true);
        DefinirQuantiteDeRessourceImportee(ressourceCible, nbRessourceCible);
    }

    // ============================================================
    // FERMETURE PANNEAU
    // ============================================================

    public void Fermer_PanneauImporter()
    {
        panneauImporter.SetActive(false);
    }

    // ============================================================
    // QUANTITE DE RESSOURCES
    // ============================================================

    public void DefinirQuantiteDeRessourceImportee(Ressource ressourceCible,  int nb)
    {
        ressourceImportee = ressourceCible;
        nb_RessourcesImportee = nb;
        txt_NbRessourcesImportee.text = nb_RessourcesImportee.ToString();

        SpriteRenderer sr = iconeRessourceImportee.GetComponent<SpriteRenderer>();
        int scoreCible = 0;

        switch (ressourceCible)
        {
            case Ressource.Nourriture:
                sr.sprite = GM.icone_Ressource_Nourriture;
                scoreCible = GM.SM.ObtenirScore(GM.joueurActif).scoreNourriture;
                break;

            case Ressource.Bois:
                sr.sprite = GM.icone_Ressource_Bois;
                scoreCible = GM.SM.ObtenirScore(GM.joueurActif).scoreBois;
                break;

            case Ressource.Pierre:
                sr.sprite = GM.icone_Ressource_Pierre;
                scoreCible = GM.SM.ObtenirScore(GM.joueurActif).scorePierre;
                break;

            case Ressource.Charbon:
                sr.sprite = GM.icone_Ressource_Charbon;
                scoreCible = GM.SM.ObtenirScore(GM.joueurActif).scoreCharbon;
                break;

            case Ressource.Metal:
                sr.sprite = GM.icone_Ressource_Metal;
                scoreCible = GM.SM.ObtenirScore(GM.joueurActif).scoreMetal;
                break;
        }

        DefinirNombreDePlacesLibresEnEntrepot(scoreCible);
    }

    // ============================================================
    // NOMBRE DE PLACES LIBRES EN ENTREPOT
    // ============================================================

    public void DefinirNombreDePlacesLibresEnEntrepot(int scoreCible)
    {
        nb_PlacesLibres = GM.SM.CapaciteStockageDesEntrepots(GM.joueurActif) - scoreCible;
        txt_NbPlacesLibres.text = nb_PlacesLibres.ToString();
    }

    // ============================================================
    // BOUTONS
    // ============================================================

    public void ValiderImportation()
    {
        StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, ressourceImportee, nb_RessourcesImportee));
        GM.PAM.ValiderFinAction();
    }

    public void AnnulerImportation()
    {
        GM.MM.DeselectionnerCarte(GM.MM.carteSelectionnee);
    }
}
