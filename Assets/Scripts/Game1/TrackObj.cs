using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

public class TrackObj : MonoBehaviour
{
      SteamVR_TrackedObject trackedObject;
      SteamVR_Controller.Device device;

      private void Start()
      {
            trackedObject = GetComponent<SteamVR_TrackedObject>();
            device = SteamVR_Controller.Input((int)trackedObject.index);
      }

      private void Update()
      {
            if (device.GetPressDown(SteamVR_Controller.ButtonMask.ApplicationMenu))
            {
                  print("k_EButton_ApplicationMenu");
            }
            if (device.GetTouchDown(SteamVR_Controller.ButtonMask.Trigger))
            {
                  print("trigger");
            }
      }
}
