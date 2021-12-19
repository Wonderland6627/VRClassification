using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class DragonPatrol : MonoBehaviour
{
      bool isFocus = false;
      bool canSave = true;

      public Transform Player;

      public Transform center;
      private Animator anim;

      private Quaternion euler;

      void Start()
      {
            anim = GetComponent<Animator>();
            anim.SetBool("Walk", true);
      }

      private void Update()
      {
            if (!isFocus)
            {
                  transform.RotateAround(center.position, Vector3.down, 0.15f);
            }
            else
            {
                  Vector3 pos = Player.transform.position;
                  pos.y = transform.position.y;
                  transform.LookAt(pos + new Vector3(0.5f, 0, 0));
            }

      }

      void SaveEuler(Quaternion euler)
      {
            this.euler = euler;
      }

      private void OnTriggerEnter(Collider other)
      {
            if (other.tag == "Hand")
            {
                  isFocus = true;
                  if (canSave)
                  {
                        SaveEuler(transform.localRotation);
                        canSave = false;
                  }
                  ClearAnim();
                  anim.SetBool("Attack", true);
            }
      }

      private void OnTriggerExit(Collider other)
      {
            if (other.tag == "Hand")
            {
                  Invoke("RePartol", 3.5f);
            }
      }

      void ClearAnim()
      {
            anim.SetBool("Walk", false);
            anim.SetBool("Attack", false);
      }

      void RePartol()
      {
            isFocus = false;
            transform.localRotation = euler;
            canSave = true;
            ClearAnim();
            anim.SetBool("Walk", true);
      }
}

