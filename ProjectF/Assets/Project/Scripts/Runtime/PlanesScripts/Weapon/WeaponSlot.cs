
using UnityEngine;
using System;

public class WeaponSlot : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private WeaponType[] allowedTypes;
    [SerializeField] private Transform mountPoint;
    [SerializeField] private bool isLeftCorner;

    [Header("Initial Weapon")]
    [SerializeField] private WeaponData currentWeapon;

    public WeaponData CurrentWeapon => currentWeapon;

    private GameObject weaponInstance;

    public event Action<WeaponData> WeaponEquipped;

    public void Awake()
    {
        Initialize();
    }

    /// <summary>
    /// Equips the current weapon, if one is selected.
    /// </summary>
    public void Initialize()
    {
        if (currentWeapon != null)
        {
            EquipWeapon(currentWeapon);
        }
    }

    /// <summary>
    /// Equips the specified weapon. Remove the current weapon if any, and instantiate the new weapon at the mount point.
    /// </summary>
    /// <param name="weaponData">The weapon data to equip.</param>
    /// <returns>true if the weapon was equipped; otherwise, false if the weapon data is invalid or the weapon type is not
    /// allowed.</returns>
    public bool EquipWeapon(WeaponData weaponData)
    {
        if (weaponData == null || weaponData.prefab == null)
        {
            Debug.LogError("Invalid weapon data.", this);
            return false;
        }

        if (!Array.Exists(allowedTypes,
            type => type == weaponData.Type))
        {
            Debug.LogWarning(
                $"Weapon {weaponData.weaponName} is not allowed in {name}.",
                this);
            return false;
        }

        RemoveWeapon();

        currentWeapon = weaponData;
        CreateWeaponInstance();

        WeaponEquipped?.Invoke(currentWeapon);

        Debug.Log($"Equipped {weaponData.weaponName} in {name}");

        return true;
    }

    /// <summary>
    /// Creates and configures a weapon instance at the mount point.
    /// </summary>
    private void CreateWeaponInstance()
    {
        weaponInstance = Instantiate(
            currentWeapon.prefab,
            mountPoint
        );

        weaponInstance.transform.localPosition = currentWeapon.mountOffset * (isLeftCorner ? -1 : 1);
        weaponInstance.transform.localRotation = Quaternion.identity;
        weaponInstance.transform.localScale = Vector3.one * currentWeapon.scale;
    }

    public void RemoveWeapon()
    {
        if (weaponInstance != null)
        {
            Destroy(weaponInstance);
            weaponInstance = null;
        }

        currentWeapon = null;
    }
}
