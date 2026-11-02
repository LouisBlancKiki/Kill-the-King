using UnityEngine;

public class BoutonManager : MonoBehaviour
{
    public GameManager GM;

    public Color couleur_Bout_Accessible;
    public Color couleur_Bout_Inaccessible;

    public void Bouton_Jouer()
    {
        GM.InitialiserNouvellePartie();
    }

    public void Bouton_DebutDeTour()
    {
        GM.ConfirmationJoueurPret();
    }

    public void Bouton_FinDeTour()
    {
        GM.DemanderLaFinDeTour();
    }

    public void Bouton_Marche_Plus()
    {
        GM.PMM.DefinirNbRessourceSelectionee(1);
    }

    public void Bouton_Marche_Moins()
    {
        GM.PMM.DefinirNbRessourceSelectionee(-1);
    }

    public void Bouton_Marche_Negocier()
    {
        GM.PMM.DemanderAffichagePanneauCommande();
    }

    public void Bouton_Commande_Payer()
    {
        GM.PCM.PayerCommande();
    }

    public void Bouton_Commande_Annuler()
    {
        GM.PCM.AnnulerCommande();
    }

}
