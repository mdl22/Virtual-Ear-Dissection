using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ClickOnArea : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI hitPointLocalSpacePosition;

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!EventSystem.current.IsPointerOverGameObject() &&
                Physics.Raycast(ray, out RaycastHit hit))
            {
                hitPointLocalSpacePosition.text = "Coords: " +
                    transform.InverseTransformPoint(hit.point).ToString();
            }
        }
    }
}
