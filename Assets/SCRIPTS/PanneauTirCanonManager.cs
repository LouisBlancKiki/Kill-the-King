using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Elements;

public class PanneauTirCanonManager : MonoBehaviour
{
    public GameManager GM;
    public GameObject panneauTirCanon;
    public Barillet barillet;
    public Case caseCanon;
    public Sprite sprite_Canon;
    public Sprite sprite_Canon_Enraye;

    [Space(10)]

    public GameObject bouton_Feu;
    public GameObject bouton_CesserLeFeu;

    [Space(10)]

    public GameObject boulet;
    public AnimationCurve vitesseBoulet;

    [Space(10)]

    public GameObject ligne_CibleCanon;
    public float alphaDeBaseLigneCanon;
    public GameObject cibleCanon;
    public bool cibleIdentifiee;
    public Case caseViseeCanon;
    public bool cibleVerrouilliee;

    [Space(10)]

    
    public int degatDuTir;

    [Space(10)]

    public Vector3 decalageBordCase;

    [Space(10)]

    public ParticleSystem PS_ImpactBoulet_Fumee;

    void Start()
    {
        panneauTirCanon.SetActive(false);
        ligne_CibleCanon.SetActive(false);
        cibleCanon.SetActive(false);
        
        cibleVerrouilliee = false;
        bouton_CesserLeFeu.SetActive(false);
    }

    // ============================================================
    // OUVERTURE PANNEAU TIR CANON
    // ============================================================

    public void Ouvrir_PanneauTirCanon(Case caseCanonCible)
    {
        Debug.Log($"<b><color=#FFFF00> --> Ouverture du panneau de tir du canon </color></b> ");

        GM.PAM.MasquerInfoAction();

        caseCanon = caseCanonCible;
        
        panneauTirCanon.transform.position = GM.PAM.info_Action_Actif.transform.position;
        panneauTirCanon.SetActive(true);
        
        Case caseCible = Determiner_CaseCibleCanon(caseCanon);

        if (caseCible != null)
        {
            Afficher_CiblageCanon(caseCible);
        }

        barillet.InitialisationDuBarilllet();

        VerifierAccessibiliteBoutonFeu();
        VerifierAccessibiliteBoutonCesserLeFeu();

        if (cibleIdentifiee)
        {
            Debug.Log($"<b><color=#ACFF80> --> Le canon cible : {caseCible.case_TypeTuile} (ligne : {caseCible.grille_X + 1} / colonne : {caseCible.grille_Y + 1} ) </color></b>");
        }
        else
        {
            Debug.Log("<b><color=#ACFF80> -X- pas de cible identifiée !! </color></b> ");
        }
    }

    // ============================================================
    // ACCESSIBILITE DES BOUONS FEU ET CESSEZ LE FEU
    // ============================================================

    public void VerifierAccessibiliteBoutonFeu()
    {
        bouton_Feu.GetComponent<BoxCollider2D>().enabled = cibleIdentifiee;

        if (cibleIdentifiee)
        {
            bouton_Feu.GetComponent<SpriteRenderer>().color = GM.BM.couleur_Bout_Accessible;
        }
        else
        {
            bouton_Feu.GetComponent<SpriteRenderer>().color = GM.BM.couleur_Bout_Inaccessible;
        }
    }

    public void VerifierAccessibiliteBoutonCesserLeFeu()
    {
        if (cibleVerrouilliee)
        {
            bouton_CesserLeFeu.SetActive(true);
        }
        else
        {
            bouton_CesserLeFeu.SetActive(false);
        }
    }

    // ============================================================
    // MASQUAGE DU PANNEAU TIR CANON ET DU CIBLAGE
    // ============================================================

    public void Masquer_PanneauTirCanon()
    {
        if (panneauTirCanon.activeSelf)
        {
            Debug.Log($"<b><color=#FFFF00> --> Masquage du panneau de tir du canon </color></b> ");
            panneauTirCanon.SetActive(false);
        }

        Masquer_CiblageCanon();
    }

    public void Masquer_CiblageCanon()
    {
        if ( cibleVerrouilliee)
        {
            Debug.Log("<b><color=#ACFF80> --> cible verrouillée : false </color></b>");
            cibleVerrouilliee = false;
        }
        
        if (ligne_CibleCanon.activeSelf)
        {
            Debug.Log("<b><color=#ACFF80> --> Masquage de la ligne de ciblage du canon </color></b>");
            ligne_CibleCanon.SetActive(false);
        }

        if (ligne_CibleCanon.activeSelf)
        {
            Debug.Log("<b><color=#ACFF80> --> Masquage de la cible du canon </color></b>");
            cibleCanon.SetActive(false);
        }
            
    }

    public Case Determiner_CaseCibleCanon(Case caseCanonCible)
    {
        cibleIdentifiee = false;
        int direction = 0;

        if (GM.joueurActif == Joueur.P1)
            direction = 1;
        if (GM.joueurActif == Joueur.P2)
            direction = -1;

        int x = caseCanonCible.grille_X + direction;

        Case caseTest;
        Tuile_Data caseTestData;

        while (x >= 0 && x < GM.PM.nbColonnes)
        {
            caseTest = GM.PM.GetCase_GrillePlateau(x, caseCanonCible.grille_Y);
            caseTestData = GM.PM.GetTuileData(caseTest.case_TypeTuile);

            if (caseTestData.estBombardable && caseTest.case_Proprietaire != caseCanonCible.case_Proprietaire)
            {
                cibleIdentifiee = true;
                caseViseeCanon = caseTest;
                return caseTest;
            }

            x += direction;
        }

        if (direction == 1)
        {
            caseTest = GM.PM.GetCase_GrillePlateau(GM.PM.nbColonnes - 1, caseCanonCible.grille_Y);
            return caseTest;
        }
        else
        {
            caseTest = GM.PM.GetCase_GrillePlateau(0, caseCanonCible.grille_Y);
            return caseTest;
        }
    }

    // ============================================================
    // AFFICHAGE DU CIBLAGE
    // ============================================================

    public void Afficher_CiblageCanon(Case caseCible)
    {
        StopAllCoroutines();
        ligne_CibleCanon.SetActive(false);
        cibleCanon.SetActive(false);
        StartCoroutine(AnimLigneCanon_Coroutine(caseCible));
    }

    public IEnumerator AnimLigneCanon_Coroutine(Case caseCible)
    {
        ligne_CibleCanon.SetActive(true);

        Vector3 start = caseCanon.transform.position;
        Vector3 end = caseCible.transform.position;


        // direction brute
        Vector3 direction = end - start;

        // distance SIGNÉE sur X (important pour le sens)
        float distanceSigned = end.x - start.x;

        // distance absolue pour l’animation (toujours positive)
        float distance = Mathf.Abs(distanceSigned) - (decalageBordCase.x * 2);

        // direction du tir (1 = droite, -1 = gauche)
        float sign = Mathf.Sign(distanceSigned);

        start += decalageBordCase * sign;

        // On fixe la base au canon
        ligne_CibleCanon.transform.position = start;

        // reset scale
        Vector3 scale = ligne_CibleCanon.transform.localScale;
        scale.x = 0f;
        ligne_CibleCanon.transform.localScale = scale;

        if (cibleIdentifiee)
        {
            ligne_CibleCanon.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, alphaDeBaseLigneCanon);
            //bouton_Feu.GetComponent<Bouton_Feu>().DefinirAccessibilitéDuBouton(true);
        }
        else
        {
            ligne_CibleCanon.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0f, alphaDeBaseLigneCanon);
            distance += 1;
            //bouton_Feu.GetComponent<Bouton_Feu>().DefinirAccessibilitéDuBouton(false);
        }


        float t = 0f;
        float duree = 0.2f;

        while (t < duree)
        {
            t += Time.deltaTime;
            float lerp = t / duree;

            // longueur progressive (toujours positive)
            float currentLength = Mathf.Lerp(0f, distance * sign, lerp);

            Vector3 s = ligne_CibleCanon.transform.localScale;
            s.x = currentLength;
            ligne_CibleCanon.transform.localScale = s;

            // IMPORTANT :
            // on décale la ligne dans le bon sens pour qu’elle parte du canon vers la cible
            ligne_CibleCanon.transform.position = start;

            yield return null;
        }

        // final
        Vector3 finalScale = ligne_CibleCanon.transform.localScale;
        finalScale.x = distance * sign;
        ligne_CibleCanon.transform.localScale = finalScale;

        if (cibleIdentifiee)
        {
            StartCoroutine(AnimCiblage_Coroutine(caseCanon));
        }
        else
        {
            StartCoroutine(FadeOutLigneCibleCanon());
        }

    }

    private IEnumerator FadeOutLigneCibleCanon()
    {
        SpriteRenderer sr = ligne_CibleCanon.transform.GetChild(0).GetComponent<SpriteRenderer>();

        float duration = 2.5f;
        float t = 0f;

        Color c = sr.color;

        while (t < duration)
        {
            t += Time.deltaTime;
            float k = t / duration;

            c.a = Mathf.Lerp(alphaDeBaseLigneCanon, 0f, k);
            sr.color = c;

            yield return null;
        }

        ligne_CibleCanon.SetActive(false);
    }

    private IEnumerator AnimCiblage_Coroutine(Case caseCanon)
    {
        //cibleCanon.SetActive(true);

        Vector3 positionCaseCible = Determiner_CaseCibleCanon(caseCanon).transform.position;
        cibleCanon.SetActive(true);
        cibleCanon.transform.position = positionCaseCible;

        float dureePop = 0.05f;
        float dureeShrink = 0.5f;

        Vector3 scaleStart = Vector3.one * 0.7f;
        Vector3 scalePop = Vector3.one;        // pop à taille normale
        Vector3 scaleFinal = Vector3.one * 0.5f;

        cibleCanon.transform.localScale = scaleStart;

        // -------------------------
        // 1. POP (0.8 -> 1)
        // -------------------------
        float t = 0f;

        while (t < dureePop)
        {
            t += Time.deltaTime;
            float lerp = t / dureePop;

            cibleCanon.transform.localScale = Vector3.Lerp(scaleStart, scalePop, lerp);


            yield return null;
        }

        cibleCanon.transform.localScale = scalePop;

        // -------------------------
        // 2. SHRINK + ROTATION
        // -------------------------
        t = 0f;
        float vitesseRotation = 180f / dureeShrink; // 1 tours sur durée

        while (t < dureeShrink)
        {
            t += Time.deltaTime;
            float lerp = t / dureeShrink;

            cibleCanon.transform.localScale = Vector3.Lerp(scalePop, scaleFinal * 0.9f, lerp);
            cibleCanon.transform.Rotate(0, 0, vitesseRotation * Time.deltaTime);

            yield return null;
        }

        cibleCanon.transform.localScale = scaleFinal;
        cibleCanon.transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    
    // ============================================================
    // VERROUILAGE CIBLE
    // ============================================================

    public void VerrouillageCible()
    {
        Debug.Log("<b><color=#ACFF80> --> cible verrouillée : true </color></b>");

        cibleVerrouilliee = true;
       
        bouton_CesserLeFeu.SetActive(true);

        Case caseSelectioneeCible = GM.PM.caseSelectionnee;

        GM.PM.RendreToutesLesCases_NonSelectionables();
        caseSelectioneeCible.DefinirSelectionable(true);
        GM.PM.caseSelectionnee = caseSelectioneeCible;

        GM.PAM.DetruireTousLesBoutonsAction();
    }

    // ============================================================
    // TIR DU CANON
    // ============================================================

    public void DemanderLeTirDuCanon()
    {
        bouton_Feu.GetComponent<BoxCollider2D>().enabled = false;
        barillet.LancementDuBarillet();
    }

    public void TirerBoulet()
    {
        Vector3 depart = GM.PM.caseSelectionnee.transform.position + decalageBordCase;
        Vector3 arrivee = caseViseeCanon.transform.position;

        GameObject b = Instantiate(boulet, depart, Quaternion.identity);

        StartCoroutine(TirerBoulet_Coroutine(b, depart, arrivee, degatDuTir));

        GM.PM.caseSelectionnee.niveau -= 1;
        GM.PM.caseSelectionnee.MiseAJourVisuelCase();
    }

    IEnumerator TirerBoulet_Coroutine(GameObject boulet, Vector3 depart, Vector3 arrivee, int degat)
    {
        Debug.Log("<b><color=#ACFF80> --> Le canon lance un boulet</color></b>");

        float dureeVol = 0.3f;
        float hauteurArc = 0.2f;
        float tailleMax = 1.3f;

        Vector3 tailleInitiale = boulet.transform.localScale;

        float t = 0f;

        while (t < dureeVol)
        {
            t += Time.deltaTime;

            float normalizedTime = Mathf.Clamp01(t / dureeVol);

            // courbe de vitesse 
            float p = vitesseBoulet.Evaluate(normalizedTime);

            // déplacement horizontal (ligne droite)
            Vector3 position = Vector3.Lerp(depart, arrivee, p);

            // vraie parabole (ARC propre)
            float arc = 4f * normalizedTime * (1f - normalizedTime);
            position.y += hauteurArc * arc;

            boulet.transform.position = position;

            // scale (plus gros au sommet)
            float scaleFactor = 1f + (tailleMax - 1f) * arc;
            boulet.transform.localScale = tailleInitiale * scaleFactor;

            yield return null;
        }

        // sécurité fin de trajectoire
        boulet.transform.position = arrivee;
        boulet.transform.localScale = tailleInitiale;

        Destroy(boulet);

        Instantiate(PS_ImpactBoulet_Fumee, arrivee, Quaternion.identity);

        bouton_Feu.GetComponent<BoxCollider2D>().enabled = true;

        caseViseeCanon.GetComponent<Case>().PerdrePointDeVie(degat);

        if (caseViseeCanon.GetComponent<Case>().case_vie <= 0)
        {
            GM.PM.ExplosionCase(caseViseeCanon.case_Proprietaire, caseViseeCanon);
            yield return StartCoroutine(caseViseeCanon.FaireDisparaitreTuile());

            Ouvrir_PanneauTirCanon(caseCanon);
        }
    }

    // ============================================================
    // ENRAYEMENT DU CANON
    // ============================================================

    public void EnrayementDuCanon()
    {
        Debug.Log("<b><color=#FFFF00> !!! Le canon est enrayé </color></b>");
        caseCanon.GetComponent<Canon>().Enrayer();
        caseCanon.transform.Find("tuile").GetComponent<SpriteRenderer>().sprite = sprite_Canon_Enraye;
        CesserLeFeu();
    }

    // ============================================================
    // REPARER CANON
    // ============================================================

    public void ReparerCanon(Case caseCible)
    {
        Debug.Log($"<b><color=#FFFF00> --> Réparation du canon sur la case ( X: {caseCible.grille_X} / Y: {caseCible.grille_Y} ) </color></b>");
        caseCanon.GetComponent<Canon>().Reparer();
        caseCanon.transform.Find("tuile").GetComponent<SpriteRenderer>().sprite = sprite_Canon;
    }

    // ============================================================
    // CESSER LE FEU
    // ============================================================

    public void CesserLeFeu()
    {
        Debug.Log("<b><color=#FFFF00> --> Cesser le feu </color></b>");

        //Masquer_CiblageCanon();
        GM.PAM.ValiderFinAction();
    }

}
