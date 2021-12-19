using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Edwon.VR;
using Edwon.VR.Gesture;

public class PlayerGestureManager : MonoBehaviour
{
      public GameObject superBook;

      public VRGestureSettings gestureSettings;
      public VRGestureRig gestureRig;

      public bool canGesture = false;

      string gestureName = "";

      [Space(10)]
      public Transform cameraRig;
      public Transform leftObj;
      public Transform rightObj;
      public Transform headObj;

      [Space(10)]
      public GameObject effectGuangBo;

      int count = 0;

      // Use this for initialization
      void Start()
      {
            gestureSettings = Utils.GetGestureSettings();
            gestureRig = VRGestureRig.GetPlayerRig(gestureSettings.playerID);
      }

      private void GestureRecognizer_GestureDetectedEvent(string gestureName, double confidence, Handedness hand, bool isDouble = false)
      {
            this.gestureName = gestureName;
            if (gestureName == "GuangBo")
            {
                  Chaojiwudijiguangyunshipao();
                  print("3");
            }
            count++;
            if(count == 1)
            {
                  superBook.transform.GetChild(0).gameObject.SetActive(false);
            }
            StartCoroutine(ResUIManager.Instance.ShowGestureName(gestureName));
            print(this.gestureName);
            this.gestureName = "";
      }

      public void Chaojiwudijiguangyunshipao()
      {
            GameObject guangbo = Instantiate(effectGuangBo);
            guangbo.transform.SetParent(headObj);
            guangbo.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, -90));
            guangbo.transform.localPosition = Vector3.zero + new Vector3(0, -0.3f, 0);
            guangbo.transform.localScale = Vector3.one;
            guangbo.transform.SetParent(null);
            Destroy(guangbo, 5);
      }

      public void StartDetect()
      {
            gestureRig.displayGestureTrail = true;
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