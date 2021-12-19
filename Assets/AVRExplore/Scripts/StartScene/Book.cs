using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using HTC.UnityPlugin.Vive;
using System;

public class Book : MonoBehaviour
{
      public Transform startBookPos;
      public Transform targetBookPos;

      private void Start()
      {
            targetBookPos.GetChild(0).gameObject.SetActive(false);
      }

      public void OnDropBook()
      {
            if (PosCube.isReady)
            {
                  transform.position = targetBookPos.position;
                  transform.SetParent(targetBookPos);
                  transform.localRotation = Quaternion.Euler(Vector3.zero);
                  GetComponent<BasicGrabbable>().enabled = false;
                  targetBookPos.GetChild(0).gameObject.SetActive(true);
                  Invoke("Hide", 6.73f);
            }
            else
            {
                  transform.position = startBookPos.position;
                  transform.SetParent(startBookPos);
                  transform.localRotation = Quaternion.Euler(Vector3.zero);
            }
      }

      void Hide()
      {
            targetBookPos.GetChild(0).localScale = Vector3.zero;
            SceneManager.LoadScene(1);
      }
}