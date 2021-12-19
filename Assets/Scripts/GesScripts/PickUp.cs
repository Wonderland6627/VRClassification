using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour {

      SteamVR_TrackedObject trackedObject;
      SteamVR_Controller.Device device;

      GesManager gesManager;

      private void Start()
      {
            trackedObject = GetComponent<SteamVR_TrackedObject>();
            gesManager = FindObjectOfType<GesManager>();
      }

      private void Update()
      {
            device = SteamVR_Controller.Input((int)trackedObject.index);

            if (device.GetPressDown(SteamVR_Controller.ButtonMask.ApplicationMenu))
            {
                  ResUIManager.Instance.gesType = !ResUIManager.Instance.gesType;
                  if (ResUIManager.Instance.gesType)
                  {
                        gesManager.StartDetect();
                  }
                  else
                  {
                        gesManager.StopDetect();
                  }
                  ResUIManager.Instance.ChangeGestureTipsText();
            }
            if (device.GetPressDown(SteamVR_Controller.ButtonMask.Grip))
            {
                  gesManager.GuangBo();
            }
      }

      private void OnTriggerStay(Collider collider)//给手柄Model添加触发器  trackobj添加刚体和this
      {
            device = SteamVR_Controller.Input((int)trackedObject.index);

            if (device.GetTouch(SteamVR_Controller.ButtonMask.Trigger))
            {
                  collider.attachedRigidbody.isKinematic = true;
                  collider.gameObject.transform.SetParent(transform);
                  print("1");
            }
            if (device.GetTouchUp(SteamVR_Controller.ButtonMask.Trigger))
            {
                  collider.attachedRigidbody.isKinematic = false;
                  collider.gameObject.transform.SetParent(null);
                  print("2");
                  TossObject(collider.attachedRigidbody);
            }
      }

      void TossObject(Rigidbody rigidbody)
      {
            Transform origin = trackedObject.origin ? trackedObject.origin : trackedObject.transform.parent;

            if(origin!= null)
            {
                  rigidbody.velocity = origin.TransformVector(device.velocity);
                  rigidbody.angularVelocity = origin.TransformVector(device.angularVelocity);
            }
            else
            {
                  rigidbody.velocity = device.velocity;
                  rigidbody.angularVelocity = device.angularVelocity;
            }
      }
}
