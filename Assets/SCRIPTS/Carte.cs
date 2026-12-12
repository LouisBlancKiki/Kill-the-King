
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Elements;
using static UnityEngine.RuleTile.TilingRuleOutput;

[System.Serializable]
public class Carte
{
    public GameManager GM;
    public Carte_Data carteData;

    public bool estAccessible;
    public bool estEnInstanceDeJugement;
    public bool estAnoblie;

    public Sprite spriteCarteVerso;
    public Sprite spriteSceau_Promouvoir;
    public Sprite spriteSceau_Bannir;
    public Sprite spriteSceau_Condamner;

    public Joueur proprietaire_Carte;
    public Ressource ressourceTransportees;
    public int nombreDeRessourcesTransportees;

    public GameObject gameObject;
    public GameObject txt_NbRessource;
    public GameObject carte_LumSelect;
    public GameObject carte_SceauDeJugement;
    public GameObject carte_ParureNoble;

    public GameObject jeton_Ressource_1;
    public GameObject jeton_Ressource_2;
    public GameObject jeton_Ressource_3;
    public GameObject jeton_Ressource_4;
    public GameObject jeton_Ressource_5;


    public Carte(Carte_Data cartedataCible, Joueur proprietaireCible)
    {
        this.carteData = cartedataCible;
        proprietaire_Carte = proprietaireCible;
    }

    // ============================================================
    // INITIALISATION DE LA CARTE
    // ============================================================

    public void InitialiserCarte()
    {
        spriteCarteVerso = GM.DM.carte_Verso;
        spriteSceau_Promouvoir = GM.DM.sceau_Promouvoir;
        spriteSceau_Bannir = GM.DM.sceau_Bannir;
        spriteSceau_Condamner = GM.DM.sceau_Condamner;

        txt_NbRessource = gameObject.transform.Find("txt_NbRessource").gameObject;
        carte_LumSelect = gameObject.transform.Find("carte_LumSelect").gameObject;
        carte_SceauDeJugement = gameObject.transform.Find("carte_SceauDeJugement").gameObject;
        carte_ParureNoble = gameObject.transform.Find("carte_ParureNoble").gameObject;

        jeton_Ressource_1 =  gameObject.transform.Find("jeton_Ressource_1").gameObject;
        jeton_Ressource_2 = gameObject.transform.Find("jeton_Ressource_2").gameObject;
        jeton_Ressource_3 = gameObject.transform.Find("jeton_Ressource_3").gameObject;
        jeton_Ressource_4 = gameObject.transform.Find("jeton_Ressource_4").gameObject;
        jeton_Ressource_5 = gameObject.transform.Find("jeton_Ressource_5").gameObject;

        estEnInstanceDeJugement = false;
        estAnoblie = false;
    }

    // ============================================================
    // AFFICHAGE VISUEL DE LA CARTE
    // ============================================================

    public void MiseAJourVisuelCarte(bool recto, string sortingLayer, int orderInLayer)
    {
        if (recto)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = carteData.sprite_Carte;
            gameObject.GetComponent<SpriteRenderer>().sortingLayerName = sortingLayer;
            gameObject.GetComponent<SpriteRenderer>().sortingOrder = orderInLayer;
            AfficherTxtNbRessource(sortingLayer, orderInLayer);
            AfficherEmplacementRessource(sortingLayer, orderInLayer);

            if (estAnoblie)
            {
                AfficherParureNoble();
            }
        }
        else
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = spriteCarteVerso;
            gameObject.GetComponent<SpriteRenderer>().sortingLayerName = sortingLayer;
            gameObject.GetComponent<SpriteRenderer>().sortingOrder = orderInLayer;
            MasquerTxtNbRessource();
            MasquererEmplacementRessource();
            MasquerParureNoble();
        }

        MasquerCarteLumSelect();
        MasquerSceauJugement();
    }

    // ============================================================
    // AFFICHAGE EMPLACEMENT DE RESSOURCE
    // ============================================================

    public void AfficherEmplacementRessource(string sortingLayer, int orderInLayer)
    {
        AfficherJeton(jeton_Ressource_1, carteData.emplacementRessource_1, sortingLayer, orderInLayer);
        AfficherJeton(jeton_Ressource_2, carteData.emplacementRessource_2, sortingLayer, orderInLayer);
        AfficherJeton(jeton_Ressource_3, carteData.emplacementRessource_3, sortingLayer, orderInLayer);
        AfficherJeton(jeton_Ressource_4, carteData.emplacementRessource_4, sortingLayer, orderInLayer);
        AfficherJeton(jeton_Ressource_5, carteData.emplacementRessource_5, sortingLayer, orderInLayer);

        Debug.Log($"1: {carteData.emplacementRessource_1} / 2: {carteData.emplacementRessource_2} / 3: {carteData.emplacementRessource_3} / 4: {carteData.emplacementRessource_4} / 5: {carteData.emplacementRessource_5}");
    }

    private void AfficherJeton(GameObject jeton, Ressource ressource, string sortingLayer, int orderInLayer)
    {
        if (ressource == Ressource.Aucune)
        {
            jeton.SetActive(false);
            return;
        }

        jeton.SetActive(true);

        SpriteRenderer sr = jeton.GetComponent<SpriteRenderer>();
        sr.sprite = ObtenirSpriteRessource(ressource);
        sr.sortingLayerName = sortingLayer;
        sr.sortingOrder = orderInLayer + 1;
    }

    private Sprite ObtenirSpriteRessource(Ressource ressource)
    {
        if (ressource == Ressource.Nourriture) return GM.SM.sprite_Jeton_Nourriture;
        if (ressource == Ressource.Bois) return GM.SM.sprite_Jeton_Bois;
        if (ressource == Ressource.Pierre) return GM.SM.sprite_Jeton_Pierre;
        if (ressource == Ressource.Charbon) return GM.SM.sprite_Jeton_Charbon;
        if (ressource == Ressource.Metal) return GM.SM.sprite_Jeton_Metal;

        return null;
    }

    public void MasquererEmplacementRessource()
    {
        jeton_Ressource_1.SetActive(false);
        jeton_Ressource_2.SetActive(false);
        jeton_Ressource_3.SetActive(false);
        jeton_Ressource_4.SetActive(false); 
        jeton_Ressource_5.SetActive(false);
    }

    // ============================================================
    // AFFICHAGE TEXTE NOMBRE DE RESSOURCE
    // ============================================================

    public void AfficherTxtNbRessource(string sortingLayer, int orderInLayer)
    {
        txt_NbRessource.SetActive(carteData.type == TypeCarte.Ressource);
        txt_NbRessource.GetComponent<TMP_Text>().text = nombreDeRessourcesTransportees.ToString();
        txt_NbRessource.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID(sortingLayer);
        txt_NbRessource.GetComponent<Renderer>().sortingOrder = orderInLayer + 1;
    }

    public void MasquerTxtNbRessource()
    {
        txt_NbRessource.SetActive(false);
    }

    // ============================================================
    // AFFICHAGE LUMIERE DE SELECTION
    // ============================================================

    public void AfficherCarteLumSelect()
    {
        carte_LumSelect.SetActive(true);
        carte_LumSelect.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
        carte_LumSelect.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder - 1;
    }

    public void MasquerCarteLumSelect()
    {
        carte_LumSelect.SetActive(false);
    }

    // ============================================================
    // AFFICHAGE SCEAU JUGEMENT
    // ============================================================

    public void AfficherSceauJugement()
    {
        estEnInstanceDeJugement = true;

        carte_SceauDeJugement.SetActive(true);

        carte_SceauDeJugement.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
        carte_SceauDeJugement.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

        switch (GM.PAM.actionSelectionee)
        {
            case ActionPersonnage.Promouvoir:
                carte_SceauDeJugement.GetComponent<SpriteRenderer>().sprite = spriteSceau_Promouvoir;
                break;

            case ActionPersonnage.Bannir:
                carte_SceauDeJugement.GetComponent<SpriteRenderer>().sprite = spriteSceau_Bannir;
                break;

            case ActionPersonnage.Condamner:
                carte_SceauDeJugement.GetComponent<SpriteRenderer>().sprite = spriteSceau_Condamner;
                break;

            default:
                MasquerSceauJugement();
                break;
        }
    }

    public void MasquerSceauJugement()
    {
        estEnInstanceDeJugement = false;
        carte_SceauDeJugement.SetActive(false);
    }

    // ============================================================
    // AFFICHAGE PARURE NOBLE
    // ============================================================

    public void AfficherParureNoble()
    {
        carte_ParureNoble.SetActive(true);
        carte_ParureNoble.GetComponent<SpriteRenderer>().sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
        carte_ParureNoble.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
    }

    public void MasquerParureNoble()
    {
        carte_ParureNoble.SetActive(false);
    }
}
