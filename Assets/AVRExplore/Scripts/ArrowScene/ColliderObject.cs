using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class ColliderObject : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Arrow")
        {
            print(gameObject.name);
            GameObject arrow = collision.gameObject;
            arrow.transform.SetParent(transform);
            Destroy(arrow.GetComponent<Arrow>());
            Destroy(arrow.GetComponent<Rigidbody>());
        }
    }
}
