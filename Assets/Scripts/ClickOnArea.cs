using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ClickOnArea : MonoBehaviour
{
    [SerializeField] GameObject modelsParent;

    void Start()
    {
        
    }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        bool isNotOverUI = !EventSystem.current.IsPointerOverGameObject();
        if (isNotOverUI && Physics.Raycast(ray, out RaycastHit hit))
        {
            Debug.Log((hit.textureCoord.x, hit.textureCoord.y));
            foreach (Transform child in transform)
            {
                //Texture text2D =
                //    child.gameObject.GetComponent<Renderer>().material.mainTexture;
            }
            //Color32 pixelColour = mask.GetPixel((int) (hit.textureCoord.x * mask.width),
            //    (int) (hit.textureCoord.y * mask.height));
        }
    }
}
