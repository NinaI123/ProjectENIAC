using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickRaycaster : MonoBehaviour
{
    public Camera playerCamera;
    public float maxDistance = 10f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) //the left mouse button
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            {
                Debug.Log("Hit: " + hit.collider.gameObject.name);

                var pulse = hit.collider.GetComponent<PulseButton>();
                if (pulse != null) pulse.TriggerPulse();

                var reset = hit.collider.GetComponent<ResetButton>();
                if (reset != null) reset.TriggerReset();
            }
        }
    }
}
