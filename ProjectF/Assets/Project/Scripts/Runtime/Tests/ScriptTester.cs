using UnityEngine;
using System.Threading;
using System.Threading.Tasks;
using NaughtyAttributes;

public class ScriptTester : MonoBehaviour
{
    public HangarDoorsAnimations hangarDoorsAnimations;

    public void Awake()
    {
        if (hangarDoorsAnimations == null)
        {
            hangarDoorsAnimations = GetComponent<HangarDoorsAnimations>();
        }
    }

    [Button]
    public async Task PlayHangarDoorsOpen()
    {
        if (hangarDoorsAnimations != null)
        {
            await hangarDoorsAnimations.OpenAsync(3f, OnHalfOpened);
        }
    }

    private void OnHalfOpened()
    {
        Debug.Log("Doors are half opened.");
    }
}
