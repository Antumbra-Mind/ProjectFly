using System;
using UnityEngine;

public class AnchorTester : MonoBehaviour
{
    [SerializeField] private AircraftLocationAnchor aircraftLocationAnchor;
    
    private async void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            bool success = aircraftLocationAnchor.TeleportToAnchor(AircraftLocationAnchor.AnchorId.Hangar);
            Debug.Log($"Teleport to Hangar {(success ? "succeeded" : "failed")}.");
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            bool success = aircraftLocationAnchor.TeleportToAnchor(AircraftLocationAnchor.AnchorId.RunwayStart);
            Debug.Log($"Teleport to Runway Start {(success ? "succeeded" : "failed")}.");
        }
    }   

}
