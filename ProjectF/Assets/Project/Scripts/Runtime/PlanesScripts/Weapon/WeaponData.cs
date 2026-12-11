using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Weapon Data", fileName = "New Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public GameObject prefab;

    public WeaponType Type;

    public GameObject GetPrefab()
    {
        return prefab;
    }
}
