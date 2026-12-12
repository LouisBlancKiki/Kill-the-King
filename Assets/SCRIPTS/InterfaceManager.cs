using UnityEngine;
using TMPro;
using static Elements;
using System.Collections;

public class InterfaceManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS </color></b>")]
    public GameManager GM;

    [Space(10)]

    // INTERFACE GENERALE
    [Header("<b><color=#FFDC99>INTERFACE GENERALE </color></b>")]
    public TMP_Text txt_NbTourDeJeu;
    public int nbTourDeJeu;
    public GameObject environnement_Joueur;
    

    [Space(10)]

    // INTERFACE P1
    [Header("<b><color=#FFDC99>INTERFACE P1 </color></b>")]
    public GameObject imageProfil_P1;
    public TMP_Text txt_NomProfil_P1;

    public GameObject barreDeVie_P1;
    public float tailleBarreDeVieInitial_P1;

    [Space(10)]

    // INTERFACE P2
    [Header("<b><color=#FFDC99>INTERFACE P2 </color></b>")]
    public GameObject imageProfil_P2;
    public TMP_Text txt_NomProfil_P2;

    public GameObject barreDeVie_P2;
    public float tailleBarreDeVieInitial_P2;


    void Start()
    {
        tailleBarreDeVieInitial_P1 = barreDeVie_P1.transform.localScale.x;
        tailleBarreDeVieInitial_P2 = barreDeVie_P2.transform.localScale.x;

        nbTourDeJeu = 0;
        Afficher_nbTourDeJeu();
    }
    // ============================================================
    // PROFILES DES JOUEURS
    // ============================================================
    public void Afficher_ProfilDesJoueurs()
    {
        imageProfil_P1.GetComponent<SpriteRenderer>().sprite = GM.imageJoueur_P1;
        txt_NomProfil_P1.text = GM.nomJoueur_P1;

        imageProfil_P2.GetComponent<SpriteRenderer>().sprite = GM.imageJoueur_P2;
        txt_NomProfil_P2.text = GM.nomJoueur_P2;
    }

    // ============================================================
    // ENVIRONEMENT DES JOUEURS
    // ============================================================

    public void AfficherEnvironnementJoueur(Joueur joueurCible)
    {
        if (joueurCible == Joueur.P1)
        {
            environnement_Joueur.SetActive(true);
            environnement_Joueur.GetComponent<SpriteRenderer>().color = GM.couleur_P1;
        }
        else if (joueurCible == Joueur.P2)
        {
            environnement_Joueur.SetActive(true);
            environnement_Joueur.GetComponent<SpriteRenderer>().color = GM.couleur_P2;
        }
        else if (joueurCible == Joueur.Game)
        {
            environnement_Joueur.SetActive(false);
        }
    }

    // ============================================================
    // NOMBRE DE TOUR DE JEU
    // ============================================================

    public void Afficher_nbTourDeJeu()
    {
        txt_NbTourDeJeu.text = nbTourDeJeu.ToString();
    }

    // ============================================================
    // BARRE DE VIE DES JOUEURS
    // ============================================================

    public IEnumerator MiseAJourBarreDeVie_Coroutine(Joueur joueurCible)
    {
        GameObject barreDeVieCible = null;
        float tailleBarreDeVieInitialCible = 0;

        if(joueurCible == Joueur.P1)
        {
            barreDeVieCible = barreDeVie_P1;
            tailleBarreDeVieInitialCible = tailleBarreDeVieInitial_P1;
        }
        else if (joueurCible == Joueur.P2)
        {
            barreDeVieCible = barreDeVie_P2;
            tailleBarreDeVieInitialCible = tailleBarreDeVieInitial_P2;
        }
        else
        {
            yield return null;
        }
            
        int chateauPVMax = GM.PM.GetTuileData(TypeTuile.Chateau).pointDeVieMax;

        Case caseChateau = GM.RM.ObtenirRegistreCases(joueurCible).Find(c => c.case_TypeTuile == TypeTuile.Chateau);

        int chateauPVActuel = caseChateau.case_vie;

        float VieJoueur = (float)chateauPVActuel / chateauPVMax;

        yield return StartCoroutine (ModifierTailleBarreDeVie_Coroutine (barreDeVieCible, tailleBarreDeVieInitialCible, VieJoueur));

    }

    public IEnumerator ModifierTailleBarreDeVie_Coroutine( GameObject barreDeVieCible,float tailleBarreDeVieInitialCible,float vieJoueurCible)
    {
        float duree = 1.2f;
        float temps = 0f;

        Vector3 echelleInitiale = barreDeVieCible.transform.localScale;
        Vector3 echelleFinale = echelleInitiale;
        echelleFinale.x = tailleBarreDeVieInitialCible * vieJoueurCible;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / duree);

            Vector3 nouvelleEchelle = echelleInitiale;
            nouvelleEchelle.x = Mathf.Lerp(echelleInitiale.x, echelleFinale.x, progression);

            barreDeVieCible.transform.localScale = nouvelleEchelle;

            yield return null;
        }

        barreDeVieCible.transform.localScale = echelleFinale;
    }
}
