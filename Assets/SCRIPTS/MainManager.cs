using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using static Elements;

public class MainManager : MonoBehaviour
{
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;

    [Space(10)]

    [Header("<b><color=#FFDC99>PRESENTATION DES CARTES</color></b>")]
    public float espacementDesCartes;
    public float hauteurCourbeMain;
    public float inclinaisonCarteMax;

    [Space(10)]

    [Header("<b><color=#FFDC99>CARTE SELECTIONNEE </color></b>")]
    
    private Carte _carteSelectionnee; // SURTOUT LAISSER EN " private, sinon Unity transform null en carte = bugg !! ( prise de tete de ouf !! )
    public Carte carteSelectionnee
    {
        get => _carteSelectionnee;
        set
        {
            /*
            Debug.Log(
                $"MODIFICATION carteSelectionnee : " +
                $"{(_carteSelectionnee == null ? "null" : "Carte")} -> " +
                $"{(value == null ? "null" : "Carte")}\n" +
                System.Environment.StackTrace
                 );
            */
                 _carteSelectionnee = value;
        }
    }

    [Space(10)]

    public float hauteurSelection;
    public float TailleCarteSelection;
    public float tempsAnimationSelection;

    [Space(10)]

    [Header("<b><color=#FFDC99>CARTE A JUGER</color></b>")]
    public int extraPioche;

    [Space(10)]

    [Header("<b><color=#FFDC99>CARTE A JUGER</color></b>")]

    public GameObject carteAJuger;
    public Carte carteAJuger_Data;
    public Vector3 positionInitiale_CarteAJuger;
    public Vector3 rotationInitiale_CarteAJuger;

    [Space(10)]

    [Header("<b><color=#FFDC99>COULEUR CARTE</color></b>")]

    public Color couleur_Carte_Accessible;
    public Color couleur_Carte_Inaccessible;

    [Space(10)]

    [Header("<b><color=#FFDC99>MESSAGES PREREQUIS CARTE</color></b>")]
    public GameObject picto_PrerequisCarte;

    public Sprite sprite_picto_PrerequisCarte_Ressource;
    public Sprite sprite_picto_PrerequisCarte_Tuile;
    public Sprite sprite_picto_PrerequisCarte_Piece;

    public float hauteurPicto_PrerequisCarte;
    public float dureePictoo_PrerequisCarte;
    public float distanceMonteePicto_PrerequisCarte;
    public float decalagePicto_PrerequisCarte;
    public float largeurEntrePictos_PrerequisCarte;
    public float delaiEntrePictos_PrerequisCarte;

    [Space(10)]

    [Header("<b><color=#FFDC99>PICO CARTE BONUS</color></b>")]

    public int compteurPictoCarteBonusEjecte;
    public Color couleur_pictoCarte_Nonpiochee;

    [Space(10)]

    [Header("<b><color=#FFDC99>PARTICULES SYSTEMES</color></b>")]
    public ParticleSystem PS_Carte_EclatDeNoblesse;

    private void Awake()
    {
        carteSelectionnee = null;
        carteAJuger = null;
        extraPioche = 0;
    }
    // ============================================================
    // DEBUT DE TOUR
    // ============================================================
    
    public IEnumerator DistributionDesCartesDebutDeTour_Coroutine()
    {
        yield return StartCoroutine(PiocherCartesDeDebutDeTour_Coroutine());
    }

    public IEnumerator PiocherCartesDeDebutDeTour_Coroutine()
    {
        int nbDeCartesPiocheesDeBase = 0;

        if (GM.devTest) 
        {
            nbDeCartesPiocheesDeBase = GM.nbCartePiocheesAuDebutDuTour_DevTest;
        }
        else
        {
            nbDeCartesPiocheesDeBase = GM.nbCartePiocheesAuDebutDuTour;
        }

        Debug.Log($"<b><color=#80D8FF> --> {GM.joueurActif} pioche {nbDeCartesPiocheesDeBase} carte(s) ! </color></b>");

        for (int i = 0; i < nbDeCartesPiocheesDeBase; i++)
        {
            yield return StartCoroutine(PiocherCarte_Coroutine());

            yield return new WaitForSeconds(GM.tempsEntreChaquePioche);
        }
        compteurPictoCarteBonusEjecte = 0;

        int nbCarteBonusAPiocher = CalculeNbPiocheBonus(nbDeCartesPiocheesDeBase);

        yield return StartCoroutine(PiocheBonus(nbCarteBonusAPiocher));
    }

    public int CalculeNbPiocheBonus(int nbDeCartesAPiocher)
    {
        int nbMaison = GM.RM.CompterCasesDansLeRegistre(GM.joueurActif, TypeTuile.Maison);

        Debug.Log($"<b><color=#80D8FF> --> {GM.joueurActif} dispose de {nbMaison} maison(s) </color></b>");
        
        int nbCartesBonus = nbMaison;

        if (nbDeCartesAPiocher + nbCartesBonus <= GM.limiteDeTirage)
        {
            nbCartesBonus = nbMaison;
        }
        else
        {
            nbCartesBonus = GM.limiteDeTirage - nbDeCartesAPiocher;
        }
        return nbCartesBonus;
    }

    public IEnumerator PiocheBonus(int nbCartesBonusAPiocher)
    {
        Debug.Log($"<b><color=#80D8FF> --> {GM.joueurActif} pioche {nbCartesBonusAPiocher} carte(s) supplémentaire  ! </color></b>");

        foreach (Case caseCible in GM.RM.ObtenirRegistreCases(GM.joueurActif))
        {
            if (caseCible.case_TypeTuile == TypeTuile.Maison)
            {
                compteurPictoCarteBonusEjecte++;
                
                yield return StartCoroutine(caseCible.EjecterPictoCarte(nbCartesBonusAPiocher));
                
                if (compteurPictoCarteBonusEjecte <= nbCartesBonusAPiocher)
                {
                    yield return StartCoroutine(PiocherCarte_Coroutine());
                }
            }   
        }
    }

    // ============================================================
    // PIOCHE D'UNE CARTE
    // ============================================================

    public IEnumerator PiocherCarte_Coroutine()
    {
        Carte cartePiochee;
        
        if (GM.DM.liste_Deck_Actif.Count == 0)
        {
            Debug.Log($"<b><color=#80D8FF> --> Recyclage de la défausse de {GM.joueurActif} !</color></b>");

            yield return StartCoroutine(GM.DM.DemnderRecyclageDefausse_Coroutine());

            if (GM.DM.liste_Deck_Actif.Count == 0)
            {
                Debug.LogWarning($"<b><color=#FFFF00>!!! Impossible de piocher : le deck et la défausse de {GM.joueurActif} sont vides !</color></b>");
                yield break;
            }
            yield return new WaitForSeconds(GM.tempsDePauseAprésRecyclageDefausse);
        }

        cartePiochee = GM.DM.liste_Deck_Actif[GM.DM.liste_Deck_Actif.Count - 1];
        GM.DM.liste_Deck_Actif.RemoveAt(GM.DM.liste_Deck_Actif.Count - 1);
        GM.DM.liste_Main_Actif.Add(cartePiochee);
        cartePiochee.gameObject.transform.SetParent(GM.DM.main_Actif.transform);

        cartePiochee.MiseAJourVisuelCarte(true, "PremierPlan", 100);
        
        Dictionary<Carte, Carte_Presentation> dico_presentationFinale = CalculerPositionsDesCartes(GM.DM.liste_Main_Actif);

        foreach (Carte carte in GM.DM.liste_Main_Actif)
        {
            Vector3 positionActuelle = carte.gameObject.transform.position;
            Carte_Presentation presentationFinale = dico_presentationFinale[carte];
            Vector3 positionFinale = presentationFinale.position;

            StartCoroutine(DeplacerCarteDansLaMain_Coroutine(carte, positionActuelle, positionFinale, presentationFinale.rotation));
        }

        yield return new WaitForSeconds(GM.tempsDeplacementDesCartes);
    }

    // ============================================================
    // EXTRA PIOCHE 
    // ============================================================
    public void VerifierSiExtraPioche()
    {
        if (extraPioche > 0)
        {
            StartCoroutine(DemanderExtraPioche());
        }
    }

    public IEnumerator DemanderExtraPioche()
    {
        for (int i = extraPioche; i > 0; i--)
        {
            if (GM.DM.liste_Main_Actif.Count < GM.limiteDeTirage)
            {
                yield return StartCoroutine(PiocherCarte_Coroutine());
            }
            else
            {
                break;
            }
        }
        extraPioche = 0;
    }

    // ============================================================
    // AFFICHAGE ECLAT DE NOBLESSE
    // ============================================================

    public IEnumerator AfficherEclatDeNoblesse()
    {
        ParticleSystem particules = Instantiate(PS_Carte_EclatDeNoblesse, carteSelectionnee.gameObject.transform.position, Quaternion.identity, carteSelectionnee.gameObject.transform);

        particules.Play();

        yield return new WaitForSeconds(particules.main.duration);


        //Instantiate(PS_Carte_EclatDeNoblesse,carteSelectionnee.gameObject.transform.position,Quaternion.identity,carteSelectionnee.gameObject.transform);
        //yield return null;
    }


    // ============================================================
    // CALCUL DES POSITIONS
    // ============================================================

    public Dictionary<Carte, Carte_Presentation> CalculerPositionsDesCartes(List<Carte> main)
    {
        Dictionary<Carte, Carte_Presentation> dico_presentationsFinales = new Dictionary<Carte, Carte_Presentation>();

        int nombreDeCartes = main.Count;

        for (int i = 0; i < nombreDeCartes; i++)
        {
            Carte carte = main[i];

            float positionX = (i - (nombreDeCartes - 1) / 2f) * espacementDesCartes; 
            
            float progression = 0.5f;

            if (nombreDeCartes > 1)
            {
                progression = (float)i / (nombreDeCartes - 1);
            }

            float hauteur = Mathf.Sin(progression * Mathf.PI) * hauteurCourbeMain;

            Vector3 positionLocale = new Vector3(positionX, hauteur, 0f);

            Vector3 positionMonde = GM.DM.zone_Main_Actif.TransformPoint(positionLocale);

            float angle = Mathf.Lerp(inclinaisonCarteMax, -inclinaisonCarteMax, progression);

            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

            Carte_Presentation presentation = new Carte_Presentation(positionMonde, rotation);

            dico_presentationsFinales.Add(carte, presentation);
        }

        return dico_presentationsFinales;
    }

    // ============================================================
    // DEPLACEMENT CARTE
    // ============================================================

    private IEnumerator DeplacerCarteDansLaMain_Coroutine(Carte carteCible, Vector3 positionDepart, Vector3 positionArrivee, Quaternion rotationArrivee)
    {
        float temps = 0f;

        Quaternion rotationDepart = carteCible.gameObject.transform.rotation;

        while (temps < GM.tempsDeplacementDesCartes)
        {
            temps += Time.deltaTime;

            float progression = temps / GM.tempsDeplacementDesCartes;

            carteCible.gameObject.transform.position = Vector3.Lerp(positionDepart, positionArrivee, progression);

            carteCible.gameObject.transform.rotation = Quaternion.Lerp(rotationDepart, rotationArrivee, progression);

            yield return null;
        }

        Vector3 positionFinale = positionArrivee;

        if (carteCible == carteSelectionnee)
        {
            positionFinale += Vector3.up * hauteurSelection;
        }

        carteCible.gameObject.transform.position = positionFinale;

        carteCible.gameObject.transform.rotation = rotationArrivee;

        carteCible.MiseAJourVisuelCarte(true, "Main", GM.DM.liste_Main_Actif.IndexOf(carteCible) * 10);
    }

    // ============================================================
    // DEFAUSSER MAIN DU JOUEUR
    // ============================================================

    public IEnumerator DefausserToutesLesCartesDeLaMain_Coroutine()
    {
        if (carteSelectionnee != null)
        {
            yield return StartCoroutine(DeselectionnerCarte_Coroutine(carteSelectionnee));
            carteSelectionnee = null;
        }

        foreach (Carte carte in GM.DM.liste_Main_Actif)
        {
            carte.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        }

        while (GM.DM.liste_Main_Actif.Count > 0)
        {
            Carte carte = GM.DM.liste_Main_Actif[0];

            Vector3 positionDepart = carte.gameObject.transform.position;

            yield return StartCoroutine(DeplacerCarteDeLaMainVersDefausse_Coroutine(carte, positionDepart, GM.DM.zone_Defaussse_Actif.position,GM.DM.defausse_Actif, GM.DM.liste_Defausse_Actif));

            yield return new WaitForSeconds(GM.tempsEntreChaqueDefausse);
        }
    }

    // ============================================================
    // DEFAUSSER CARTE SELECTIONNEE
    // ============================================================

    public IEnumerator Defausser_CarteSelectionnee_Coroutine(Carte carteCible)
    {
        yield return StartCoroutine(DeselectionnerCarte_Coroutine(carteCible));

        carteCible.gameObject.GetComponent<BoxCollider2D>().enabled = false;

        Vector3 positionDepart = carteCible.gameObject.transform.position;

        Debug.Log($"<b><color=#80D8FF> --> carte défaussée : {carteCible.carteData.nom} </color></b>");

        yield return StartCoroutine(DeplacerCarteDeLaMainVersDefausse_Coroutine(carteCible, positionDepart, GM.DM.zone_Defaussse_Actif.position, GM.DM.defausse_Actif, GM.DM.liste_Defausse_Actif));

        yield return StartCoroutine(ReorganiserMain_Coroutine());
    }

    // ============================================================
    // DEPLACER CARTE VERS LA DEFAUSSE
    // ============================================================

    public IEnumerator DeplacerCarteDeLaMainVersDefausse_Coroutine(Carte carteCible, Vector3 positionDepart, Vector3 positionArrivee,GameObject defausseCible, List<Carte> list_defausseCible)
    {
        carteCible.MiseAJourVisuelCarte(true, "PremierPlan", 100);

        float temps = 0f;

        Quaternion rotationDepart = carteCible.gameObject.transform.rotation;
        Quaternion rotationArrivee = Quaternion.identity;

        while (temps < GM.tempsDeplacementDesCartes)
        {
            temps += Time.deltaTime;

            float progression = temps / GM.tempsDeplacementDesCartes;

            carteCible.gameObject.transform.position = Vector3.Lerp(positionDepart, positionArrivee, progression);

            carteCible.gameObject.transform.rotation = Quaternion.Lerp(rotationDepart, rotationArrivee, progression);

            yield return null;
        }

        carteCible.gameObject.transform.position = positionArrivee;
        carteCible.gameObject.transform.rotation = rotationArrivee;

        DonnerCouleurCarte_Accessible(carteCible);
        carteCible.gameObject.transform.SetParent(defausseCible.transform);

        carteCible.MiseAJourVisuelCarte(true, "Defausse", (list_defausseCible.Count) * 10);

        GM.DM.liste_Main_Actif.Remove(carteCible);
        list_defausseCible.Add(carteCible);
    }

    // ============================================================
    // ECARTER CARTE SELECTIONNEE
    // ============================================================

    public IEnumerator Ecarter_CarteSelectionnee_Coroutine(Carte carteCible)
    {
        GM.interaction_Verrouillee = true;

        yield return StartCoroutine(DeselectionnerCarte_Coroutine(carteCible));

        carteCible.gameObject.GetComponent<BoxCollider2D>().enabled = false;

        Vector3 positionDepart = carteCible.gameObject.transform.position;

        yield return StartCoroutine(DetruireCarteDansLaMain_Coroutine(carteCible));

        GM.DM.liste_Main_Actif.Remove(carteCible);
        GM.RM.SuprimerCarteDuRegistre(GM.joueurActif, carteCible);

        yield return StartCoroutine(ReorganiserMain_Coroutine());

        GM.interaction_Verrouillee = false;
    }

    // ============================================================
    // REORGANISER LA MAIN
    // ============================================================

    public IEnumerator ReorganiserMain_Coroutine()
    {
        Dictionary<Carte, Carte_Presentation> dico_presentationsFinales = CalculerPositionsDesCartes(GM.DM.liste_Main_Actif);

        foreach (Carte carte in GM.DM.liste_Main_Actif)
        {
            Vector3 positionActuelle = carte.gameObject.transform.position;
            Carte_Presentation presentationFinale = dico_presentationsFinales[carte];

            StartCoroutine(DeplacerCarteDansLaMain_Coroutine(carte, positionActuelle, presentationFinale.position, presentationFinale.rotation));
        }

        yield return new WaitForSeconds(GM.tempsDeplacementDesCartes);
    }

    // ============================================================
    // DETRUIRE CARTE 
    // ============================================================

    public IEnumerator DetruireCarteDansLaMain_Coroutine(Carte carteCible)
    {
        Transform carte = carteCible.gameObject.transform;
        SpriteRenderer spriteRenderer = carte.GetComponent<SpriteRenderer>();

        Vector3 positionDepart = carte.position;
        Quaternion rotationOriginale = carte.rotation;
        Color couleurOriginale = spriteRenderer.color;

        float temps = 0f;
        float duree = 0.6f;
        float hauteur = 2.5f;
        float angleRotation = 15f;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / duree);

            // TRAJECTOIRE EN ARC : MONTÉE PUIS DESCENTE
            float hauteurActuelle = 4f * hauteur * progression * (1f - progression);
            carte.position = positionDepart + Vector3.up * hauteurActuelle;

            // ROTATION PENDANT LA MONTÉE
            if (progression <= 0.5f)
            {
                float progressionMontee = progression * 2f;
                float angle = angleRotation * progressionMontee;
                carte.rotation = rotationOriginale * Quaternion.Euler(0f, 0f, angle);
            }

            // TRANSPARENCE PENDANT LA DESCENTE
            if (progression > 0.5f)
            {
                float progressionDescente = (progression - 0.5f) * 2f;
                Color couleur = couleurOriginale;
                couleur.a = 1f - progressionDescente;
                spriteRenderer.color = couleur;
            }

            yield return null;
        }

        Destroy(carte.gameObject);
    }

    // ============================================================
    // SELECTION DES CARTES 
    // ============================================================

    public void DemanderASelectionnerCarte(Carte carteCible)
    {
        List<Sprite> list_Sprite_PrerequisCarte = ObtenirRaisonsInaccessibilite(carteCible);

        if (list_Sprite_PrerequisCarte.Count > 0)
        {
            Debug.Log($"<b><color=#80D8FF> /// Impossible de séléctionner la carte : {carteCible.carteData.nom}</color></b>");
            AfficherPictosInaccessibilite(carteCible, list_Sprite_PrerequisCarte);
            VibrerCarte(carteCible);
            return;
        }

        SelectionnerCarte(carteCible);
    }

    public void DemanderASelectionnerCarteAJuger(Carte carteCible)
    {
        StartCoroutine(DemanderASelectionnerCarteAJuger_Coroutine(carteCible));
    }

    public IEnumerator DemanderASelectionnerCarteAJuger_Coroutine(Carte carteCible)
    {
        if (!GM.PJM.panneauJugement.activeSelf)
        {
            yield return StartCoroutine(GM.PJM.AfficherPanneauJugement_Coroutine());
        }
        
        CentrerCarteAJuger(carteCible);

        yield return null;
    }

    public void SelectionnerCarte(Carte carteCible)
    {
        // Séléctionner la même carte
        if (carteSelectionnee == carteCible)
        {
            DeselectionnerCarte(carteCible);
            return;
        }

        // Séléctionner une autre carte que celle séléctionnée
        if (carteSelectionnee != null)
        {
            DeselectionnerCarte(carteSelectionnee);
        }

        // Sélectionner la nouvelle
        carteSelectionnee = carteCible;

        StartCoroutine(AnimerSelectionCarte_Coroutine(carteCible, true));

        Debug.Log($"<b><color=#80D8FF> --> Carte sélectionnée : {carteCible.carteData.nom}</color></b>");

        GM.PAM.AfficherPanneauAction(carteCible);
    }
    
    public void DeselectionnerCarte(Carte carteCible)
    {
        StartCoroutine(DeselectionnerCarte_Coroutine(carteCible));
    }

    public void VibrerCarte(Carte carteCible)
    {
        StartCoroutine(VibrerCarte_Coroutine(carteCible));
    }

    public void CentrerCarteAJuger(Carte carteCible)
    {
        StartCoroutine(CentrerCarteAJuger_Coroutine(carteCible));
    }

    // ============================================================
    // COROUTINES ANIMATION DES CARTES 
    // ============================================================

    public IEnumerator AnimerSelectionCarte_Coroutine(Carte carteCible, bool selection)
    {
        Transform transformCarte = carteCible.gameObject.transform;

        Vector3 positionDepart = transformCarte.position;
        Vector3 echelleDepart = transformCarte.localScale;

        Vector3 positionArrivee = positionDepart;
        Vector3 echelleArrivee = echelleDepart;

        if (selection)
        {
            carteCible.MiseAJourVisuelCarte(true, "PremierPlan", 100);
            carteCible.AfficherCarteLumSelect();

            positionArrivee += Vector3.up * hauteurSelection;
            echelleArrivee *= TailleCarteSelection;
        }
        else
        {
            carteCible.MiseAJourVisuelCarte(true, "Main", GM.DM.liste_Main_Actif.IndexOf(carteCible) * 10);
            carteCible.MasquerCarteLumSelect();

            positionArrivee -= Vector3.up * hauteurSelection;
            echelleArrivee /= TailleCarteSelection;
        }

        float temps = 0f;

        while (temps < tempsAnimationSelection)
        {
            temps += Time.deltaTime;

            float progression = temps / tempsAnimationSelection;

            transformCarte.position = Vector3.Lerp(
                positionDepart,
                positionArrivee,
                progression
            );

            transformCarte.localScale = Vector3.Lerp(
                echelleDepart,
                echelleArrivee,
                progression
            );

            yield return null;
        }

        transformCarte.position = positionArrivee;
        transformCarte.localScale = echelleArrivee;

        GM.interaction_Verrouillee = false;
    }

    public IEnumerator DeselectionnerCarte_Coroutine(Carte carteCible)
    {
        Debug.Log($"<b><color=#80D8FF> --> Carte désélectionnée : {carteCible.carteData.nom}</color></b>");

        GM.PAM.MasquerPanneauAction();

        if (GM.PTCM.panneauTirCanon.activeSelf)
        {
            GM.PTCM.Masquer_PanneauTirCanon();
        }

        carteSelectionnee = null;

        yield return StartCoroutine(AnimerSelectionCarte_Coroutine(carteCible, false));
    }

    public IEnumerator VibrerCarte_Coroutine(Carte carteCible)
    {
        carteCible.gameObject.GetComponent<BoxCollider2D>().enabled = false;

        Transform carteTransform = carteCible.gameObject.transform;
        Vector3 positionInitiale = carteTransform.localPosition;

        float duree = 0.3f;
        float amplitude = 0.2f;
        float frequence = 7f;
        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float progression = temps / duree;
            float attenuation = 1f - progression;
            float oscillation = Mathf.Sin(temps * frequence * Mathf.PI * 2f);

            carteTransform.localPosition = positionInitiale + Vector3.up * oscillation * amplitude * attenuation;

            yield return null;
        }

        carteTransform.localPosition = positionInitiale;

        carteCible.gameObject.GetComponent<BoxCollider2D>().enabled = true;

        GM.interaction_Verrouillee = false;
    }

    public IEnumerator CentrerCarteAJuger_Coroutine(Carte carteCible)
    {
        if (carteCible.gameObject == carteAJuger) yield break;

        // Remettre la carte précédente dans la main
        if (carteAJuger != null)
        {
            yield return StartCoroutine(DecentrerCarteAJuger_Coroutine());
        }

        // Mémoriser la nouvelle carte
        carteAJuger = carteCible.gameObject;
        carteAJuger_Data = carteCible;

        Debug.Log($"<b><color=#80D8FF> --> Carte à juger : {carteAJuger_Data.carteData.nom}</color></b>");

        carteAJuger_Data.MasquerSceauJugement();

        Transform carteTransform = carteAJuger.transform;

        positionInitiale_CarteAJuger = carteTransform.localPosition;
        rotationInitiale_CarteAJuger = carteTransform.localEulerAngles;

        carteAJuger.GetComponent<BoxCollider2D>().enabled = false;

        // Déplacer la nouvelle carte vers le panneau
        Vector3 positionArrivee = GM.PJM.panneauJugement_cartePosition;
        float duree = 0.2f;
        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            float progression = temps / duree;

            carteTransform.localPosition = Vector3.Lerp(positionInitiale_CarteAJuger, positionArrivee, progression);

            yield return null;
        }

        carteTransform.localPosition = positionArrivee;
        carteTransform.localEulerAngles = Vector3.zero;

        DonnerCouleurCarte_Accessible(carteCible);

        GM.interaction_Verrouillee = false;
    }

    public IEnumerator DecentrerCarteAJuger_Coroutine()
    {
        Debug.Log($"<b><color=#80D8FF> --> Retour de la carte à juger : {carteAJuger_Data.carteData.nom}</color></b>");

        Transform ancienneCarteTransform = carteAJuger.transform;
        Vector3 positionDepart = ancienneCarteTransform.localPosition;

        float dureeRetour = 0.2f;
        float tempsRetour = 0f;

        while (tempsRetour < dureeRetour)
        {
            tempsRetour += Time.deltaTime;
            float progression = tempsRetour / dureeRetour;

            ancienneCarteTransform.localPosition = Vector3.Lerp(positionDepart, positionInitiale_CarteAJuger, progression);

            yield return null;
        }

        if (GM.PAM.actionSelectionee != ActionPersonnage.Aucune)
        {
            carteAJuger_Data.AfficherSceauJugement();
        }
        
        ancienneCarteTransform.localPosition = positionInitiale_CarteAJuger;
        ancienneCarteTransform.localEulerAngles = rotationInitiale_CarteAJuger;
        ancienneCarteTransform.GetComponent<BoxCollider2D>().enabled = true;

        DefinirAccessibiliteCarte(carteAJuger_Data);

        carteAJuger = null;

        Debug.Log($"<b><color=#80D8FF> --> Aucune carte à juger </color></b>");
    }
    
    public IEnumerator SuppliqueCarte_Coroutine(Carte carteCible)
    {
        Transform transformCarte = carteCible.gameObject.transform;
        Vector3 positionDepart = transformCarte.localPosition;
        Quaternion rotationDepart = transformCarte.localRotation;

        float hauteur = 0.3f;
        float dureeMontee = 0.05f;
        float dureeDescente = 0.4f;
        float intensiteOscillation = 8f;
        float progression = 0f;

        // MONTEE RAPIDE
        while (progression < 1f)
        {
            progression += Time.deltaTime / dureeMontee;
            transformCarte.localPosition = positionDepart + Vector3.up * hauteur * progression;
            yield return null;
        }

        // DESCENTE AVEC SECOUSSES DEGRESSIVES
        progression = 0f;

        while (progression < 1f)
        {
            progression += Time.deltaTime / dureeDescente;

            float hauteurActuelle = Mathf.Lerp(hauteur, 0f, progression * progression);
            float intensite = 1f - progression;
            float oscillation = Mathf.Sin(Time.time * 65f) * intensiteOscillation * intensite;

            transformCarte.localPosition = positionDepart + Vector3.up * hauteurActuelle;
            transformCarte.localRotation = rotationDepart * Quaternion.Euler(0f, 0f, oscillation);

            yield return null;
        }

        transformCarte.localPosition = positionDepart;
        transformCarte.localRotation = rotationDepart;
    }

    /* COROUTINE DE SAUT DE CARTE INUTILISEE
     
    public IEnumerator SautDeCarte_Coroutine(Carte carteCible)
    {
        Transform transformCarte = carteCible.gameObject.transform;
        Vector3 positionDepart = transformCarte.localPosition;

        float hauteur = 1f;
        float dureeMontee = 0.08f;
        float dureeDescente = 0.35f;
        float progression = 0f;

        // MONTEE RAPIDE
        while (progression < 1f)
        {
            progression += Time.deltaTime / dureeMontee;
            transformCarte.localPosition = positionDepart + Vector3.up * hauteur * progression;
            yield return null;
        }

        // DESCENTE AVEC REBONDS
        progression = 0f;

        while (progression < 1f)
        {
            progression += Time.deltaTime / dureeDescente;

            float hauteurActuelle = hauteur * (1f - progression);
            hauteurActuelle += Mathf.Sin(progression * Mathf.PI * 4f) * 0.12f * (1f - progression);

            transformCarte.localPosition = positionDepart + Vector3.up * hauteurActuelle;
            yield return null;
        }

        transformCarte.localPosition = positionDepart;
    }
    */

    // ============================================================
    // DEFINIR ACCESSIBILITEE DES CARTES
    // ============================================================

    public void DefinirAccessibiliteDeToutesLesCartesDeLaMain()
    {
        foreach (Carte carteCible in GM.DM.liste_Main_Actif)
        {
            carteCible.gameObject.GetComponent<BoxCollider2D>().enabled = true;

            DefinirAccessibiliteCarte(carteCible);
        }
    }

    public void DefinirAccessibiliteCarte(Carte carteCible)
    {
        if (CarteAccessible(carteCible))
        {
            carteCible.estAccessible = true;
            DonnerCouleurCarte_Accessible(carteCible);
        }
        else
        {
            carteCible.estAccessible = false;
            DonnerCouleurCarte_Inaccessible(carteCible);
        }
    }

    public bool CarteAccessible(Carte carteCible)
    {
        return ObtenirRaisonsInaccessibilite(carteCible).Count == 0;
    }
    
    public void DonnerCouleurCarte_Accessible(Carte carteCible)
    {
        carteCible.gameObject.GetComponent<SpriteRenderer>().color = couleur_Carte_Accessible;

        Transform parureNoble = carteCible.gameObject.transform.Find("carte_ParureNoble");
        if (parureNoble != null && parureNoble.gameObject.activeSelf)
            parureNoble.GetComponent<SpriteRenderer>().color = couleur_Carte_Accessible;

        List<GameObject> liste_jetonRessource = new List<GameObject>()
        {
            carteCible.jeton_Ressource_1,
            carteCible.jeton_Ressource_2,
            carteCible.jeton_Ressource_3,
            carteCible.jeton_Ressource_4,
            carteCible.jeton_Ressource_5
        };

        foreach (GameObject jeton in liste_jetonRessource)
        {
            if (jeton.activeSelf)
            {
                jeton.GetComponent<SpriteRenderer>().color = couleur_Carte_Accessible;
            }
        }
    }

    public void DonnerCouleurCarte_Inaccessible(Carte carteCible)
    {
        carteCible.gameObject.GetComponent<SpriteRenderer>().color = couleur_Carte_Inaccessible;

        Transform parureNoble = carteCible.gameObject.transform.Find("carte_ParureNoble");
        if (parureNoble != null && parureNoble.gameObject.activeSelf)
            parureNoble.GetComponent<SpriteRenderer>().color = couleur_Carte_Inaccessible;

        List<GameObject> liste_jetonRessource = new List<GameObject>()
        {
            carteCible.jeton_Ressource_1,
            carteCible.jeton_Ressource_2,
            carteCible.jeton_Ressource_3,
            carteCible.jeton_Ressource_4,
            carteCible.jeton_Ressource_5
        };

        foreach (GameObject jeton in liste_jetonRessource)
        {
            if (jeton.activeSelf)
            {
                jeton.GetComponent<SpriteRenderer>().color = couleur_Carte_Inaccessible;
            }
        }
    }

    // ============================================================
    // MESSAGE PREREQUIS CARTE
    // ============================================================

    public List<Sprite> ObtenirRaisonsInaccessibilite(Carte carteCible)
    {
        List<Sprite> list_Picto_PrerequisCarte = new List<Sprite>();

        var score = GM.SM.ObtenirScore(GM.joueurActif);

        // VERIFICATION DES RESSOURCES
        if (Mathf.Abs(carteCible.carteData.coutEnNourriture) > score.scoreNourriture ||
            Mathf.Abs(carteCible.carteData.coutEnBois) > score.scoreBois ||
            Mathf.Abs(carteCible.carteData.coutEnPierre) > score.scorePierre ||
            Mathf.Abs(carteCible.carteData.coutEnCharbon) > score.scoreCharbon ||
            Mathf.Abs(carteCible.carteData.coutEnMetal) > score.scoreMetal)
        {
            list_Picto_PrerequisCarte.Add(sprite_picto_PrerequisCarte_Ressource);
        }

        // VERIFICATION DES PIECES
        if ((carteCible.carteData.nom == NomCarte.Marchand ||
             carteCible.carteData.nom == NomCarte.Tavernier) &&
             score.scorePiece == 0)
        {
            list_Picto_PrerequisCarte.Add(sprite_picto_PrerequisCarte_Piece);
        }

        // VERIFICATION DU BATIMENT REQUIS
        if (!GM.RM.ObtenirRegistreCases(GM.joueurActif).Any(c => c.case_TypeTuile == carteCible.carteData.tuilePrerequise))
        {
            list_Picto_PrerequisCarte.Add(sprite_picto_PrerequisCarte_Tuile);
        }

        return list_Picto_PrerequisCarte;
    }

    public void AfficherPictosInaccessibilite(Carte carteCible, List<Sprite> spriteCible)
    {
        SpriteRenderer sr_CarteCible = carteCible.gameObject.GetComponentInChildren<SpriteRenderer>();

        float positionY = sr_CarteCible.bounds.max.y + decalagePicto_PrerequisCarte;

        float largeurTotale = (spriteCible.Count - 1) * largeurEntrePictos_PrerequisCarte;
        float positionDepartX = sr_CarteCible.bounds.center.x - largeurTotale / 2f;

        StartCoroutine(AfficherPictoPrerequisCarte_Coroutine(spriteCible, positionDepartX, positionY, carteCible.gameObject.transform.position.z - 0.5f));
    }

    public IEnumerator AfficherPictoPrerequisCarte_Coroutine(List<Sprite> spriteCible, float positionDepartX, float positionY, float positionZ)
    {
        for (int i = 0; i < spriteCible.Count; i++)
        {
            Vector3 position = new Vector3(
                positionDepartX + i * largeurEntrePictos_PrerequisCarte,
                positionY,
                positionZ
            );

            GameObject picto = Instantiate(picto_PrerequisCarte, position, Quaternion.identity);

            picto.GetComponent<SpriteRenderer>().sprite = spriteCible[i];

            StartCoroutine(Animer_PictoPrerequisCarte_Coroutine(picto));

            yield return new WaitForSeconds(delaiEntrePictos_PrerequisCarte);
        }
    }

    public IEnumerator Animer_PictoPrerequisCarte_Coroutine(GameObject pictoCible)
    {
        SpriteRenderer sprite = pictoCible.GetComponent<SpriteRenderer>();
        TextMeshPro texte = pictoCible.GetComponentInChildren<TextMeshPro>();

        Vector3 positionDepart = pictoCible.transform.position;
        Vector3 positionFinale = positionDepart + Vector3.up * distanceMonteePicto_PrerequisCarte;

        Color couleurSprite = sprite.color;

        float temps = 0f;

        while (temps < dureePictoo_PrerequisCarte)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(temps / dureePictoo_PrerequisCarte);

            // MONTEE DU PICTO
            float progressionMontee = 1f - Mathf.Pow(1f - progression, 3f);

            pictoCible.transform.position = Vector3.Lerp(positionDepart, positionFinale, progressionMontee);

            // DISPARITION PROGRESSIVE
            float alpha = progression < 0.5f ? 1f : 1f - (progression - 0.5f) * 2f;

            sprite.color = new Color(couleurSprite.r, couleurSprite.g, couleurSprite.b, alpha);

            yield return null;
        }

        Destroy(pictoCible);
    }

    // ============================================================
    // AFFICHAGE DES SCEAUX DE JUGEMENT
    // ============================================================
    
    public void AffichageDesSceauxDeJugement(ActionPersonnage actionPersonnageCible)
    {
        Debug.Log($"<b><color=#80D8FF> --> Affichage des sceaux de jugement : {actionPersonnageCible}</color></b>");

        switch (actionPersonnageCible)
        {
            case ActionPersonnage.Promouvoir:

                GM.PJM.txt_EnteteJugement.text = "Anoblir";

                foreach (Carte carteCible in GM.DM.liste_Main_Actif)
                {
                    if (carteCible.carteData.promouvable && carteCible != carteSelectionnee && !carteCible.estAnoblie)
                    {
                        carteCible.AfficherSceauJugement();
                    }
                }
                break;

            case ActionPersonnage.Bannir:

                GM.PJM.txt_EnteteJugement.text = "Bannir";

                foreach (Carte carteCible in GM.DM.liste_Main_Actif)
                {
                    if (carteCible.carteData.bannissable && carteCible != carteSelectionnee)
                    {
                        carteCible.AfficherSceauJugement();
                    }
                }
                break;

            case ActionPersonnage.Condamner:

                GM.PJM.txt_EnteteJugement.text = "Executer";

                foreach (Carte carteCible in GM.DM.liste_Main_Actif)
                {
                    if (carteCible.carteData.condamnable && carteCible != carteSelectionnee)
                    {
                        carteCible.AfficherSceauJugement();
                    }
                }
                break;

            default: 
                break;
        }
    }

    public void MasquerTousLesSceauxDeJugement()
    {
        Debug.Log($"<b><color=#80D8FF> --> Masquage de tous les sceaux de jugement </color></b>");

        foreach (Carte carteCible in GM.DM.liste_Main_Actif)
        {
            carteCible.MasquerSceauJugement();
        }
    }

    

    // ============================================================
    // PROMOUVOIR CARTE 
    // ============================================================

    public IEnumerator PromouvoirCarte_Coroutine(Carte carteCible)
    {
        yield return StartCoroutine(AnoblirCarte_Coroutine(carteCible));
        GM.MM.ValiderFinDuJugement();
    }

    public IEnumerator AnoblirCarte_Coroutine(Carte carteCible)
    {
        if (carteCible.carteData.nom == NomCarte.Mendiant)
        {
            yield return TransformerCarteMendiantEnPaysan_Coroutine(carteCible);
        }
        else
        {
            yield return TransformerCarteEnNoble_Coroutine(carteCible);
        }
            

        yield return new WaitForSeconds(GM.tempsApresTransformationDeCarteApresJugement);

        yield return StartCoroutine(DeplacerCarteDeLaMainVersDefausse_Coroutine(carteCible, carteCible.gameObject.transform.position, GM.DM.zone_Defaussse_Actif.position, GM.DM.defausse_Actif, GM.DM.liste_Defausse_Actif));
     }

    public IEnumerator TransformerCarteEnNoble_Coroutine(Carte carteCible)
    {
        Transform carte = carteCible.gameObject.transform;
        SpriteRenderer spriteRenderer = carte.GetComponent<SpriteRenderer>();

        Vector3 positionInitiale = carte.position;
        Vector3 echelleInitiale = carte.localScale;
        Quaternion rotationInitiale = carte.rotation;

        Sprite spriteOriginal = spriteRenderer.sprite;

        float amplitudeGonflement = 0.35f;
        float depassement = 0.2f;

        int nombreDeTour = 2;
        float dureeRotation = 0.6f;
        float rotationTotale = 360f * nombreDeTour;

        float dureeRetour = 0.3f;

        float dureeAnimation = dureeRotation;

        int demiTourPrecedent = 0;

        

        // 1. GONFLEMENT ÉLASTIQUE ET ROTATION SIMULTANÉS
        float temps = 0f;

        while (temps < dureeAnimation)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeAnimation);

            // Rotation
            float courbeRotation = Mathf.SmoothStep(0f, 1f, progression);
            float angle = rotationTotale * courbeRotation;

            carte.rotation = rotationInitiale * Quaternion.Euler(angle, 0f, 0f);

            // Gonflement élastique
            float courbeGonflement = 1f + (depassement + 1f) * Mathf.Pow(progression - 1f, 3f) + depassement * Mathf.Pow(progression - 1f, 2f);

            carte.localScale = echelleInitiale * (1f + amplitudeGonflement * courbeGonflement);

            // Alternance des sprites à 90°, 270°, 450°, etc.
            int quartTourActuel = Mathf.FloorToInt((angle + 90f) / 180f);

            if (quartTourActuel != demiTourPrecedent)
            {
                spriteRenderer.sprite = quartTourActuel % 2 == 1 ? carteCible.spriteCarteVerso : spriteOriginal;
                demiTourPrecedent = quartTourActuel;
            }

            // Anoblissement à 90° avant la fin
            if (!carteCible.estAnoblie && angle >= rotationTotale - 90f)
            {
                carteCible.estAnoblie = true;

                string sortingLayerNameCible = spriteRenderer.sortingLayerName;
                int sortingOrderCible = spriteRenderer.sortingOrder;

                carteCible.MiseAJourVisuelCarte(true, sortingLayerNameCible, sortingOrderCible);
            }

            yield return null;
        }

        // 3. RETOUR À LA POSITION ET À L'ÉCHELLE INITIALES
        spriteRenderer.sprite = spriteOriginal;

        temps = 0f;
        Vector3 echelleDepart = carte.localScale;

        while (temps < dureeRetour)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeRetour);

            float courbe = Mathf.SmoothStep(0f, 1f, progression);

            carte.localScale = Vector3.Lerp(echelleDepart, echelleInitiale, courbe);

            yield return null;
        }

        carte.position = positionInitiale;
        carte.localScale = echelleInitiale;
        carte.rotation = rotationInitiale;
        spriteRenderer.sprite = spriteOriginal;
    }


    public IEnumerator TransformerCarteMendiantEnPaysan_Coroutine(Carte carteCible)
    {
        Transform carte = carteCible.gameObject.transform;
        SpriteRenderer spriteRenderer = carte.GetComponent<SpriteRenderer>();

        Carte_Data cartePaysan = GM.DM.cartes_DataBase.TrouverCarteDansDataBase(NomCarte.Paysan);

        Vector3 positionInitiale = carte.position;
        Vector3 echelleInitiale = carte.localScale;
        Quaternion rotationInitiale = carte.rotation;

        Sprite spriteOriginal = spriteRenderer.sprite;

        float amplitudeGonflement = 0.35f;
        float depassement = 0.2f;

        int nombreDeTour = 2;
        float dureeRotation = 0.6f;
        float rotationTotale = 360f * nombreDeTour;

        float dureeRetour = 0.3f;

        float dureeAnimation = dureeRotation;

        int demiTourPrecedent = 0;



        // 1. GONFLEMENT ÉLASTIQUE ET ROTATION SIMULTANÉS
        float temps = 0f;

        while (temps < dureeAnimation)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeAnimation);

            // Rotation
            float courbeRotation = Mathf.SmoothStep(0f, 1f, progression);
            float angle = rotationTotale * courbeRotation;

            carte.rotation = rotationInitiale * Quaternion.Euler(angle, 0f, 0f);

            // Gonflement élastique
            float courbeGonflement = 1f + (depassement + 1f) * Mathf.Pow(progression - 1f, 3f) + depassement * Mathf.Pow(progression - 1f, 2f);

            carte.localScale = echelleInitiale * (1f + amplitudeGonflement * courbeGonflement);

            // Alternance des sprites à 90°, 270°, 450°, etc.
            int quartTourActuel = Mathf.FloorToInt((angle + 90f) / 180f);

            if (quartTourActuel != demiTourPrecedent)
            {
                spriteRenderer.sprite = quartTourActuel % 2 == 1 ? carteCible.spriteCarteVerso : spriteOriginal;
                demiTourPrecedent = quartTourActuel;
            }

            // Anoblissement à 90° avant la fin
            if (angle >= rotationTotale - 90f)
            {
                spriteRenderer.sprite = cartePaysan.sprite_Carte;
                string sortingLayerNameCible = spriteRenderer.sortingLayerName;
                int sortingOrderCible = spriteRenderer.sortingOrder;

                carteCible.MiseAJourVisuelCarte(true, sortingLayerNameCible, sortingOrderCible);
                carteCible.carteData = cartePaysan;
            }

            yield return null;
        }

        // 3. RETOUR À LA POSITION ET À L'ÉCHELLE INITIALES
        temps = 0f;
        Vector3 echelleDepart = carte.localScale;

        while (temps < dureeRetour)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeRetour);

            float courbe = Mathf.SmoothStep(0f, 1f, progression);

            carte.localScale = Vector3.Lerp(echelleDepart, echelleInitiale, courbe);

            yield return null;
        }

        carte.position = positionInitiale;
        carte.localScale = echelleInitiale;
        carte.rotation = rotationInitiale;
    }

    // ============================================================
    // BANNIR CARTE 
    // ============================================================

    public IEnumerator BannirCarte_Coroutine(Carte carteCible)
    {
        yield return StartCoroutine(BannissementCarte_Coroutine(carteCible));
        GM.MM.ValiderFinDuJugement();
    }

    public IEnumerator BannissementCarte_Coroutine(Carte carteCible)
    {
        yield return TransformerCarteEnMendiant_Coroutine(carteCible);

        Joueur joueurAdverse;
        GameObject defausse_Adverse;
        Transform zone_Defausse_Adverse;
        List<Carte> liste_Defausse_Adverse;

        if (GM.joueurActif == Joueur.P1)
        {
            joueurAdverse = Joueur.P2;
            defausse_Adverse = GM.DM.defausse_P2;
            zone_Defausse_Adverse = GM.DM.zone_Defausse_P2;
            liste_Defausse_Adverse = GM.DM.liste_Defausse_P2;
        }
        else
        {
            joueurAdverse = Joueur.P1;
            defausse_Adverse = GM.DM.defausse_P1;
            zone_Defausse_Adverse = GM.DM.zone_Defausse_P1;
            liste_Defausse_Adverse = GM.DM.liste_Defausse_P1;
        }

        yield return new WaitForSeconds(GM.tempsApresTransformationDeCarteApresJugement);

        yield return StartCoroutine(DeplacerCarteDeLaMainVersDefausse_Coroutine(carteCible, carteCible.gameObject.transform.position, zone_Defausse_Adverse.position, defausse_Adverse, liste_Defausse_Adverse));

        GM.RM.TransfererCarteDeRegistre(carteCible, joueurAdverse);

        yield return StartCoroutine(ReorganiserMain_Coroutine());
    }

    public IEnumerator TransformerCarteEnMendiant_Coroutine(Carte carteCible)
    {
        Transform transformCarte = carteCible.gameObject.transform;
        SpriteRenderer spriteRenderer = carteCible.gameObject.GetComponent<SpriteRenderer>();

        Carte_Data carteMendiant = GM.DM.cartes_DataBase.TrouverCarteDansDataBase(NomCarte.Mendiant);

        Quaternion rotationDepart = transformCarte.localRotation;
        Vector3 positionDepart = transformCarte.localPosition;

        float duree = 0.15f;
        float hauteurSaut = 0.35f;
        float dureeTotale = duree * 3f;
        float progression = 0f;

        // PHASE 1 : ROTATION DE 0 A 90°
        while (progression < 1f)
        {
            progression += Time.deltaTime / duree;
            float angle = Mathf.Lerp(0f, 90f, progression);

            transformCarte.localRotation = rotationDepart * Quaternion.Euler(0f, angle, 0f);

            float t = Mathf.Clamp01(progression / 3f);
            transformCarte.localPosition = positionDepart + Vector3.up * (Mathf.Sin(t * Mathf.PI) * hauteurSaut);

            yield return null;
        }

        // CARTE VERSO
        spriteRenderer.sprite = carteCible.spriteCarteVerso;

        // PHASE 2 : ROTATION DE 90 A 270°
        progression = 0f;

        while (progression < 1f)
        {
            progression += Time.deltaTime / duree;
            float angle = Mathf.Lerp(90f, 270f, progression);

            transformCarte.localRotation = rotationDepart * Quaternion.Euler(0f, angle, 0f);

            float t = Mathf.Clamp01((1f + progression) / 3f);
            transformCarte.localPosition = positionDepart + Vector3.up * (Mathf.Sin(t * Mathf.PI) * hauteurSaut);

            yield return null;
        }

        // SPRITE MENDIANT
        spriteRenderer.sprite = carteMendiant.sprite_Carte;

        // PHASE 3 : ROTATION DE 270 A 360°
        progression = 0f;

        while (progression < 1f)
        {
            progression += Time.deltaTime / duree;
            float angle = Mathf.Lerp(270f, 360f, progression);

            transformCarte.localRotation = rotationDepart * Quaternion.Euler(0f, angle, 0f);

            float t = Mathf.Clamp01((2f + progression) / 3f);
            transformCarte.localPosition = positionDepart + Vector3.up * (Mathf.Sin(t * Mathf.PI) * hauteurSaut);

            yield return null;
        }

        // FIN : ROTATION ET POSITION INITIALES
        transformCarte.localRotation = rotationDepart;
        transformCarte.localPosition = positionDepart;

        carteCible.carteData = carteMendiant;
    }

    // ============================================================
    // CONDAMNER CARTE 
    // ============================================================

    public IEnumerator CondamnerCarte_Coroutine(Carte carteCible)
    {
        GM.DM.liste_Main_Actif.Remove(carteCible);
        GM.RM.SuprimerCarteDuRegistre(GM.joueurActif, carteCible);
        yield return StartCoroutine(DecapiterCarte_Coroutine(carteCible.gameObject));
    }

    public IEnumerator DecapiterCarte_Coroutine(GameObject carteCible)
    {
        if (carteCible != null)
            GM.ACM.DecapiterCarte(carteCible);

        yield return StartCoroutine(ReorganiserMain_Coroutine());

        ValiderFinDuJugement();
    }

    // ============================================================
    // VALIDATION DE FIN DE JUGEMENT
    // ============================================================

    public void ValiderFinDuJugement()
    {
        carteAJuger = null;
        carteAJuger_Data = null;
        GM.PJM.FermeturePanneauJugement();
        GM.PAM.ValiderFinAction();
    }

    // ============================================================
    // VERIFIER SI LA MAIN CONTIENT DES MENDIANTS
    // ============================================================

    public IEnumerator FaireMendierTousLesMendiants_Coroutine()
    {
        int nbMendiant = 0;
        
        foreach (Carte carteCible in GM.DM.liste_Main_Actif)
        {
            if (carteCible.carteData.nom == NomCarte.Mendiant)
            {
                nbMendiant++;
                int coutMendiant = carteCible.carteData.coutEnNourriture;

                Debug.Log("cout mendiant : " + coutMendiant);
                Debug.Log("score nourriture de " + GM.joueurActif + " : " + GM.SM.ObtenirScore(GM.joueurActif).scoreNourriture);

                StartCoroutine(AnimerMendicite_Coroutine(carteCible));

                if (GM.SM.ObtenirScore(GM.joueurActif).scoreNourriture + coutMendiant < 0)
                {
                    coutMendiant = - GM.SM.ObtenirScore(GM.joueurActif).scoreNourriture;
                    Debug.Log( "cout mendiant reajustement: " +  coutMendiant );
                }

                if (coutMendiant < 0)
                {
                    yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Nourriture, coutMendiant, carteCible.gameObject));
                }

                yield return new WaitForSeconds(GM.tempsEntreChaqueMendiant);
               
            }
        }

        Debug.Log($"<b><color=#80D8FF> /// {nbMendiant} action(s) de mendiant !</color></b>");
    }

    public IEnumerator AnimerMendicite_Coroutine(Carte carteCible)
    {
        yield return StartCoroutine(SuppliqueCarte_Coroutine(carteCible));
    }
}