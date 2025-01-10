using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwitching : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] weapons;
    [Header("Settings")]
    [SerializeField] private float switchTime;

    private int selectedWeapon;
    private void Start()
    {
        PlayerController.switchWeaponInput += SwitchWeapon;
        SetWeapon();
        Select(selectedWeapon);
    }

    private void SwitchWeapon(InputValue weaponChange)
    {
        float input = weaponChange.Get<float>();
        int previousWeapon = selectedWeapon;

        selectedWeapon = (int)input - 1;         // Adjust the input to be 0-based because the weapon array is 0-based

        if (previousWeapon != selectedWeapon)
            Select(selectedWeapon);
        else
            return;
    }

    private void SetWeapon()
    {
        weapons = new Transform[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            weapons[i] = transform.GetChild(i);
        }
    }

    private void Select(int weaponIndex)
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].gameObject.SetActive(i == weaponIndex);
        }
        StartCoroutine(SwitchDelay());
    }

    private IEnumerator SwitchDelay()
    {
        yield return new WaitForSeconds(switchTime);
    }

}
