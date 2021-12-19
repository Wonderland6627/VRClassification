using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResUIManager : MonoBehaviour
{
      private static ResUIManager _instance;

      public Text gestureName;

      public Text gestipsText;
      public bool gesType = false;//手势检测状态
      public Text rubbishCount;

      public static ResUIManager Instance
      {
            get
            {
                  return _instance;
            }

            set
            {
                  _instance = value;
            }
      }

      private void Awake()
      {
            _instance = this;
      }
      
      public void ChangeGestureTipsText()
      {
            if (gesType)
            {
                  gestipsText.text = "超能力：激活";
            }
            else
            {
                  gestipsText.text = "超能力：抑制";
            }
      }

      public IEnumerator ShowGestureName(string name)
      {
            gestureName.text = name;
            yield return new WaitForSeconds(1);
            gestureName.text = "";
      }

      public void AddRubbishCount(int count)
      {
            rubbishCount.text = "回收垃圾数：" + count;
      }
}