using UnityEngine;

/// <summary>
/// Base de los detectores. Un detector decide si la interacción es 2D o 3D, la forma del
/// área y recoge los mensajes de física de Unity para pasárselos al
/// <see cref="InteractionSensor"/> del mismo GameObject.
/// </summary>
[RequireComponent(typeof(InteractionSensor))]
public abstract class InteractionDetector : MonoBehaviour
{
    private InteractionSensor sensor;

    protected InteractionSensor Sensor
    {
        get
        {
            if (sensor == null) sensor = GetComponent<InteractionSensor>();
            return sensor;
        }
    }
}
