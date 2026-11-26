using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CylinderScript : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
        transform.Rotate(new Vector3(0, -150f * Input.GetAxis("Mouse X") * Time.deltaTime, 0));
        /* foreach (Touch finger in Input.touches)
        {
            if (finger.phase == TouchPhase.Moved)
            {
                transform.Rotate(0, -finger.deltaPosition.x * 10f * Time.deltaTime, 0);
            }
        } */
    }
}
