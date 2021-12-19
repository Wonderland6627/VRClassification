using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Edwon.VR;
using Edwon.VR.Gesture;

public class GesManager : MonoBehaviour
{
      public VRGestureSettings gestureSettings;
      public VRGestureRig gestureRig;

      public bool tiga = true;

      string gestureName = "";

      [Space(10)]
      public Transform cameraRig;
      public Transform leftObj;
      public Transform rightObj;
      public Transform headObj;

      [Space(10)]
      public GameObject effectZaipeiliao;
      [Space(10)]
      public GameObject effectGuangBo;

	// Use this for initialization
	void Start ()
      {
            gestureSettings = Utils.GetGestureSettings();
            gestureRig = VRGestureRig.GetPlayerRig(gestureSettings.playerID);
            
	}

      private void GestureRecognizer_GestureDetectedEvent(string gestureName, double confidence, Handedness hand, bool isDouble = false)
      {
            this.gestureName = gestureName;
            if(gestureName == "Bianshen")
            {
                  StartCoroutine(Bianshen());
                  print("1");
            }
            if (gestureName == "Zaipeiliao")
            {
                  Zaipeiliao();
                  print("2");
            }
            if(gestureName == "GuangBo")
            {
                  GuangBo();
                  print("3");
            }
            StartCoroutine(ResUIManager.Instance.ShowGestureName(gestureName));
            print(this.gestureName);
            this.gestureName = "";
      }

      IEnumerator Bianshen()
      {
            for(float i = 1; i < 52; i += 0.5f)
            {
                  yield return new WaitForEndOfFrame();
                  cameraRig.localScale = new Vector3(i, i, i);
            }
      }

      void Zaipeiliao()
      {
            GameObject guangxian = Instantiate(effectZaipeiliao);
            guangxian.transform.SetParent(rightObj);
            guangxian.transform.localPosition = Vector3.zero + new Vector3(0,0,-0.23f);
            guangxian.transform.localRotation = Quaternion.Euler(new Vector3(-90,0,0));
            //guangxian.transform.GetChild(0).localScale = Vector3.one;
            Destroy(guangxian, 5f);
      }

      public void GuangBo()
      {
            GameObject guangbo = Instantiate(effectGuangBo);
            guangbo.transform.SetParent(headObj);
            guangbo.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, -90));
            guangbo.transform.localPosition = Vector3.zero + new Vector3(0,-0.3f, 0);
            guangbo.transform.localScale = Vector3.one;
            guangbo.transform.SetParent(null);
            Destroy(guangbo, 5);
      }

      public void StartDetect()
      {
            gestureRig.displayGestureTrail = false;
            gestureRig.BeginDetect();
            GestureRecognizer.GestureDetectedEvent += GestureRecognizer_GestureDetectedEvent;
      }

      public void StopDetect()
      {
            gestureRig.displayGestureTrail = false;
            GestureRecognizer.GestureDetectedEvent -= GestureRecognizer_GestureDetectedEvent;
      }

      private void OnDestroy()
      {
            StopDetect();
      }
}
