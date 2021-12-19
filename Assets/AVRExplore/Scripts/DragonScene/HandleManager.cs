using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandleManager : MonoBehaviour
{
      SteamVR_TrackedObject trackedObject;
      SteamVR_Controller.Device device;

      PlayerGestureManager playerGestureManager;

      public Animator bookAnim;

      private void Start()
      {
            trackedObject = GetComponent<SteamVR_TrackedObject>();
            playerGestureManager = FindObjectOfType<PlayerGestureManager>();
      }

      private void Update()
      {
            device = SteamVR_Controller.Input((int)trackedObject.index);

            if (device.GetPressDown(SteamVR_Controller.ButtonMask.ApplicationMenu) && playerGestureManager.canGesture)
            {
                  ResUIManager.Instance.gesType = !ResUIManager.Instance.gesType;
                  if (ResUIManager.Instance.gesType)
                  {
                        playerGestureManager.StartDetect();
                  }
                  else
                  {
                        playerGestureManager.StopDetect();
                  }
                  ResUIManager.Instance.ChangeGestureTipsText();
            }
      }

      public IEnumerator ShakeObj()
      {
            bookAnim.SetTrigger("Shake");
            device = SteamVR_Controller.Input((int)trackedObject.index);
            for (int i = 0; i < 20; i++)
            {
                  yield return new WaitForEndOfFrame();
                  device.TriggerHapticPulse(2000);
            }
      }
}
