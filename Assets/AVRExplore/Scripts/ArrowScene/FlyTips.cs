using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlyTips : MonoBehaviour
{
    public Text tipsText;

    public void UpdateFlyTips(string tips)
    {
        tipsText.text = tips;
    }

    public void UpdateFlyPos(int z)
    {
        transform.position = new Vector3(30, 20, z);
    }
}
