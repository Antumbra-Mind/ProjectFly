## WeaponData
ScriptableObject that holds the data for a weapon, including its type, prefab, mount offset.

## WeaponType
Enum that defines the type of weapon, such as Missile, Bomb, or Gun.

### WeaponSlot
Describes a slot on the plane where a weapon can be mounted. It holds the allowed weapon types, the mount point, 
and the current weapon data. It also provides methods to equip and remove weapons.
Methods: ```C# EquipWeapon(WeaponData), RemoveWeapon()```

### WeaponManager
Save the current weapon data for each weapon slot and provides methods to equip weapons to specific slots.
Methods: ```C# ReleaseSlot(int slotIndex), EquipWeapon(int slotIndex, WeaponData weaponData)
GetWeaponPrefab(int slotIndex) // Get the prefab of the weapon in the specified slot.```
