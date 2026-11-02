using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Elements;

[System.Serializable]
public class Carte 
{
    public Carte_Data data;

    public Joueur proprietaire_Carte;
    public int nombreDeRessources;

    public GameObject gameObject;

    public Carte(Carte_Data cartedataCible, Joueur proprietaireCible)
    {
        this.data = cartedataCible;
        proprietaire_Carte = proprietaireCible;
    }

    public void AfficherTxtNbRessource(int nbRessource)
    {
        GameObject txt_NbRessource = gameObject.transform.Find("txt_NbRessource").gameObject;
        txt_NbRessource.SetActive(data.type == TypeCarte.Ressource);
        txt_NbRessource.GetComponent<TMP_Text>().text = nbRessource.ToString();
    }
}
