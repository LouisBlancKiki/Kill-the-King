using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Canon : MonoBehaviour
{
    public bool estEnraye = false;

    public void Enrayer()
    {
        estEnraye = true;
    }

    public void Reparer()
    {
        estEnraye = false;
    }

    public bool PeutTirer()
    {
        return !estEnraye;
    }
}
