
using UnityEngine;
using TMPro;
using System.Collections;

public class TimerManager : MonoBehaviour
{
    public TextMeshPro txt_Timer;

    private Coroutine timerCoroutine;
    private float tempsEcoule = 0f;

    public void LancerTimer()
    {
        if (timerCoroutine == null)
            timerCoroutine = StartCoroutine(Timer_Coroutine());
    }

    private IEnumerator Timer_Coroutine()
    {
        while (true)
        {
            int totalMinutes = Mathf.FloorToInt(tempsEcoule / 60f);
            int heures = totalMinutes / 60;
            int minutes = totalMinutes % 60;

            if (heures > 0)
            {
                txt_Timer.text = $"{heures:0} h {minutes:00}";
            }
            else
            {
                txt_Timer.text = $"{minutes:0} min ";
            }


                yield return new WaitForSeconds(1f);
            tempsEcoule += 1f;
        }
    }

    public void ArreterTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }
}
