using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HTC.UnityPlugin.Vive;

public class Rubbish : MonoBehaviour
{
      public GameObject superBook;

      private void Start()
      {
            GetComponent<BasicGrabbable>().afterGrabberGrabbed += Rubbish_afterGrabberGrabbed;
            GetComponent<BasicGrabbable>().onGrabberDrop += Rubbish_onGrabberDrop;
      }

      private void Rubbish_onGrabberDrop()
      {
            superBook.GetComponent<Collider>().enabled = false;
      }

      private void Rubbish_afterGrabberGrabbed()
      {
            superBook.GetComponent<Collider>().enabled = true;
      }
}
