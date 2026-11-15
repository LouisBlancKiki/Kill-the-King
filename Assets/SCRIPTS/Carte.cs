using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Elements;

[System.Serializable]
public class Carte 
{
    public GameManager GM;
    public Carte_Data carteData;

    public Sprite spriteCarteVerso;

    public Joueur proprietaire_Carte;
    public Ressource ressource;
    public int nombreDeRessources;

    public GameObject gameObject;
    public GameObject txt_NbRessource;
    

    public Carte(Carte_Data cartedataCible, Joueur proprietaireCible)
    {
        this.carteData = cartedataCible;
        proprietaire_Carte = proprietaireCible;
    }


    public void InitialiserCarte()
    {
        spriteCarteVerso = GM.carteVerso;
        txt_NbRessource = gameObject.transform.Find("txt_NbRessource").gameObject;
    }

    public void MiseAJourVisuelCarte(bool recto, string sortingLayer, int orderInLayer)
    {
        if (recto)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = carteData.sprite_Carte;
            AfficherTxtNbRessource(sortingLayer, orderInLayer);
        }
        else
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = spriteCarteVerso;
            MasquerTxtNbRessource();
        }

        gameObject.GetComponent<SpriteRenderer>().sortingLayerName = sortingLayer;
        gameObject.GetComponent<SpriteRenderer>().sortingOrder = orderInLayer;
    }

    public void AfficherTxtNbRessource(string sortingLayer, int orderInLayer)
    {
        txt_NbRessource.SetActive(carteData.type == TypeCarte.Ressource);
        txt_NbRessource.GetComponent<TMP_Text>().text = nombreDeRessources.ToString();
        txt_NbRessource.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID(sortingLayer);
        txt_NbRessource.GetComponent<Renderer>().sortingOrder = orderInLayer + 1;
    }

    public void MasquerTxtNbRessource()
    {
        txt_NbRessource.SetActive(false);
    }
}
