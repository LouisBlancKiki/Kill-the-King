
using UnityEngine;
using System.Collections;

public class AnimationCarteManager : MonoBehaviour
{
    [Header("<b><color=#FFDC99>MANAGER</color></b>")]
    public GameManager GM;

    [Header("<b><color=#FFDC99>-----DECAPITATION-----</color></b>")]
    [Header("<b><color=#FFDC99>IMAGE MASK</color></b>")]
    public Sprite imageMask_A;
    public Sprite imageMask_B;

    [Header("<b><color=#FFDC99>ANIMATION - PHASE 1 : GLISSEMENT</color></b>")]
    public float angleGlissement;
    public float dureeGlissement;

    [Header("<b><color=#FFDC99>ANIMATION - PHASE 2 : CHUTE</color></b>")]
    public float dureeChute;
    public float distanceChute;
    public float rotationPartieA;
    public float rotationPartieB;

    public void DecapiterCarte(GameObject carte)
    {
        if (carte == null) return;

        if (imageMask_A == null || imageMask_B == null)
        {
            Debug.LogError("Les deux images de mask doivent être assignés dans l'Inspector.");
            return;
        }

        GameObject morceauCarte_A = Instantiate(carte, carte.transform.parent);
        GameObject morceauCarte_B = Instantiate(carte, carte.transform.parent);
        morceauCarte_A.name = "Carte_Partie_A";
        morceauCarte_B.name = "Carte_Partie_B";

        morceauCarte_A.transform.SetPositionAndRotation(carte.transform.position, carte.transform.rotation);
        morceauCarte_B.transform.SetPositionAndRotation(carte.transform.position, carte.transform.rotation);

        morceauCarte_A.transform.localScale = carte.transform.localScale;
        morceauCarte_B.transform.localScale = carte.transform.localScale;

        SpriteRenderer srCarte = carte.GetComponent<SpriteRenderer>();
        float largeurCarte = srCarte.bounds.size.x;

        CreerMask(morceauCarte_A, imageMask_A, 1);
        CreerMask(morceauCarte_B, imageMask_B, 0);

        carte.SetActive(false);

        StartCoroutine(AnimerChute_Coroutine(morceauCarte_A, morceauCarte_B, largeurCarte));
        
    }

    private void CreerMask(GameObject morceauCarteCible, Sprite spriteMasque, int index)
    {
        GameObject objetMask = new GameObject("SpriteMask");
        objetMask.transform.SetParent(morceauCarteCible.transform, false);

        SpriteMask mask = objetMask.AddComponent<SpriteMask>();
        mask.sprite = spriteMasque;
        mask.isCustomRangeActive = true;
        mask.frontSortingLayerID = SortingLayer.NameToID("PremierPlan");
        mask.backSortingLayerID = SortingLayer.NameToID("PremierPlan");
        mask.frontSortingOrder = index;
        mask.backSortingOrder = index-1;

        foreach (SpriteRenderer srCible in morceauCarteCible.GetComponentsInChildren<SpriteRenderer>())
        {
            srCible.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            srCible.sortingLayerName = "PremierPlan";
            srCible.sortingOrder = index;
        }
    }

    private IEnumerator AnimerChute_Coroutine(GameObject morceauA, GameObject morceauB, float largeurCarte)
    {
        // PHASE 1 : GLISSEMENT DIAGONAL DE LA PARTIE A

        Vector3 departA = morceauA.transform.position;

        float angle = angleGlissement * Mathf.Deg2Rad;

        Vector3 directionGlissement = new Vector3(-Mathf.Cos(angle), -Mathf.Sin(angle), 0);
        Vector3 destinationA = departA + directionGlissement * largeurCarte * 1.5f;

        float temps = 0f;

        while (temps < dureeGlissement)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Pow(Mathf.Clamp01(temps / dureeGlissement), 2.5f);

            morceauA.transform.position = Vector3.Lerp(departA, destinationA, progression);

            yield return null;
        }

        // PHASE 2 : CHUTE DES DEUX MORCEAUX

        Vector3 departChuteA = morceauA.transform.position;
        Vector3 departChuteB = morceauB.transform.position;

        Quaternion rotationDepartA = morceauA.transform.rotation;
        Quaternion rotationDepartB = morceauB.transform.rotation;

        temps = 0f;

        while (temps < dureeChute)
        {
            temps += Time.deltaTime;
            float progression_A = Mathf.Clamp01(temps / dureeChute);
            float progression_B = Mathf.Pow(Mathf.Clamp01(temps / dureeChute), 1.5f);

            morceauA.transform.position = departChuteA + new Vector3(-distanceChute * 0.5f, -distanceChute, 0) * progression_A;
            morceauB.transform.position = departChuteB + Vector3.down * distanceChute * progression_B;

            morceauA.transform.rotation = rotationDepartA * Quaternion.Euler(0, 0, rotationPartieA * progression_A);
            morceauB.transform.rotation = rotationDepartB * Quaternion.Euler(0, 0, -rotationPartieB * progression_B);

            yield return null;
        }

        Destroy(morceauA);
        Destroy(morceauB);
    }
}
