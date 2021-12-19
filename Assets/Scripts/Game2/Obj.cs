using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ColorType
{
      Red,
      Green,
      Blue
}

public class Obj : MonoBehaviour
{
      public string tips = "";
      [Space(20)]
      public ColorType colorType;
      public bool isDone = false;

      private void OnTriggerEnter(Collider other)
      {
            if (other.name == colorType.ToString())
            {
                  isDone = true;
                  GameManager.Instance.ShowTips(tips, other.gameObject.transform.position + new Vector3(0,2,0));
            }
            else
            {
                  GameManager.Instance.ShowTips("扔错了你", GameObject.Find("ObjPos").transform.position);
            }
            Destroy(gameObject);

      }

      private void OnDestroy()
      {
            if (isDone)
            {
                  GameManager.Instance.UpdateScore(1);
            }
            else
            {
                  GameManager.Instance.UpdateScore(-1);
            }
      }
}
