using System;
using UnityEngine;

public static class VRWorldCanvasUtility
{
    public static void Configure(Canvas canvas)
    {
        if (canvas == null) return;

        if (canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        Type raycasterType = Type.GetType(
            "UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster, Unity.XR.Interaction.Toolkit"
        );

        if (raycasterType != null && canvas.GetComponent(raycasterType) == null)
            canvas.gameObject.AddComponent(raycasterType);
    }
}
