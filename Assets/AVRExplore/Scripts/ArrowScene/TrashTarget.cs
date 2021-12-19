using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TrashTarget : MonoBehaviour
{
    public GarbageType garbageType;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Arrow")
        {
            if (ClassificationManager.Instance.CheckAnswer(garbageType))
            {
                ClassificationManager.Instance.Right();
                print("zhengque");
            }
            else
            {
                ClassificationManager.Instance.Wrong();
                print("cuowu");
            }
        }
    }
}
