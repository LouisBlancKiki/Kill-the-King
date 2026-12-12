using System.Collections.Generic;
using UnityEngine;
using static Elements;

[CreateAssetMenu(fileName = "carte_Data_", menuName = "Cartes/nouvelle Carte")]
public class Carte_Data : ScriptableObject
{
    [Header("<b><color=#FFDC99>DEFINITION</color></b>")]
    public TypeCarte type;
    public NomCarte nom;

    [Space(10)]

    [Header("<b><color=#FFDC99>RESSOURCES</color></b>")]
    public TypeTuile tuilePrerequise;

    [Space(10)]

    [Header("<b><color=#FFDC99>CARACTERISTIQUES</color></b>")]
    public bool recrutable;
    public bool condamnable;
    public bool bannissable;
    public bool promouvable;

    [Space(10)]

    [Header("<b><color=#FFDC99>SPRITE</color></b>")]
    public Sprite sprite_Carte;
    public Sprite sprite_EnteteAction;
    [Space(10)]
    public List<Sprite> liste_Sprite_Bouton_Action;
    public List<Sprite> liste_Sprite_BoutonSelect_Action;
    public List<Sprite> liste_Sprite_Info_Action;
    public List<ActionPersonnage> liste_Action;
    [Space(10)]
    public Sprite sprite_BoutonRecrut;
    
    [Space(10)]

    [Header("<b><color=#FFDC99>COUT</color></b>")]
    public int prixEnPiece;
    [Space(10)]
    public int coutEnNourriture;
    public int coutEnBois;
    public int coutEnPierre;
    public int coutEnCharbon;
    public int coutEnMetal;


    public Ressource emplacementRessource_1;
    public Ressource emplacementRessource_2;
    public Ressource emplacementRessource_3;
    public Ressource emplacementRessource_4;
    public Ressource emplacementRessource_5;

    [Space(10)]
    public GameObject carteGameObject;

}