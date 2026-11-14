using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static Elements;
using static UnityEngine.Rendering.DebugUI;

public class PanneauTourManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;

    [Space(10)]

    // PANNEAU TOUR
    [Header("<b><color=#FFDC99>PANNEAU TOUR</color></b>")]
    public GameObject panneau_Tour;
    TMP_Text txt_Nom_Panneau_Tour;
    Vector3  pos_Panneau_Tour;

    void Start()
    {
        panneau_Tour.SetActive(false);
        txt_Nom_Panneau_Tour = panneau_Tour.transform.Find("txt_NomDuJoueur").GetComponent<TMP_Text>();
        pos_Panneau_Tour = panneau_Tour.transform.position;
    }

    // ============================================================
    // AFFICHAGE PANNEAU DEBUT DE TOUR
    // ============================================================

    public void AfficherPanneauTour()
    {
        if (GM.joueurActif == Joueur.P1)
        {
            txt_Nom_Panneau_Tour.text = GM.nomJoueur_P1;
            //cadre_AQuiLeTour.GetComponent<CadreAQuiLeTour>().couleurJoueur_Cadre_AQuiLeTour.GetComponent<SpriteRenderer>().color = couleur_P1;
        }
        else if (GM.joueurActif == Joueur.P2)
        {
            txt_Nom_Panneau_Tour.text = GM.nomJoueur_P2;
            //cadre_AQuiLeTour.GetComponent<CadreAQuiLeTour>().couleurJoueur_Cadre_AQuiLeTour.GetComponent<SpriteRenderer>().color = couleur_P2;
        }

        StartCoroutine(AfficherPanneauTour(panneau_Tour));
    }

    public IEnumerator AfficherPanneauTour(GameObject panneauCible)
    {
        Vector3 positionFinale = pos_Panneau_Tour;
        Vector3 positionDepart = positionFinale + Vector3.up * 5f;
        Vector3 positionDepassee = positionFinale - Vector3.up * 0.25f;

        SpriteRenderer[] sprites =
            panneauCible.GetComponentsInChildren<SpriteRenderer>(true);

        panneauCible.SetActive(true);

        foreach (SpriteRenderer sprite in sprites)
        {
            Color c = sprite.color;
            c.a = 1f;
            sprite.color = c;
        }

        // Position de départ : AU-DESSUS
        panneauCible.transform.position = positionDepart;

        // ==========================================
        // ARRIVÉE DEPUIS LE HAUT
        // ==========================================

        float temps = 0f;
        float duree = 0.25f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float t = temps / duree;
            float mouvement = 1f - Mathf.Pow(1f - t, 3f);

            panneauCible.transform.position = Vector3.Lerp(
                positionDepart,
                positionDepassee,
                mouvement
            );

            yield return null;
        }

        // ==========================================
        // INERTIE : REMONTE LÉGÈREMENT
        // ==========================================

        temps = 0f;
        duree = 0.18f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float t = temps / duree;
            float mouvement = 1f - Mathf.Pow(1f - t, 2f);

            panneauCible.transform.position = Vector3.Lerp(
                positionDepassee,
                positionFinale,
                mouvement
            );

            yield return null;
        }

        // On s'assure qu'il est exactement à sa position finale
        panneauCible.transform.position = positionFinale;
    }

    // ============================================================
    // MASQUER PANNEAU DEBUT DE TOUR
    // ============================================================

    public void MasquerPanneauTour()
    {
        StartCoroutine(MasquerPanneauTour_Coroutine(panneau_Tour));
    }

    public IEnumerator MasquerPanneauTour_Coroutine(GameObject tableau)
    {
        Vector3 positionDepart = tableau.transform.position;
        Vector3 positionFinale = pos_Panneau_Tour + Vector3.up * 5f;

        SpriteRenderer[] sprites =
            tableau.GetComponentsInChildren<SpriteRenderer>(true);

        float temps = 0f;
        float duree = 0.25f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float t = temps / duree;

            float mouvement = t * t * t;

            tableau.transform.position = Vector3.Lerp(
                positionDepart,
                positionFinale,
                mouvement
            );

            foreach (SpriteRenderer sprite in sprites)
            {
                Color c = sprite.color;
                c.a = Mathf.Lerp(1f, 0f, t);
                sprite.color = c;
            }

            yield return null;
        }

        tableau.transform.position = positionFinale;

        tableau.SetActive(false);

        foreach (SpriteRenderer sprite in sprites)
        {
            Color c = sprite.color;
            c.a = 1f;
            sprite.color = c;
        }
    }
}
