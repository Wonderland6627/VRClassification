using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SmallDragon : MonoBehaviour
{
      private void Start()
      {
            Invoke("NextLevel", 5f);
      }

      void NextLevel()
      {
            SceneManager.LoadScene(2);
      }
}