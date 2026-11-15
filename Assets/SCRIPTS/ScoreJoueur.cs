using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[Serializable]
public class ScoreJoueur
{
    public int scorePiece;

    [Space(10)]

    public int scoreNourriture;
    public int scoreBois;
    public int scorePierre;
    public int scoreCharbon;
    public int scoreMetal;
    

    [Space(10)]

    public int nbEntrepots;
    public int nbMarches;
    public int nbTavernes;
    public int nbMaisons;
    public int nbForge;
    public int nbChapelle;
    public int nbTribunal;
    public int nbMonuments;
}
