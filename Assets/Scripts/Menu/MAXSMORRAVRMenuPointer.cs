using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR;

[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(GraphicRaycaster))]
public class MAXSMORRAVRMenuPointer : MonoBehaviour
{
    Canvas menuCanvas;
    GraphicRaycaster raycaster;
    EventSystem eventSystem;
    readonly List<RaycastResult> hits = new List<RaycastResult>();
    LineRenderer rightLaser;
    LineRenderer leftLaser;
    Material laserMaterial;
    readonly bool[] previousPressed = new bool[2];

    void Awake()
    {
        menuCanvas = GetComponent<Canvas>();
        raycaster = GetComponent<GraphicRaycaster>();

        if (menuCanvas.renderMode == RenderMode.WorldSpace && menuCanvas.worldCamera == null)
            menuCanvas.worldCamera = Camera.main;

        eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            GameObject eventObject = new GameObject("MAXSMORRA_MenuEventSystem");
            eventSystem = eventObject.AddComponent<EventSystem>();
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            laserMaterial = new Material(shader);
            rightLaser = CreateLaser("MAXSMORRA_RightMenuLaser");
            leftLaser = CreateLaser("MAXSMORRA_LeftMenuLaser");
        }

        Debug.Log("MAXSMORRA: ponteiro de menu VR ativo. Use o gatilho de qualquer controle.");
    }

    LineRenderer CreateLaser(string objectName)
    {
        GameObject laserObject = new GameObject(objectName);
        LineRenderer line = laserObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.startWidth = 0.009f;
        line.endWidth = 0.003f;
        line.numCapVertices = 4;
        line.material = laserMaterial;
        line.startColor = new Color(0.20f, 0.85f, 1f, 0.95f);
        line.endColor = new Color(0.20f, 0.85f, 1f, 0.15f);
        return line;
    }

    void Update()
    {
        if (menuCanvas == null || raycaster == null || Camera.main == null || eventSystem == null)
            return;

        ProcessController(XRNode.RightHand, rightLaser, 0);
        ProcessController(XRNode.LeftHand, leftLaser, 1);
    }

    void ProcessController(XRNode node, LineRenderer laser, int handIndex)
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(node);
        if (!device.isValid ||
            !device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 localPosition) ||
            !device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion localRotation))
        {
            if (laser != null) laser.enabled = false;
            previousPressed[handIndex] = false;
            return;
        }

        Transform trackingOrigin = Camera.main.transform.root;
        Ray ray = new Ray(
            trackingOrigin.TransformPoint(localPosition),
            trackingOrigin.rotation * localRotation * Vector3.forward
        );

        bool hasTriggerButton = device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerButton);
        bool hasTriggerAxis = device.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue);
        bool hasPrimaryButton = device.TryGetFeatureValue(CommonUsages.primaryButton, out bool primaryButton);
        bool pressed =
            (hasTriggerButton && triggerButton) ||
            (hasTriggerAxis && triggerValue >= 0.65f) ||
            (hasPrimaryButton && primaryButton);

        if (laser != null)
        {
            laser.enabled = true;
            laser.SetPosition(0, ray.origin);
            laser.SetPosition(1, ray.origin + ray.direction * 8f);
        }

        Button target = RaycastButton(ray);
        if (target != null && pressed && !previousPressed[handIndex])
        {
            Debug.Log("MAXSMORRA: clique VR no botao " + target.name);
            target.onClick.Invoke();
        }

        previousPressed[handIndex] = pressed;
    }

    Button RaycastButton(Ray ray)
    {
        if (menuCanvas.worldCamera == null)
            menuCanvas.worldCamera = Camera.main;

        Plane canvasPlane = new Plane(menuCanvas.transform.forward, menuCanvas.transform.position);
        if (!canvasPlane.Raycast(ray, out float distance) || distance <= 0f)
            return null;

        Vector3 screenPoint = menuCanvas.worldCamera.WorldToScreenPoint(ray.GetPoint(distance));
        if (screenPoint.z <= 0f)
            return null;

        PointerEventData pointer = new PointerEventData(eventSystem)
        {
            position = new Vector2(screenPoint.x, screenPoint.y),
            button = PointerEventData.InputButton.Left
        };

        hits.Clear();
        raycaster.Raycast(pointer, hits);

        for (int i = 0; i < hits.Count; i++)
        {
            Button button = hits[i].gameObject.GetComponentInParent<Button>();
            if (button != null && button.interactable)
                return button;
        }

        return null;
    }

    void OnDestroy()
    {
        if (rightLaser != null) Destroy(rightLaser.gameObject);
        if (leftLaser != null) Destroy(leftLaser.gameObject);
        if (laserMaterial != null) Destroy(laserMaterial);
    }
}
