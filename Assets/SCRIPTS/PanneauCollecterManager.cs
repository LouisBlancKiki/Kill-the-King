using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanneauCollecterManager : MonoBehaviour
{
    // REFERENCES
    [Header("<b><color=#FFDC99>REFERENCES</color></b>")]
    public GameObject panneauCollecter;
    public GameObject etoile;
    public Transform positionCarteCollectee;

    [Space(10)]

    // ANIMATION
    [Header("<b><color=#FFDC99>ANIMATION</color></b>")]
    public float vitesseRotation;
    public float dureeApparition;
    public float dureeDisparition;


    void Start()
    {
        panneauCollecter.SetActive(false);
        positionCarteCollectee = etoile.transform;
    }

    public void AfficherPanneauCollecter()
    {
        panneauCollecter.SetActive(true);
        StartCoroutine(Apparition_PanneauCollecter_Coroutine());
    }

    private IEnumerator Apparition_PanneauCollecter_Coroutine()
    {
        SpriteRenderer sr = etoile.GetComponent<SpriteRenderer>();

        float temps = 0f;
        
        Vector3 echelleOriginale = Vector3.one;
        Color couleurOriginale = sr.color;

        etoile.transform.localScale = Vector3.zero;
        etoile.transform.localRotation = Quaternion.identity;
        sr.color = new Color(couleurOriginale.r, couleurOriginale.g, couleurOriginale.b, 0f);
        etoile.SetActive(true);

        // APPARITION ET ROTATION
        while (temps < dureeApparition)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeApparition);

            // Transparence
            sr.color = new Color(couleurOriginale.r, couleurOriginale.g, couleurOriginale.b, progression);

            // Agrandissement
            etoile.transform.localScale = echelleOriginale * progression;

            // Rotation horaire continue
            etoile.transform.Rotate(0f, 0f, -vitesseRotation * Time.deltaTime);

            yield return null;
        }

        etoile.transform.localScale = echelleOriginale;

        // ROTATION PERMANENTE
        while (true)
        {
            etoile.transform.Rotate(0f, 0f, -vitesseRotation * Time.deltaTime);
            yield return null;
        }
    }

    public void MasquerPanneauCollecter()
    {
        StartCoroutine(Disparition_PanneauCollecter_Coroutine());
    }

    private IEnumerator Disparition_PanneauCollecter_Coroutine()
    {
        SpriteRenderer sr = etoile.GetComponent<SpriteRenderer>();

        float temps = 0f;
        
        Vector3 echelleDepart = etoile.transform.localScale;
        Vector3 echelleArrivee = echelleDepart * 2f;
        Color couleurOriginale = sr.color;

        while (temps < dureeDisparition)
        {
            temps += Time.deltaTime;
            float progression = Mathf.Clamp01(temps / dureeDisparition);

            // Rétrécissement
            etoile.transform.localScale = Vector3.Lerp(echelleDepart, echelleArrivee, progression);

            // Fondu de transparence
            sr.color = new Color(couleurOriginale.r, couleurOriginale.g, couleurOriginale.b, 1f - progression);

            // Rotation horaire continue
            etoile.transform.Rotate(0f, 0f, -vitesseRotation * Time.deltaTime);

            yield return null;
        }

        etoile.transform.localScale = Vector3.zero;
        sr.color = new Color(couleurOriginale.r, couleurOriginale.g, couleurOriginale.b, 0f);
        etoile.SetActive(false);
        
        panneauCollecter.SetActive(false);
    }
}
