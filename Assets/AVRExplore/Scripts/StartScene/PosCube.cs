using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PosCube : MonoBehaviour
{
      public static bool isReady = false;

      private void OnTriggerEnter(Collider other)
      {
            if(other.name == "Book")
            {
                  isReady = true;
            }
      }

      private void OnTriggerExit(Collider other)
      {
            if (other.name == "Book")
            {
                  isReady = false;
            }
      }
}
