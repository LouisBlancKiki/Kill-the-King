using UnityEngine;

public class BoutonManager : MonoBehaviour
{
    public GameManager GM;

    public Color couleur_Bout_Accessible;
    public Color couleur_Bout_Inaccessible;

    public void Bouton_Jouer()
    {
        GM.AM.boutonJouer.GetComponent<CircleCollider2D>().enabled = false;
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

    public void Bouton_Validation_Payer()
    {
        GM.PVM.DemanderValidationAchatCarte();
    }

    public void Bouton_Validation_Annuler()
    {
        GM.PVM.AnnulerAchatCarte();
    }

    public void Bouton_Colporteur_Valider()
    {
        GM.PIM.ValiderImportation();
    }

    public void Bouton_Colporteur_Annuler()
    {
        GM.PIM.AnnulerImportation();
    }

    public void Bouton_Canon_Feu()
    {
        GM.PTCM.DemanderLeTirDuCanon();
    }

    public void Bouton_Canon_CesserLeFeu()
    {
        GM.PTCM.CesserLeFeu();
    }

    public void Bouton_Jugement_Valider()
    {
        GM.PJM.ValiderJugement();
    }

    public void Bouton_Jugement_Annuler()
    {
        GM.PJM.FermeturePanneauJugement();
    }
}
