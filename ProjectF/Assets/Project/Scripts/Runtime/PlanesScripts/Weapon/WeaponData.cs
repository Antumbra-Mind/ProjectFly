using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Weapon Data", fileName = "New Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public GameObject prefab;

    [Tooltip("The offset of the weapon from the mount point.")]
    [SerializeField] public Vector3 mountOffset;
    [SerializeField] public float scale = 1f;

    public WeaponType Type;

    public GameObject GetPrefab()
    {
        return prefab;
    }
}
