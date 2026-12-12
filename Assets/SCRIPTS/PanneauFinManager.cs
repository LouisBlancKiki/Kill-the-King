using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Elements;

public class PanneauFinManager : MonoBehaviour
{
    // MANAGERS
    [Header("<b><color=#FFDC99>MANAGERS</color></b>")]
    public GameManager GM;

    [Space(10)]

    // REFERENCES
    [Header("<b><color=#FFDC99>REFERENCES</color></b>")]
    public GameObject panneauFin;
    public GameObject fondCouleurJoueur;
    public TMP_Text txt_Nom_Panneau_Fin;

    void Start()
    {
        panneauFin.SetActive(false);
    }
    public void DeclarerVictoire(Joueur joueurCible)
    {
        ParametrerPanneauFin(joueurCible);
        StartCoroutine(AfficherPanneauFin_Coroutine());
    }

    public void ParametrerPanneauFin(Joueur joueurCible)
    {
        if (joueurCible == Joueur.P1)
        {
            txt_Nom_Panneau_Fin.text = GM.nomJoueur_P1;
            fondCouleurJoueur.GetComponent<SpriteRenderer>().color = GM.couleur_P1;
        }
        else if (joueurCible == Joueur.P2)
        {
            txt_Nom_Panneau_Fin.text = GM.nomJoueur_P2;
            fondCouleurJoueur.GetComponent<SpriteRenderer>().color = GM.couleur_P2;
        }
        else
        {
            return;
        }
    }

    public IEnumerator AfficherPanneauFin_Coroutine()
    {
        panneauFin.SetActive(true);
    
        Transform cible = panneauFin.transform;

        Vector3 positionFinale = cible.localPosition;
        Vector3 echelleFinale = cible.localScale;

        float duree = 0.6f;
        float hauteurDepart = -5.5f;
        float grossissement = 1.4f;

        panneauFin.SetActive(true);

        cible.localPosition = positionFinale + Vector3.down * hauteurDepart;
        cible.localScale = echelleFinale * 0.1f;
        cible.rotation = Quaternion.Euler(0f, 0f, -8f);

        float temps = 0f;

        // Arrivée spectaculaire
        while (temps < duree)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / duree);

            float mouvement = 1f - Mathf.Pow(1f - progression, 3f);

            cible.localPosition = Vector3.Lerp(positionFinale + Vector3.down * hauteurDepart, positionFinale, mouvement);

            // Grossissement avec dépassement
            float echelle = Mathf.Lerp(0.1f, grossissement, mouvement);
            echelle = Mathf.Lerp(echelle, 1f, Mathf.Pow(progression, 5f));

            cible.localScale = echelleFinale * echelle;

            // Rotation progressive
            cible.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-8f, 0f, mouvement));

            yield return null;
        }

        cible.localPosition = positionFinale;
        cible.localScale = echelleFinale;
        cible.localRotation = Quaternion.identity;

        // Tremblement final
        float dureeTremblement = 0.2f;
        float tempsTremblement = 0f;

        while (tempsTremblement < dureeTremblement)
        {
            tempsTremblement += Time.deltaTime;

            float intensite = (1f - tempsTremblement / dureeTremblement) * 0.04f;

            cible.localPosition = positionFinale + new Vector3(
                Random.Range(-intensite, intensite),
                Random.Range(-intensite, intensite),
                0f
            );

            yield return null;
        }

        cible.localPosition = positionFinale;
        cible.localScale = echelleFinale;
    }
}
