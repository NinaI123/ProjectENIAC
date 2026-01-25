using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickTest : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log("Test cube clicked!");
    }

    private void OnMouseEnter()
    {
        Debug.Log("Hovering over test cube");
    }
}
