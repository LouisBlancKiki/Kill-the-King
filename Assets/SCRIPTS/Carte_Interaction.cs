using UnityEngine;

public class CarteInteraction : MonoBehaviour
{
    public GameManager GM;
    public Carte carte;
    

    private void OnMouseDown()
    {
        if (!GM.interaction_Verrouillee && !GM.PTCM.cibleVerrouilliee)
        {
            GM.interaction_Verrouillee = true;

            if (carte.estEnInstanceDeJugement)
            {
                Debug.Log($"<b><color=#FF80FF> [ CLIC GAUCHE ] : {gameObject.name} ( carte en instance de jugement ) </color></b>");
                GM.MM.DemanderASelectionnerCarteAJuger(carte);
            }
            else
            {
                Debug.Log($"<b><color=#FF80FF> [ CLIC GAUCHE ] : {gameObject.name} </color></b>");
                GM.MM.DemanderASelectionnerCarte(carte);
            }
            
        }
    }
}