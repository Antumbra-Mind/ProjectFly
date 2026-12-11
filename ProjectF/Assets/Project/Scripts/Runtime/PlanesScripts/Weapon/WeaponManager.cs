using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField]
    private WeaponSlot[] slots;

    public GameObject GetWeaponPrefab(int slotIndex)
    {
        return slots[slotIndex].CurrentWeapon.GetPrefab();
    }

    public void ReleaseSlot(int slotIndex)
    {
        if(slotIndex < 0 || slotIndex >= slots.Length)
        {
            Debug.LogError($"Invalid slot index: {slotIndex}. Must be between 0 and {slots.Length - 1}.");
            return;
        }
        slots[slotIndex].RemoveWeapon();
    }

    public void EquipWeapon(int slotIndex, WeaponData weaponData)
    {
        if(slotIndex < 0 || slotIndex >= slots.Length)
        {
            Debug.LogError($"Invalid slot index: {slotIndex}. Must be between 0 and {slots.Length - 1}.");
            return;
        }
        slots[slotIndex].EquipWeapon(weaponData);
    }
}