using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Bouton_Recrut : MonoBehaviour
{
    [Header("MANAGER")]
    public GameManager GM;

    public TMP_Text txt_Prix;

    public Carte_Data carteData;

    public void Initialiser(Carte_Data carteDataCible)
    {
        carteData = carteDataCible;

        GetComponent<Image>().sprite = carteData.sprite_BoutonRecrut;
        txt_Prix.text = Mathf.Abs(carteData.prixEnPiece).ToString();
    }
}
