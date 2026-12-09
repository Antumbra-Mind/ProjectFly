using NUnit.Framework;
using NUnit.Framework.Constraints;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AircraftLocationAnchor : MonoBehaviour
{
    public enum AnchorId
    {
        Hangar,
        RunwayStart,
    }

    [Serializable]
    public struct AnchorPoint
    {
        public AnchorId anchorId;
        public Transform anchorTransform;
    }

    [Header("Default Aircraft Anchor Points")]
    [SerializeField] private List<AnchorPoint> anchorPoints = new List<AnchorPoint>();

    public AnchorId CurrentAnchor { get; private set; } = AnchorId.Hangar;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Teleport the aircraft to the specified anchor point.
    /// </summary>
    public bool TeleportToAnchor(AnchorId anchorId)
    {
        AnchorPoint? anchorPoint = anchorPoints.Find(ap => ap.anchorId == anchorId);
        if (anchorPoint.HasValue && anchorPoint.Value.anchorTransform != null)
        {
            Transform target = GetAnchorTransform(anchorId);
            
            if (_rb != null)
            {
                _rb.linearVelocity = Vector3.zero;
                _rb.angularVelocity = Vector3.zero;
                _rb.position = target.position;
                _rb.rotation = target.rotation;
            }

            transform.SetPositionAndRotation(target.position, target.rotation);
            CurrentAnchor = anchorId;
            return true;
        }
        else
        {
            Debug.LogWarning($"Anchor point for {anchorId} not found or has no transform assigned.");
            return false;
        }
    }

    /// <summary>
    ///  Check if the aircraft is at the specified anchor point within a given tolerance.
    /// </summary>
    /// <param name="anchorId"></param>
    /// <param name="tolerance"></param>
    /// <returns></returns>
    public bool isAtAnchor(AnchorId anchorId, float tolerance = 2.0f)
    {
        Transform target = GetAnchorTransform(anchorId);
        if (target == null)
        {
            Debug.LogWarning($"Anchor point for {anchorId} not found or has no transform assigned.");
            return false;
        }
        return Vector3.Distance(transform.position, target.position) <= tolerance;
    }

    private Transform GetAnchorTransform(AnchorId anchorId)
    {
        AnchorPoint? anchorPoint = anchorPoints.Find(ap => ap.anchorId == anchorId);
        return anchorPoint.HasValue ? anchorPoint.Value.anchorTransform : null;
    }
}
