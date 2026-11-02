using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Elements;

public class Bouton_Marche_Ressource : MonoBehaviour
{
    public GameManager GM;
    public Ressource ressource;

    Vector3 positionDefaut;
    Vector3 tailleDefaut;

    Vector3 positionSelect;
    Vector3 tailleSelect;

    public TMP_Text txt_ValeurRessource;

    private void Awake()
    {
        SpriteRenderer sr = this.GetComponent<SpriteRenderer>();
        switch (ressource)
        {
            case Ressource.Nourriture:
                sr.sprite = GM.PMM.sprite_BoutonRessource_Nourriture;
                txt_ValeurRessource.text = GM.PMM.valeur_Nourriture.ToString();
                break;
            case Ressource.Bois:
                sr.sprite = GM.PMM.sprite_BoutonRessource_Bois;
                txt_ValeurRessource.text = GM.PMM.valeur_Bois.ToString();
                break;
            case Ressource.Pierre:
                sr.sprite = GM.PMM.sprite_BoutonRessource_Pierre;
                txt_ValeurRessource.text = GM.PMM.valeur_Pierre.ToString();
                break;
            case Ressource.Charbon:
                sr.sprite = GM.PMM.sprite_BoutonRessource_Charbon;
                txt_ValeurRessource.text = GM.PMM.valeur_Charbon.ToString();
                break;
            case Ressource.Metal:
                sr.sprite = GM.PMM.sprite_BoutonRessource_Metal;
                txt_ValeurRessource.text = GM.PMM.valeur_Metal.ToString();
                break;
        }

        positionDefaut = transform.localPosition;
        tailleDefaut = Vector3.one;

        positionSelect = positionDefaut + GM.PMM.boutonRessource_positionSelect;
        tailleSelect = tailleDefaut * GM.PMM.boutonRessource_tailleSelect;

    }
    
    private void OnMouseDown()
    {
        GM.PMM.DefinirRessourceSelectionnee(ressource);
    }

    public void SelectionnerBouton()
    {
        transform.localPosition = positionSelect;
        transform.localScale = tailleSelect;
    }

    public void DeselectionnerBouton()
    {
        transform.localPosition = positionDefaut;
        transform.localScale = tailleDefaut;
    }
}
