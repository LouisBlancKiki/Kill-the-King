using System.Collections;
using TMPro;
using UnityEngine;
using static Elements;

public class Case : MonoBehaviour
{
    public GameManager GM;

    public Joueur case_Proprietaire = Joueur.Game;

    public int grille_X;
    public int grille_Y;

    public float position_X;
    public float position_Y;

    public TypeTerrain case_TypeTerrain;
    public TypeTuile case_TypeTuile;
    public int pointDeVieMax;
    public bool caseEvolutive;

    public float niveau;
    public TMP_Text txtNiveau;

    public int case_vie;
    public TMP_Text txtVie;

    public bool estUnGisement = false;
    public bool estOccupee = false;
    public bool estSelectionable = false;
    public bool estSelectionee = false;

    public GameObject case_Cadre_Couleur_Joueur;
    public GameObject case_LumSelect;
    public GameObject pictogrammeCarte;


    private void Start()
    {
        GM.Event_TourSuivant += FaireEvoluerCase;
    }

    private void OnMouseDown()
    {
        Debug.Log($"<b><color=#FF80FF> [ CLIC GAUCHE ] :{ gameObject.name }</color></b>");
        GM.PM.DefinirCaseSelectionnee(this);
        GM.PAM.DemanderActionSurLaCase(GM.PAM.actionSelectionee,this);
    }

    private void OnDestroy()
    {
        GM.Event_TourSuivant -= FaireEvoluerCase;
    }

    public void InitialiserNouveauTerrain(TypeTerrain typeTerrainCible)
    {
        Terrain_Data terrain_Data = GM.PM.GetTerrainData(typeTerrainCible);
        transform.Find("terrain").GetComponent<SpriteRenderer>().sprite = terrain_Data.sprite[0];
        case_TypeTerrain = typeTerrainCible;
        estUnGisement = terrain_Data.gisement;
        
    }

    public void InitialiserNouvelleTuile(Joueur joueurCible, TypeTuile typeTuileCible)
    {
        if (typeTuileCible == TypeTuile.Canon)
        {
            gameObject.AddComponent<Canon>();
        }

        if (typeTuileCible != TypeTuile.Canon && gameObject.TryGetComponent<Canon>(out Canon canon))
        {
            Destroy(canon);
        }

        case_TypeTuile = typeTuileCible;
        Tuile_Data tuiledata = GM.PM.GetTuileData(case_TypeTuile);

        if(joueurCible == Joueur.Game)
        {
            estOccupee = false;
        }
        else
        {
            estOccupee = true;
        }
            
        pointDeVieMax = tuiledata.pointDeVieMax;
        case_vie = pointDeVieMax;

        niveau = tuiledata.niveauDeDepart;

        GM.RM.TransfererCaseDeRegistre(this, joueurCible);

        case_Proprietaire = joueurCible;

        DefinirProprietaire(case_Proprietaire);

        MiseAJourVisuelCase();

        DefinirSelectionable(false);
    }

    public void AnimerPoseNouvelleTuile()
    {
        StartCoroutine(AnimerPoseNouvelleTuile_Coroutine(this.transform));
    }

    private IEnumerator AnimerPoseNouvelleTuile_Coroutine(Transform tuile)
    {
        Debug.Log("<b><color=#FFFFCC> [ ANIMATION ] > pose de tuile </color></b>");

        float dureeDescente = 0.14f;
        float dureeEcrasement = 0.04f;
        float dureeRebond = 0.02f;
        float dureeStabilisation = 0.04f;

        Vector3 tailleDepart = Vector3.one * 1.3f;
        Vector3 tailleImpact = Vector3.one * 0.9f;
        Vector3 tailleRebond = Vector3.one * 1.04f;
        Vector3 tailleFinale = Vector3.one;

        tuile.localScale = tailleDepart;

        float temps = 0f;

        // Descente rapide
        while (temps < dureeDescente)
        {
            temps += Time.deltaTime;
            float t = Mathf.Clamp01(temps / dureeDescente);

            tuile.localScale = Vector3.Lerp(tailleDepart, Vector3.one, t * t);
            yield return null;
        }

        // Écrasement brutal à l'impact
        tuile.localScale = tailleImpact;
        yield return new WaitForSeconds(dureeEcrasement);

        // Petit rebond
        temps = 0f;

        while (temps < dureeRebond)
        {
            temps += Time.deltaTime;
            float t = Mathf.Clamp01(temps / dureeRebond);

            tuile.localScale = Vector3.Lerp(tailleImpact, tailleRebond, t);
            yield return null;
        }

        // Stabilisation rapide
        temps = 0f;

        while (temps < dureeStabilisation)
        {
            temps += Time.deltaTime;
            float t = Mathf.Clamp01(temps / dureeStabilisation);

            tuile.localScale = Vector3.Lerp(tailleRebond, tailleFinale, t);
            yield return null;
        }

        tuile.localScale = tailleFinale;
    }

    public IEnumerator FaireDisparaitreTuile()
    {
        yield return StartCoroutine(AnimerDisparitionTuile_Coroutine(this.gameObject));
    }

    public IEnumerator RemettreAZeroLeNiveauDeLaCase()
    {
        niveau = 0;
        MiseAJourVisuelCase();
        yield return null;
    }

    private IEnumerator AnimerDisparitionTuile_Coroutine(GameObject tuileCible)
    {
        Debug.Log("<b><color=#FFFFCC> [ ANIMATION ] > disparition de tuile </color></b>");

        Transform tuile = tuileCible.transform.Find("tuile");
        SpriteRenderer spriteRenderer = tuile.GetComponent<SpriteRenderer>();

        float duree = 0.3f;
        float temps = 0f;
        Vector3 tailleInitiale = tuile.localScale;
        Color couleurInitiale = spriteRenderer.color;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            float progression = temps / duree;

            tuile.localScale = Vector3.Lerp(tailleInitiale, tailleInitiale * 0.85f, progression);

            Color couleur = couleurInitiale;
            couleur.a = Mathf.Lerp(1f, 0f, progression);
            spriteRenderer.color = couleur;

            yield return null;
        }

        tuile.localScale = tailleInitiale;
        spriteRenderer.color = couleurInitiale;

        GM.PM.SupprimerTuile(case_Proprietaire, this);
    }

    void DefinirProprietaire(Joueur joueurCible)
    {
        if (joueurCible == Joueur.P1)
        {
            estOccupee = true;
            case_Cadre_Couleur_Joueur.GetComponent<SpriteRenderer>().color = GM.couleur_P1;
        }
        else if (joueurCible == Joueur.P2)
        {
            estOccupee = true;
            case_Cadre_Couleur_Joueur.GetComponent<SpriteRenderer>().color = GM.couleur_P2;
        }
        else if (joueurCible == Joueur.Game)
        {
            estOccupee = false;
            case_Cadre_Couleur_Joueur.GetComponent<SpriteRenderer>().color = GM.couleur_Game;
        }
    }

    public void MiseAJourVisuelCase()
    {
        //VERIFICATION
        Tuile_Data tuile_Data = GM.PM.GetTuileData(case_TypeTuile);

        if (tuile_Data == null)
        {
            Debug.Log($"<b><color=#ACFF80> !!! Tuile_Data {case_TypeTuile} est NULL </color></b>");
            return;
        }

        if (tuile_Data.liste_SpriteSelonNiveau.Count == 0)
        {
            Debug.Log($"<b><color=#ACFF80> !!! La liste_SpriteSelonNiveau de { tuile_Data.name} est vide</color></b>");
            return;
        }

        if (case_TypeTuile == TypeTuile.Vide)
        {
            case_Proprietaire = Joueur.Game;
        }

        int index = Mathf.Clamp((int)niveau, 0, tuile_Data.liste_SpriteSelonNiveau.Count - 1);
        Sprite sprite = tuile_Data.liste_SpriteSelonNiveau[index];

        caseEvolutive = GM.PM.GetTuileData(case_TypeTuile).estEvolutif;
        transform.Find("tuile").GetComponent<SpriteRenderer>().sprite = sprite;
        txtVie.text = case_vie.ToString();
        txtNiveau.text = niveau.ToString();

        /*
         Debug.Log("<b><color=#ACFF80> /// Mise à jour du visuel de la tuile ("
            + coordX + "/" + coordY + ") :"
            + PM.GetTuileData(case_TypeTuile).type + " ( " + proprietaire
            + " ) - ( NIV: " + niveau
            + " ) - ( PV: " + vie
            + " )</color></b>");
        */
    }

    public void DefinirSelectionable(bool selectionable)
    {
        case_LumSelect.SetActive(selectionable);
        GetComponent<BoxCollider2D>().enabled = selectionable;
    }

    public void FaireEvoluerCase()
    {
        if (case_TypeTuile != TypeTuile.Vide)
        {
            if (case_TypeTuile == TypeTuile.Canon && gameObject.GetComponent<Canon>().estEnraye)
            {
                return;
            }

            int niv_Max = GM.PM.GetTuileData(case_TypeTuile).tuileNiveauMaximum;

            if (niveau < niv_Max && caseEvolutive)
            {
                niveau += 0.5f;

                MiseAJourVisuelCase();

                Debug.Log($"<b><color=#ACFF80> /// Evolution de la case ({grille_X} / {grille_Y}) : {GM.PM.GetTuileData(case_TypeTuile).type} ( { case_Proprietaire} ) - ( NIV: {niveau} ) - ( PV: {case_vie} )</color></b>");
            }
        }
    }

    public void PerdrePointDeVie(int nbDegat)
    {
        case_vie -= nbDegat;

        if ( case_TypeTuile == TypeTuile.Chateau || case_TypeTuile == TypeTuile.AileDeChateau)
        {
            foreach (Case caseCible in GM.RM.ObtenirRegistreCases(case_Proprietaire))
            {
                if (caseCible.case_TypeTuile == TypeTuile.Chateau || caseCible.case_TypeTuile == TypeTuile.AileDeChateau)
                {
                    caseCible.case_vie = case_vie;
                    caseCible.MiseAJourVisuelCase();
                }
            }

            GM.MiseAJourPointsDeVieDuJoueur(case_Proprietaire,case_vie);
        }

        MiseAJourVisuelCase();

        Debug.Log($"<b><color=#ACFF80> --> la tuile {case_TypeTuile } ( { grille_X } / { grille_Y }) perd {nbDegat} PV ( vie actuelle = {case_vie} ) </color></b>");

    }

    public IEnumerator EjecterPictoCarte(int nbCartesBonusAPiocher)
    {
        float dureeGonflement = 0.3f;
        float amplitudeGonflement = 0.45f;

        float dureeEnvol = 0.8f;
        float hauteurEnvol = 1.2f;
        float amplitudeRebond = 0.25f;
        float rotationEnvol = Random.Range(-40f, 40f);
        float vitesseRotation = Random.Range(100f, 200f);

        Vector3 echelleInitiale = transform.localScale;

        float hauteurCase = transform.GetComponent<SpriteRenderer>().bounds.size.y;

        GameObject objet_pictoCarte = Instantiate(GM.PM.pictoCarte, transform.position + Vector3.down * hauteurCase / 2f, Quaternion.identity);
        Transform transformCarte = objet_pictoCarte.transform;
        SpriteRenderer spriteCarte = objet_pictoCarte.GetComponent<SpriteRenderer>();
        Color couleurInitiale = spriteCarte.color;

        if (GM.MM.compteurPictoCarteBonusEjecte > nbCartesBonusAPiocher)
        {
            couleurInitiale = GM.MM.couleur_pictoCarte_Nonpiochee;
            spriteCarte.color = couleurInitiale;
        }

        spriteCarte.color = couleurInitiale;

        Vector3 positionDepart = transformCarte.position;
        float temps = 0f;

        while (temps < Mathf.Max(dureeGonflement, dureeEnvol))
        {
            temps += Time.deltaTime;

            // GONFLEMENT DE LA CASE
            if (temps < dureeGonflement)
            {
                float t = temps / dureeGonflement;
                float progression = Mathf.Sin(t * Mathf.PI);

                transform.localScale = echelleInitiale * (1f + amplitudeGonflement * progression);
            }
            else
            {
                transform.localScale = echelleInitiale;
            }

            // ENVOL DU PICTOGRAMME
            if (temps < dureeEnvol)
            {
                float t = Mathf.Clamp01(temps / dureeEnvol);

                // EJECTION RAPIDE
                float progressionMontee = Mathf.Clamp01(t / 0.4f);
                float hauteurMontee = hauteurEnvol * (1f - Mathf.Pow(1f - progressionMontee, 3f));

                // PETIT REBOND A L'APOGEE
                float progressionRebond = Mathf.Clamp01((t - 0.4f) / 0.6f);
                float rebond = Mathf.Sin(progressionRebond * Mathf.PI) * amplitudeRebond;

                // LEGERE RETOMBEE
                float retombee = progressionRebond * 0.35f;

                float hauteur = hauteurMontee + rebond - retombee;

                transformCarte.position = positionDepart + Vector3.up * hauteur;

                // ROTATION QUI CONTINUE SUR SON ELAN
                float rotation = rotationEnvol + vitesseRotation * t;
                transformCarte.rotation = Quaternion.Euler(0f, 0f, rotation);

                // DISPARITION PROGRESSIVE
                float alpha = couleurInitiale.a * (1f - Mathf.Pow(t, 2f));
                spriteCarte.color = new Color(couleurInitiale.r, couleurInitiale.g, couleurInitiale.b, alpha);
            }

            yield return null;
        }

        transform.localScale = echelleInitiale;
        Destroy(objet_pictoCarte);
    }
}
