using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBoom : MonoBehaviour
{

      private void OnTriggerEnter(Collider other)
      {
            if (other.tag == "Enemy")
            {
                  other.GetComponent<EnemyAI>().Dead();
                  print(1);
            }
      }
}
