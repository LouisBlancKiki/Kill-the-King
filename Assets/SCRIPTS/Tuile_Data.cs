using System.Collections.Generic;
using UnityEngine;
using static Elements;

[CreateAssetMenu(fileName = "Tuile_Data_", menuName = "Tuiles/nouvelle tuile")]
public class Tuile_Data : ScriptableObject
{
    public TypeTuile type;

    [Space(10)]

    public bool estBombardable;
    public int pointDeVieMax;
    
    [Space(10)]

    public bool estEvolutif;
    public int niveauDeDepart;
    public int tuileNiveauMinimumRecoltable;
    public int tuileNiveauMaximum;
    public int nbRessourcesRecolte;
    

    [Header("<b><color=#FFDC99>VISUEL SELON LES NIVEAUX</color></b>")]
    public List <Sprite> liste_SpriteSelonNiveau;

}