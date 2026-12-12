using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Elements;

public class PanneauJugementManager : MonoBehaviour
{
    // MANAGER
    [Header("<b><color=#FFDC99>MANAGER</color></b>")]
    public GameManager GM;

    [Space(10)]

    // PANNEAU
    [Header("<b><color=#FFDC99>PANNEAU</color></b>")]
    public GameObject panneauJugement;
    public GameObject fond_CarteAJuger;
    public Vector3 panneauJugement_cartePosition;
    public TMP_Text txt_EnteteJugement;

    void Start()
    {
        panneauJugement.SetActive(false);
        panneauJugement_cartePosition = fond_CarteAJuger.transform.position;
    }

    // ============================================================
    // OUVERTURE PANNEAU
    // ============================================================
    public void OuverturePanneauJugement()
    {
        StartCoroutine(OuverturePanneauJugement_Coroutine());
    }

    public IEnumerator OuverturePanneauJugement_Coroutine()
    {
        StartCoroutine(AfficherPanneauJugement_Coroutine());

        yield return null;
    }
    // ============================================================
    // FERMETURE PANNEAU
    // ============================================================
    public void FermeturePanneauJugement()
    {
        StartCoroutine(FermeturePanneauJugement_Coroutine());
    }

    public IEnumerator FermeturePanneauJugement_Coroutine()
    {
        if (GM.MM.carteAJuger != null)
        {
            yield return StartCoroutine(GM.MM.DecentrerCarteAJuger_Coroutine());
        }

        StartCoroutine(MasquerPanneauJugement_Coroutine());
    }
    // ============================================================
    // AFFICHAGE PANNEAU
    // ============================================================
    
    public IEnumerator AfficherPanneauJugement_Coroutine()
    {
        panneauJugement.SetActive(true);

        Transform panneauTransform = panneauJugement.transform;
        Vector3 positionFinale = panneauTransform.localPosition;
        Vector3 positionDepart = positionFinale + Vector3.up * 5f;

        panneauTransform.localPosition = positionDepart;

        float dureeChute = 0.35f;
        float temps = 0f;

        while (temps < dureeChute)
        {
            temps += Time.deltaTime;
            float progression = temps / dureeChute;

            panneauTransform.localPosition = Vector3.Lerp(positionDepart, positionFinale, progression * progression * progression);
            yield return null;
        }

        // Impact : dépassement brutal
        Vector3 positionImpact = positionFinale + Vector3.down * 0.3f;
        float dureeRebond = 0.07f;
        temps = 0f;

        while (temps < dureeRebond)
        {
            temps += Time.deltaTime;
            panneauTransform.localPosition = Vector3.Lerp(positionFinale, positionImpact, temps / dureeRebond);
            yield return null;
        }

        // Rebond sec vers la position finale
        temps = 0f;

        while (temps < 0.1f)
        {
            temps += Time.deltaTime;
            panneauTransform.localPosition = Vector3.Lerp(positionImpact, positionFinale, temps / 0.1f);
            yield return null;
        }

        panneauTransform.localPosition = positionFinale;
    }

    // ============================================================
    // MASQUAGE PANNEAU
    // ============================================================
    
    private IEnumerator MasquerPanneauJugement_Coroutine()
    {
        Transform panneauTransform = panneauJugement.transform;
        Vector3 positionDepart = panneauTransform.localPosition;
        Vector3 positionFinale = positionDepart + Vector3.up * 2f;

        float duree = 0.2f;
        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            float progression = temps / duree;

            panneauTransform.localPosition = Vector3.Lerp(positionDepart, positionFinale, progression * progression);
            yield return null;
        }

        panneauTransform.localPosition = positionDepart;
        panneauJugement.SetActive(false);
    }

    // ============================================================
    // VALIDATION JUGEMENT
    // ============================================================
    public void ValiderJugement()
    {
        GM.PAM.DemanderActionSurLaCase(GM.PAM.actionSelectionee);
    }

    // ============================================================
    // ANNULATION JUGEMENT
    // ============================================================

    public void AnnulerJugement()
    {
        Debug.Log($"<b><color=#80D8FF> --> Annulation du jugement </color></b>");
        StartCoroutine(AnnulerJugement_Coroutine());
    }

    public IEnumerator AnnulerJugement_Coroutine()
    {
        if (panneauJugement.activeSelf)
        {
            yield return StartCoroutine(FermeturePanneauJugement_Coroutine());
        }

        GM.MM.MasquerTousLesSceauxDeJugement();

        yield return null;
    }
}
