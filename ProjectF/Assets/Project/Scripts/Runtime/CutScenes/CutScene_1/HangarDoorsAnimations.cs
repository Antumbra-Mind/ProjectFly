using System;
using System.Threading.Tasks;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using System.Threading;

public class HangarDoorsAnimations : MonoBehaviour
{
    public enum DoorState
    {
        Closed,
        Opening,
        Opened,
        Closing
    }

    [Header("Animator Settings")]
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private string openTriggerName = "Doors_open";

    public DoorState CurrentDoorState { get; private set; } = DoorState.Closed;
    public float OpenProgress { get; private set; } = 0f;

    private void Awake()
    {
        if (doorAnimator == null)
        {
            doorAnimator = GetComponent<Animator>();
        }
    }


    public void SetClosedInstantly()
    {
        SetNormalizedProgress(0f);
        CurrentDoorState = DoorState.Closed;
    }

    public void SetOpenedInstantly()
    {
        SetNormalizedProgress(1f);
        CurrentDoorState = DoorState.Opened;
    }

    /// <summary>
    /// Opens the door smoothly over a specified duration (in seconds). 
    /// Returns a completion Task and invokes onHalfOpened at exactly the 50% mark.
    /// </summary>
    /// <param name="progress"></param>
    public async Task OpenAsync(float duration, Action onHalfOpened = null, CancellationToken ct = default)
    {
        if (doorAnimator == null) return;

        if (duration <= 0f)
        {
            SetOpenedInstantly();
            onHalfOpened?.Invoke();
            return;
        }

        CurrentDoorState = DoorState.Opening;
        float elapsed = 0f;
        bool halfOpenedInvoked = false;

        doorAnimator.speed = 0f; // Pause the animator to control it manually

        while (elapsed < duration)
        {
            if (ct.IsCancellationRequested)
            {
                SetClosedInstantly();
                return;
            }

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            OpenProgress = progress;

            doorAnimator.Play(openTriggerName, 0, OpenProgress);

            if (!halfOpenedInvoked && OpenProgress >= 0.5f)
            {
                halfOpenedInvoked = true;
                onHalfOpened?.Invoke();
            }

            await Task.Yield(); // Wait for the next frame
        }

        SetOpenedInstantly();
    }

    private void SetNormalizedProgress(float progress)
    {
        OpenProgress = Mathf.Clamp01(progress);
        if(doorAnimator != null)
        {
            doorAnimator.speed = 0f;
            doorAnimator.Play(openTriggerName, 0, OpenProgress);
            doorAnimator.Update(0f);
        }
    }
}
