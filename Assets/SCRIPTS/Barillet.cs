using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;

public class Barillet : MonoBehaviour
{
    public GameManager GM;
    public float dureeRotationRouletteRusse;
    public int nbTourRouletteRusse;
    //public float dureeRotationRechargement;

    public int nbBoulet_Barillet_Max;
    public int nbBoulet_Barillet;
    public TMP_Text txt_NumBoulet_Barillet;
    public GameObject[] liste_Boulet_Barillet;


    // ============================================================
    // LANCEMENT DU BARILLET
    // ============================================================

    public void LancementDuBarillet()
    {
        GM.PTCM.VerrouillageCible();
        
        Debug.Log("<b><color=#ACFF80> --> Lancement du barillet</color></b>");

        int numCartouche = Random.Range(0, nbBoulet_Barillet_Max);
        txt_NumBoulet_Barillet.text = (numCartouche + 1).ToString();

        LancerRouletteRusseBarillet(numCartouche);
    }

    public void LancerRouletteRusseBarillet(int numCartouche)
    {
        StartCoroutine(RouletteRusseBarilletBarillet_Coroutine(numCartouche));
    }

    public IEnumerator RouletteRusseBarilletBarillet_Coroutine(int num)
    {
        float angleDepart = transform.localEulerAngles.z;

        // Nombre de tours complets
        int nombreDeTours = nbTourRouletteRusse;
        int angle = num * (360 / nbBoulet_Barillet_Max);
        // Angle cible après les tours
        float angleCible = angle + (360f * nombreDeTours);

        float temps = 0f;

        while (temps < dureeRotationRouletteRusse)
        {
            temps += Time.deltaTime;

            float progression = temps / dureeRotationRouletteRusse;

            // Accélère puis ralentit progressivement
            progression = Mathf.SmoothStep(0f, 1f, progression);

            float nouvelAngle = Mathf.Lerp(angleDepart, angleCible, progression);

            transform.localRotation = Quaternion.Euler(0f, 0f, nouvelAngle);

            yield return null;
        }

        // Position finale exacte
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        MiseAFeudeLaCartouche(num);

    }

    // ============================================================
    // INITIALISATION DU BARILLET
    // ============================================================

    public void InitialisationDuBarilllet()
    {
        Debug.Log($"<b><color=#FFFF00> --> Réinitialisation du barillet </color></b>");

        for (int i = 0; i < nbBoulet_Barillet_Max; i++)
        {
            liste_Boulet_Barillet[i].SetActive(false);
        }

        AfficherNbCartoucheDansBarillet();

        transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
    }

    public void AfficherNbCartoucheDansBarillet()
    {
        nbBoulet_Barillet = Mathf.FloorToInt(GM.PM.caseSelectionnee.niveau);

        for (int i = 0; i < nbBoulet_Barillet; i++)
        {
            liste_Boulet_Barillet[i].SetActive(true);
        }
    }

    public void MiseAFeudeLaCartouche(int numCartoucheCible)
    {
        if (liste_Boulet_Barillet[numCartoucheCible].activeSelf)
        {
            liste_Boulet_Barillet[numCartoucheCible].SetActive(false);
            nbBoulet_Barillet--;
            GM.PTCM.TirerBoulet();
        }
        else
        {
            nbBoulet_Barillet = 0;
            GM.PTCM.EnrayementDuCanon();
        }
    }
}
