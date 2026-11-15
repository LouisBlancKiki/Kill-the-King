using UnityEngine;

public class CarteInteraction : MonoBehaviour
{
    public Carte carte;
    public GameManager GM;

    private void OnMouseDown()
    {
        if(!GM.interaction_Verrouillee)
        {
            GM.MM.DemanderASelectionnerLaCarte(carte);
        }
    }
}