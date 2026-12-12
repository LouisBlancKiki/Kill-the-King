using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static Elements;


public class BoutonFinDeTourManager : MonoBehaviour
{
    public GameManager GM;

    public GameObject bouton_FinDeTour_P1;
    public List<GameObject> liste_Bougie_P1;
    public List<ParticleSystem> liste_Flamme_P1;

    public GameObject bouton_FinDeTour_P2;
    public List<GameObject> liste_Bougie_P2;
    public List<ParticleSystem> liste_Flamme_P2;

    public GameObject bougie;
    public float posPremièreBougie;
    public float EcartEntreBougie;
    public float positionBougie_Y;

    public ParticleSystem PS_Bougie_Flamme;
    public Vector3 positionFlamme;

    public ParticleSystem PS_Bougie_FumeeDeMeche;

    public GameObject boutonCible;
    public List<GameObject> liste_Bougie_Cible;
    public List<ParticleSystem> liste_Flamme_Cible;

    public int sens;

    public void DefinirDonneesJoueurCible(Joueur joueurCible)
    {
        if (joueurCible == Joueur.P1)
        {
            boutonCible = bouton_FinDeTour_P1;
            liste_Bougie_Cible = liste_Bougie_P1;
            liste_Flamme_Cible = liste_Flamme_P1;
            sens = -1;
        }
        else if (joueurCible == Joueur.P2)
        {
            boutonCible = bouton_FinDeTour_P2;
            liste_Bougie_Cible = liste_Bougie_P2;
            liste_Flamme_Cible = liste_Flamme_P2;
            sens = 1;
        }
        else
        {
            return;
        }
    }

    public void Initialisation_BoutonFinDeTour(Joueur joueurCible)
    {
        DefinirDonneesJoueurCible(joueurCible);

        for (int i = 0; i < GM.limiteDeAction; i++)
        {
            Vector3 positionBougie = new Vector3((i * EcartEntreBougie * sens) + (posPremièreBougie * - sens), positionBougie_Y, 0);
            GameObject nouvelleBougie = Instantiate(bougie, boutonCible.transform.localPosition + positionBougie, Quaternion.identity, boutonCible.transform);
            liste_Bougie_Cible.Add(nouvelleBougie);
            nouvelleBougie.SetActive(false);
        }
    }

    public void AfficherNbBougies_BoutonFinDeTour(Joueur joueurCible, int nbAction)
    {
        DefinirDonneesJoueurCible(joueurCible);

        StartCoroutine(ApparitionDesBougies_Coroutine(nbAction));
    }

    public IEnumerator ApparitionDesBougies_Coroutine (int nbActionCible)
    {
        for (int i = 0; i < nbActionCible; i++)
        {
            yield return StartCoroutine(PopBougie_Coroutine(liste_Bougie_Cible[i]));
            StartCoroutine(AllumageFlamme_Coroutine(liste_Bougie_Cible[i]));
            yield return new WaitForSeconds(GM.tempsEntreChaqueBougie);
        }
    }

    public IEnumerator PopBougie_Coroutine(GameObject bougieCible)
    {
        float duree = 0.1f;
        float hauteurDepart = 0.4f;
        float amplitudeRebond = 0.08f;
        float grossissement = 0.8f;

        Transform cible = bougieCible.transform;
        Vector3 positionFinale = cible.localPosition;
        Vector3 positionDepart = positionFinale + Vector3.up * hauteurDepart;
        Vector3 echelleFinale = cible.localScale;

        SpriteRenderer sprite = bougieCible.GetComponent<SpriteRenderer>();

        bougieCible.SetActive(true);
        cible.localPosition = positionDepart;
        cible.localScale = echelleFinale * 0.7f;

        Color couleur = sprite.color;
        couleur.a = 0f;
        sprite.color = couleur;

        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / duree);

            float mouvement = Mathf.Pow(1f - progression, 2f);
            cible.localPosition = positionFinale + Vector3.up * hauteurDepart * mouvement;

            if (progression > 0.75f)
            {
                float rebond = Mathf.Sin((progression - 0.75f) / 0.25f * Mathf.PI);
                cible.localPosition += Vector3.down * rebond * amplitudeRebond;
            }

            // Grossissement à l'impact
            float pop = Mathf.Sin(progression * Mathf.PI);
            float facteurEchelle = Mathf.Lerp(0.7f, 1f, progression) + pop * (grossissement -1f);
            cible.localScale = echelleFinale * facteurEchelle;

            couleur.a = progression;
            sprite.color = couleur;

            yield return null;
        }

        cible.localPosition = positionFinale;
        cible.localScale = echelleFinale;
        couleur.a = 1f;
        sprite.color = couleur;
    }

    public IEnumerator AllumageFlamme_Coroutine(GameObject bougieCible)
    {
        ParticleSystem nouvelleFlamme = Instantiate(PS_Bougie_Flamme, bougieCible.transform.position, Quaternion.identity, bougieCible.transform);
        liste_Flamme_Cible.Add(nouvelleFlamme);
        yield return null;
    }

    public IEnumerator ExtinctionFlamme_Coroutine(Joueur joueurCible)
    {
        DefinirDonneesJoueurCible(joueurCible);

        if (liste_Flamme_Cible.Count > 0)
        {
            ParticleSystem flammeCible = liste_Flamme_Cible[liste_Flamme_Cible.Count - 1];

            Instantiate(PS_Bougie_FumeeDeMeche, flammeCible.transform.position, Quaternion.identity);
            Destroy(flammeCible);
            liste_Flamme_Cible.RemoveAt(liste_Flamme_Cible.Count - 1);
        }
        
        yield return null;
    }

    public IEnumerator MasquerToutesLesBougies_BoutonFinDeTour(Joueur joueurCible)
    {
        DefinirDonneesJoueurCible(joueurCible);

        for (int i = 0; i < liste_Bougie_Cible.Count; i++)
        {
            StartCoroutine(DepopBougie_Coroutine(liste_Bougie_Cible[i]));
            yield return new WaitForSeconds(GM.tempsEntreChaqueBougie);
        }

        for (int i = liste_Flamme_Cible.Count - 1; i >= 0; i--)
        {
            if (liste_Flamme_Cible[i] != null)
            {
                Destroy(liste_Flamme_Cible[i]);
            }

            liste_Flamme_Cible.RemoveAt(i);
        }
    }

    public IEnumerator DepopBougie_Coroutine(GameObject bougieCible)
    {
        float duree = 0.1f;
        float hauteurdisparition = 0.2f;

        Transform cible = bougieCible.transform;
        Vector3 positionInitiale = cible.localPosition;
        Vector3 echelleInitiale = cible.localScale;

        SpriteRenderer sprite = bougieCible.GetComponent<SpriteRenderer>();
        Color couleur = sprite.color;

        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / duree);

            // Déplacement vers le haut
            cible.localPosition = positionInitiale + Vector3.up * hauteurdisparition * progression;

            // Rétrécissement
            float facteurEchelle = Mathf.Lerp(1f, 0f, progression);
            cible.localScale = echelleInitiale * facteurEchelle;

            // Disparition
            couleur.a = 1f - progression;
            sprite.color = couleur;

            yield return null;
        }

        cible.localPosition = positionInitiale;
        cible.localScale = echelleInitiale;
        couleur.a = 1f;
        sprite.color = couleur;

        bougieCible.SetActive(false);
    }
}
