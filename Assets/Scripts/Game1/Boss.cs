using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
      public int hp = 100;
      public Slider hpSlider;
      public Text tips;

      private void OnCollisionEnter(Collision collision)
      {
            if (collision.gameObject.tag == "Arrow")
            {
                  if (hp <= 0)
                  {
                        return;
                  }
                  hp -= 10;
                  hpSlider.value = hp;
                  if (hp < 5)
                  {
                        BossDefeat();
                  }
            }
      }

      public void Tips(bool boolean)
      {
            tips.gameObject.SetActive(boolean);
      }

      void BossDefeat()
      {
            StartCoroutine(Small());
      }

      IEnumerator Small()
      {
            for(float i = 1; i > 0.2f; i -= 0.2f)
            {
                  transform.localScale = new Vector3(i, i, i);
                  yield return new WaitForSeconds(0.5f);
            }
      }
}
