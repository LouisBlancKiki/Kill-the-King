using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using static Elements;
using Unity.VisualScripting;
using System;

public class PanneauRecrutManager : MonoBehaviour
{
    // MANAGER
    [Header("<b><color=#FFDC99>MANAGER</color></b>")]
    public GameManager GM;

    [Space(10)]

    // PANNEAU
    [Header("<b><color=#FFDC99>PANNEAU</color></b>")]
    public GameObject panneauRecrut;

    [Space(10)]

    // DATABASE
    [Header("<b><color=#FFDC99>DATABASE</color></b>")]
    public Cartes_DataBase cartesDataBase;

    [Space(10)]

    // CARTE DATA
    [Header("<b><color=#FFDC99>CARTE DATA</color></b>")]
    public Carte_Data carteDataCible;

    [Space(10)]

    // UI
    [Header("<b><color=#FFDC99>UI</color></b>")]
    public GameObject boutonRecrutGO;
    public Transform menuParent;
    ScrollRect scrollRect;

    void Start()
    {
        panneauRecrut.SetActive(false);
    }

    // ============================================================
    // OUVERTURE PANNEAU
    // ============================================================

    public void Ouvrir_PanneauRecrut()
    {
        panneauRecrut.transform.position = GM.PAM.zone_Action_Actif.transform.position;
        panneauRecrut.SetActive(true);
        InitialiserMenuRecrutPerso();
    }

    // ============================================================
    // FERMETURE PANNEAU
    // ============================================================

    public void Fermer_PanneauRecrut()
    {
        panneauRecrut.SetActive(false);

        if (GM.PVM.panneau_Ouvert)
        {
            GM.PVM.FermetureDuPanneauValidation();
        }
    }

    // ============================================================
    // MENU
    // ============================================================

    public void InitialiserMenuRecrutPerso()
    {
        ViderMenu();

        foreach (Carte_Data carteData in cartesDataBase.cartes_Liste)
        {
            if (carteData.recrutable)
            {
                GameObject nouveauBoutonRecrut = Instantiate(boutonRecrutGO, menuParent);
                
                Bouton_Recrut boutRecrut = nouveauBoutonRecrut.GetComponent<Bouton_Recrut>();
                boutRecrut.GM = GM;

                nouveauBoutonRecrut.GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (GM.interaction_Verrouillee) return;
                    Debug.Log("<b><color=#FF80FF> [ CLIC GAUCHE ] : " + nouveauBoutonRecrut.gameObject.name + "</color></b>");
                    DemanderOuverturePanneauValidation(boutRecrut.carteData);
                });
               
                boutRecrut.Initialiser(carteData);
                DeterminerAccessibiliteDuBoutonRecrut(nouveauBoutonRecrut, carteData);
            }
        }

        StartCoroutine(RemonterListeScroll_Coroutine());
    }

    void ViderMenu()
    {
        for (int i = menuParent.childCount - 1; i >= 0; i--)
        {
            Destroy(menuParent.GetChild(i).gameObject);
        }
    }

    private IEnumerator RemonterListeScroll_Coroutine()
    {
        yield return null;

        Canvas.ForceUpdateCanvases();

        scrollRect = panneauRecrut.transform.Find("Canvas/menu_Recrut").GetComponent<ScrollRect>();

        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
        Canvas.ForceUpdateCanvases();

        scrollRect.StopMovement();

        // Position de départ : milieu
        scrollRect.verticalNormalizedPosition = 0.85f;

        // PHASE 1 : Défilement rapide puis ralentissement
        float duree = 0.3f;
        float temps = 0f;
        float positionDepart = 0.85f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(temps / duree);

            // Ralentissement progressif
            float courbe = 1f - Mathf.Pow(1f - progression, 3f);

            scrollRect.verticalNormalizedPosition = Mathf.Lerp(positionDepart, 1.02f, courbe);

            yield return null;
        }

        // PHASE 2 : Petit rebond vers le bas
        float dureeRebond = 0.18f;
        temps = 0f;

        while (temps < dureeRebond)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(temps / dureeRebond);

            scrollRect.verticalNormalizedPosition = Mathf.Lerp(1.02f, 0.985f, progression);

            yield return null;
        }

        // PHASE 3 : Retour élastique vers le haut
        float dureeRetour = 0.18f;
        temps = 0f;

        while (temps < dureeRetour)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(temps / dureeRetour);
            float courbe = 1f - Mathf.Pow(1f - progression, 3f);

            scrollRect.verticalNormalizedPosition = Mathf.Lerp(0.985f, 1f, courbe);

            yield return null;
        }

        scrollRect.verticalNormalizedPosition = 1f;
    }

    // ============================================================
    // ACCESSIBILITE DES BOUTONS DU MENU
    // ============================================================

    public void DeterminerAccessibiliteDuBoutonRecrut(GameObject boutonCible, Carte_Data carteData)
    {
        carteDataCible = carteData;

        if (Mathf.Abs(carteDataCible.prixEnPiece) <= GM.SM.ObtenirScore(GM.joueurActif).scorePiece)
        {
            boutonCible.GetComponent<Image>().color = GM.BM.couleur_Bout_Accessible;
            boutonCible.GetComponent<Button>().interactable = true;
        }
        else
        {
            boutonCible.GetComponent<Image>().color = GM.BM.couleur_Bout_Inaccessible;
            boutonCible.GetComponent<Button>().interactable = false;
        }
    }

    // ============================================================
    // PANNEAU VALIDATION
    // ============================================================

    public void DemanderOuverturePanneauValidation(Carte_Data carteDataCible)
    {
        GM.PVM.OuvertureDuPanneauValidation(carteDataCible.nom,0);
    }

    
}
