using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuperBook : MonoBehaviour
{
      static int count = 0;

      PlayerGestureManager gestureManager;
      Animator anim;

      private void Start()
      {
            gestureManager = FindObjectOfType<PlayerGestureManager>();
            anim = transform.GetChild(0).GetComponent<Animator>();
      }

      private void OnTriggerEnter(Collider other)
      {
            if (other.tag == "Rubbish")
            {
                  Destroy(other.gameObject);
                  count++;
                  ResUIManager.Instance.AddRubbishCount(count);
                  if (count == 5)
                  {
                        anim.SetBool("Show", true);
                        gestureManager.canGesture = true;
                  }
            }
      }

}