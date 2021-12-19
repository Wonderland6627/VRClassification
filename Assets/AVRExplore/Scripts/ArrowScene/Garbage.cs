using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Garbage : MonoBehaviour
{
    public string garbageName = "";
    public GarbageType garbageType;

    public float effectY;

    private void Awake()
    {
        switch (garbageType)
        {
            case GarbageType.RecyclableWaste:
                effectY = 215;
                break;
            case GarbageType.HouseholdFoodWaste:
                effectY = 190;
                break;
            case GarbageType.HazardousWaste:
                effectY = 165;
                break;
            case GarbageType.ResidualWaste:
                effectY = 140;
                break;
        }
    }
}