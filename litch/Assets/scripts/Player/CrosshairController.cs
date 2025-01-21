using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    [SerializeField] private GameObject crosshair;

    public void SetCrosshairActive(bool isActive) => crosshair.SetActive(isActive);
}
