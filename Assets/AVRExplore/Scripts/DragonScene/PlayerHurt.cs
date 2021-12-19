using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHurt : MonoBehaviour
{
      public HandleManager leftHandle;

      public Image maskImage;
      public bool healing = true;

      float hurt = 0;

      private void Start()
      {
            healing = false;
      }

      private void Update()
      {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                  StartCoroutine(Hurt());
            }
            if (hurt <= 0)
            {
                  hurt = 0;
                  return;
            }

            if (healing)
            {
                  hurt -= 0.8f;
                  maskImage.color = new Color(200 / 255f, 0, 0, hurt / 255f);
            }
      }

      public IEnumerator Hurt()
      {
            healing = false;

            maskImage.color = new Color(200 / 255f, 0, 0, 30 / 255f);
            int temp = 0;
            for (int i = 20; i <= 150; i += 2)
            {
                  yield return new WaitForEndOfFrame();
                  maskImage.color = new Color(200 / 255f, 0, 0, i / 255f);
                  temp = i;
            }
            hurt = temp;

            healing = true;
      }

      private void OnTriggerEnter(Collider other)
      {
            if(other.tag == "Weapon")
            {
                  StartCoroutine(Hurt());
                  StartCoroutine(leftHandle.ShakeObj());
            }
      }
}