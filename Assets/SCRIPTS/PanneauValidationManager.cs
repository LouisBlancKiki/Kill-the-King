using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static Elements;

public class PanneauValidationManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;

    [Space(10)]

    // PANNEAU
    [Header("<b><color=#FFDC99>PANNEAU</color></b>")]
    public GameObject panneauValidation;
    public bool panneau_Ouvert;
    public bool cartePayee;

    [Space(10)]

    // PANNEAU
    [Header("<b><color=#FFDC99>ZONE PANNEAU</color></b>")]
    public GameObject zone_Action_P1;
    public GameObject zone_Action_P2;
    public GameObject zone_Panneau_Validation_P1;
    public GameObject zone_Panneau_Validation_P2;

    [Space(10)]

    // ANIMATION PANNEAU
    [Header("<b><color=#FFDC99>ANIMATION PANNEAU</color></b>")]
    
    public float sens; // 1 = droite vers gauche / -1 = gauche vers droite
    public float dureeAnimation;
    public float amplitudeRebond;

    [Space(10)]

    // CARTE
    [Header("<b><color=#FFDC99>CARTE</color></b>")]
    public Carte carteAValider;
    public GameObject positionCarte;
    public GameObject visuelCarteAvalider;
    public int prixCarte;
    public TMP_Text txt_PrixAPayer;

    [Space(10)]

    // BOUTONS
    [Header("<b><color=#FFDC99>BOUTONS</color></b>")]
    public GameObject boutonPayer;
    public GameObject boutonAnnuler;

    private void Start()
    {
        panneauValidation.SetActive(false);
        panneau_Ouvert = false;

        boutonPayer.GetComponent<BoxCollider2D>().enabled = false;
        boutonAnnuler.GetComponent<BoxCollider2D>().enabled = false;
    }

    // ============================================================
    // OUVERTURE PANNEAU VALIDATION
    // ============================================================

    public void OuvertureDuPanneauValidation(NomCarte nomCarteCible, int nbRessourceCible)
    {
        StopAllCoroutines();
        //PositionnerBoutonAnnuler();
        StartCoroutine(OuvertureDuPanneauValidation_Coroutine(nomCarteCible,nbRessourceCible));
    }

    private IEnumerator OuvertureDuPanneauValidation_Coroutine(NomCarte nomCarteCible, int nbRessourceCible)
    {
        if (panneau_Ouvert)
        {
            yield return StartCoroutine(FermetureDuPanneau_Coroutine());
        }

        Debug.Log($"<b><color=#FFFF00> --> Affichage du panneau de validation : {nomCarteCible}</color></b>");

        panneauValidation.SetActive(true);
        panneau_Ouvert = true;
        cartePayee = false;

        InstancierCarteAValider(GM.joueurActif, nomCarteCible, nbRessourceCible);
        DefinirAccesBoutonPayer();

        float positionFinale;
        float positionDepart;

        if (GM.joueurActif == Joueur.P1)
        {
            positionDepart = zone_Action_P1.transform.position.x;
            positionFinale = zone_Panneau_Validation_P1.transform.position.x;
            sens = 1;
        }
        else
        {
            positionDepart = zone_Action_P2.transform.position.x;
            positionFinale = zone_Panneau_Validation_P2.transform.position.x;
            sens = -1;
        }

        float positionDepassement = positionFinale + amplitudeRebond * sens;

        float temps = 0f;
        float duree = dureeAnimation;

        Transform cible = panneauValidation.transform;
        cible.position = new Vector3(positionDepart, cible.position.y, cible.position.z);

        

        // PHASE 1 : ARRIVEE AVEC ACCELERATION
        while (temps < duree)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(temps / duree);
            float courbe = progression * progression;

            float positionX = Mathf.Lerp(positionDepart, positionDepassement, courbe);

            cible.position = new Vector3(positionX, cible.position.y, cible.position.z);

            yield return null;
        }

        // PHASE 2 : RETOUR VERS LA POSITION FINALE
        float tempsRebond = 0f;
        float dureeRebond = 0.2f;

        while (tempsRebond < dureeRebond)
        {
            tempsRebond += Time.deltaTime;

            float progression = Mathf.Clamp01(tempsRebond / dureeRebond);
            float courbe = progression * progression * (3f - 2f * progression);

            float positionX = Mathf.Lerp(positionDepassement, positionFinale, courbe);

            cible.position = new Vector3(positionX, cible.position.y, cible.position.z);

            yield return null;
        }

        cible.position = new Vector3(positionFinale, cible.position.y, cible.position.z);
    }

    // ============================================================
    // POSITIONNER LE BOUTON ANNULER
    // ============================================================

    public void PositionnerBoutonAnnuler()
    {
        if ( GM.joueurActif == Joueur.P1)
        {
            boutonAnnuler.transform.position = panneauValidation.transform .position + new Vector3(-1,0,0);
            boutonAnnuler.transform.rotation = Quaternion.Euler(0, 0, 180);
        }
        else
        {
            boutonAnnuler.transform.position = panneauValidation.transform.position + new Vector3(1, 0, 0);
            boutonAnnuler.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    // ============================================================
    // INSTANCIATION CARTE
    // ============================================================

    public void InstancierCarteAValider(Joueur joueurCible, NomCarte nomCarte, int nbRessourceCible)
    {
        Carte_Data carteData = GM.DM.cartes_DataBase.TrouverCarteDansDataBase(nomCarte);

        if (carteData == null)
        {
            Debug.LogError($"<b><color=#FF0000>!!! Impossible d'instancier' la carte : {nomCarte} introuvable dans la Database !</color></b>");
            return;
        }

        // CREATION DE LA CARTE
        carteAValider = new Carte(carteData, joueurCible);
        
        switch (nomCarte)
        {
            case NomCarte.Colporteur_Nourriture:
                carteAValider.ressourceTransportees = Ressource.Nourriture;
                break;

            case NomCarte.Colporteur_Bois:
                carteAValider.ressourceTransportees = Ressource.Bois;
                break;

            case NomCarte.Colporteur_Pierre:
                carteAValider.ressourceTransportees = Ressource.Pierre;
                break;

            case NomCarte.Colporteur_Charbon:
                carteAValider.ressourceTransportees = Ressource.Charbon;
                break;

            case NomCarte.Colporteur_Metal:
                carteAValider.ressourceTransportees = Ressource.Metal;
                break;

            default:
                carteAValider.ressourceTransportees = Ressource.Aucune;
                break;
        }

        carteAValider.nombreDeRessourcesTransportees = nbRessourceCible;

        // CREATION DU VISUEL
        visuelCarteAvalider = Instantiate(carteData.carteGameObject, positionCarte.transform);
        carteAValider.gameObject = visuelCarteAvalider;

        // INITIALISATION DU VISUEL
        CarteInteraction carteInteraction = visuelCarteAvalider.AddComponent<CarteInteraction>();
        carteInteraction.carte = carteAValider;
        carteInteraction.GM = GM;
        carteAValider.GM = GM;

        if (carteData.type == TypeCarte.Personnage)
        {
            prixCarte = carteData.prixEnPiece;

        }
        else if (carteData.type == TypeCarte.Ressource)
        {
            prixCarte = - GM.PMM.prixTotalNegocie;
        }

        MiseAJourPrixAPayer(prixCarte);

        carteAValider.InitialiserCarte();
        carteAValider.MiseAJourVisuelCarte(true, "Panneau_Validation", 1);

        visuelCarteAvalider.GetComponent<BoxCollider2D>().enabled = false;

        // AJOUT AU REGISTRE
        GM.RM.AjouterCarteAuRegistre(joueurCible, carteAValider);
    }

    public void MiseAJourPrixAPayer(int prixCarteAValider)
    {
        txt_PrixAPayer.text = Mathf.Abs(prixCarteAValider).ToString();
    }

    // ============================================================
    // ACCES BOUTON PAYER
    // ============================================================

    public void DefinirAccesBoutonPayer()
    {
        if (Mathf.Abs(prixCarte) <= GM.SM.ObtenirScore(GM.joueurActif).scorePiece)
        {
            boutonPayer.GetComponent<BoxCollider2D>().enabled = true;
            boutonPayer.GetComponent<SpriteRenderer>().color = GM.BM.couleur_Bout_Accessible;
        }
        else
        {
            boutonPayer.GetComponent<BoxCollider2D>().enabled = false;
            boutonPayer.GetComponent<SpriteRenderer>().color = GM.BM.couleur_Bout_Inaccessible;
        }
    }

    // ============================================================
    // FERMETURE PANNEAU VALIDATION
    // ============================================================

    public void FermetureDuPanneauValidation()
    {
        StopAllCoroutines();
        StartCoroutine(FermetureDuPanneau_Coroutine());
    }

    private IEnumerator FermetureDuPanneau_Coroutine()
    {
        Debug.Log($"<b><color=#FFFF00> --> Fermeture du panneau de validation </color></b>");
        boutonPayer.GetComponent<BoxCollider2D>().enabled = false;
        boutonAnnuler.GetComponent<BoxCollider2D>().enabled = false;

        float positionDepart = panneauValidation.transform.position.x;
        float positionFinale;

        if (GM.joueurActif == Joueur.P1)
            positionFinale = zone_Action_P1.transform.position.x;
        else
            positionFinale = zone_Action_P2.transform.position.x;

        float temps = 0f;
        float duree = dureeAnimation /4;

        Transform cible = panneauValidation.transform;
        float positionY = cible.position.y;
        float positionZ = cible.position.z;

        // FERMETURE : DEPART LENT PUIS ACCELERATION
        while (temps < duree)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(temps / duree);
            float courbe = progression * progression;

            float positionX = Mathf.Lerp(positionDepart, positionFinale, courbe);

            cible.position = new Vector3(positionX, positionY, positionZ);

            yield return null;
        }

        cible.position = new Vector3(positionFinale, positionY, positionZ);

        panneau_Ouvert = false;
        panneauValidation.SetActive(false);

        if (!cartePayee)
        {
            DetruireCarteAValider();
        }
    }

    public void DetruireCarteAValider()
    {
        Destroy(visuelCarteAvalider);
        GM.RM.SuprimerCarteDuRegistre(GM.joueurActif, carteAValider);
    }

    // ============================================================
    // ANNULATION ACHAT CARTE
    // ============================================================

    public void AnnulerAchatCarte()
    {
        FermetureDuPanneauValidation();
    }

    // ============================================================
    // VALIDATION ACHAT CARTE
    // ============================================================
    public void DemanderValidationAchatCarte()
    {
        StartCoroutine(DemanderValidationAchatCarte_Coroutine());
    }
    public IEnumerator DemanderValidationAchatCarte_Coroutine()
    {
        GM.interaction_Verrouillee = true;

        carteAValider.MiseAJourVisuelCarte(true, "PremierPlan", 100);
        carteAValider.gameObject.transform.SetParent(GM.DM.defausse_Actif.transform, true);

        yield return StartCoroutine(GM.SM.ModifierScore_Coroutine(GM.joueurActif, Ressource.Piece, prixCarte, boutonPayer));
        cartePayee = true;

        FermetureDuPanneauValidation();
        StartCoroutine(ValiderAchatCarte_Coroutine());
    }

    private IEnumerator ValiderAchatCarte_Coroutine()
    {
        yield return StartCoroutine(AnimationAquisitionNouvelleCarte_Coroutine(carteAValider));
        GM.PAM.ValiderFinAction();
    }

    private IEnumerator AnimationAquisitionNouvelleCarte_Coroutine(Carte carteCible)
    {
        Transform carte = carteCible.gameObject.transform;
        Vector3 scaleOriginal = carte.localScale;
        Quaternion rotationOriginale = carte.rotation;

        Vector3 positionDepart = carte.position;
        Vector3 positionFinale = GM.PCM.positionCarteCollectee.position;

        float angleOriginale = -5f;
        float angle = 0f;

        // POP ET DÉPLACEMENT
        float temps = 0f;
        float dureePop = 0.1f;

        while (temps < dureePop)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureePop);

            carte.position = Vector3.Lerp(positionDepart, positionFinale, progression);
            carte.localScale = Vector3.Lerp(scaleOriginal * 0.9f, scaleOriginal * 1.5f, progression);

            angle = angleOriginale * progression;
            carte.rotation = rotationOriginale * Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }

        carte.position = positionFinale;

        GM.PCM.AfficherPanneauCollecter();

        // RETOUR À L'ÉCHELLE NORMALE
        temps = 0f;
        float dureeRetour = 0.15f;

        while (temps < dureeRetour)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeRetour);

            carte.localScale = Vector3.Lerp(scaleOriginal * 1.5f, scaleOriginal * 1.3f, progression);

            yield return null;
        }

        // ATTÉNUATION DE LA ROTATION
        temps = 0f;
        float dureeFlottement = GM.tempsFlottementCarteCollectee;

        while (temps < dureeFlottement)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeFlottement);

            angle = Mathf.Lerp(angleOriginale, angleOriginale * 2f, progression);
            carte.rotation = rotationOriginale * Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }

        // DÉPOP EN TOUPIE AVEC SAUT
        temps = 0f;
        float dureeDepop = 0.8f;
        float nombreTours = 1f;
        float facteurGrossissement = 1.3f;
        float hauteurSaut = 0.5f;

        Vector3 scaleDepart = carte.localScale;
        positionDepart = carte.position;
        Quaternion rotationDepart = carte.rotation;

        while (temps < dureeDepop)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeDepop);

            // Ralentissement progressif
            float progressionLente = 1f - Mathf.Pow(1f - progression, 3f);

            // Rotation horaire
            float angleRotation = -360f * nombreTours * progressionLente;
            carte.rotation = rotationDepart * Quaternion.Euler(0f, 0f, angleRotation);

            // Grossissement puis retour à la taille normale
            float taille = Mathf.Lerp(facteurGrossissement, 1f, progressionLente);
            carte.localScale = scaleOriginal * taille;

            // Petit saut vers le haut
            float hauteur = Mathf.Sin(progression * Mathf.PI) * hauteurSaut;
            carte.position = positionDepart + Vector3.up * hauteur;

            yield return null;
        }

        // RETOUR À LA NORMALE
        carte.rotation = rotationOriginale;
        carte.localScale = scaleOriginal;

        // DÉFAUSSE
        GM.PCM.MasquerPanneauCollecter();
        yield return new WaitForSeconds(GM.tempsPauseApresAchat);
        GM.DM.AjouterCarteALaDefausse(GM.joueurActif, carteCible);
    }
}
