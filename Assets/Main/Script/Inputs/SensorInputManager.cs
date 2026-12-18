using System;
using UnityEngine;

public class SensorInputManager : MonoBehaviour
{
    public Action<Vector3> onThrow;
    public Action<Vector3> onTilt;
    public Action<Vector3> onShake;

    private void HandleBlow()
    {
        return;
    }
}
