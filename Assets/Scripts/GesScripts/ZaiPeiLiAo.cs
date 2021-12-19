using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZaiPeiLiAo : MonoBehaviour {

      private void OnTriggerEnter(Collider other)
      {
            Destroy(other.gameObject);
      }
}
