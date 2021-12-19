using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GarbageLaji : MonoBehaviour
{
      public Text tips;

      private void OnTriggerEnter(Collider other)
      {
            if(other.tag == "Cola")
            {
                  tips.text = "正确";
                  Destroy(gameObject, 3f);
            }
      }

}
