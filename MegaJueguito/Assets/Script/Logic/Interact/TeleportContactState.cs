using System.Collections.Generic;
using UnityEngine;

/// <summary>Tracks TP sensor contact for the actor, across multiple colliders.</summary>
public sealed class TeleportContactState : MonoBehaviour
{
    private readonly HashSet<InteractionSensor2D> activeSensors = new HashSet<InteractionSensor2D>();
    private readonly HashSet<InteractionSensor2D> blockedUntilExit = new HashSet<InteractionSensor2D>();

    public bool CanTeleport { get { return activeSensors.Count > 0; } }

    public bool IsInside(InteractionSensor2D sensor)
    {
        return sensor != null && activeSensors.Contains(sensor);
    }

    public void EnterSensor(InteractionSensor2D sensor)
    {
        if (sensor != null && !blockedUntilExit.Contains(sensor))
            activeSensors.Add(sensor);
    }

    public void ExitSensor(InteractionSensor2D sensor)
    {
        if (sensor == null) return;
        activeSensors.Remove(sensor);
        blockedUntilExit.Remove(sensor);
    }

    public void BlockSensorUntilExit(InteractionSensor2D sensor)
    {
        if (sensor == null) return;
        activeSensors.Remove(sensor);
        blockedUntilExit.Add(sensor);
    }

    private void OnDisable()
    {
        activeSensors.Clear();
        blockedUntilExit.Clear();
    }
}
