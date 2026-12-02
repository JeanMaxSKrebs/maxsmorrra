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
    bool previousTrigger;
    readonly List<RaycastResult> hits = new List<RaycastResult>();
    LineRenderer laser;

    void Awake()
    {
        menuCanvas = GetComponent<Canvas>();
        raycaster = GetComponent<GraphicRaycaster>();

        if (menuCanvas.renderMode == RenderMode.WorldSpace && menuCanvas.worldCamera == null)
            menuCanvas.worldCamera = Camera.main;

        eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            GameObject eventObject = new GameObject("MAXSMORRA_MenuEventSystem",
                typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystem = eventObject.GetComponent<EventSystem>();
        }

        GameObject laserObject = new GameObject("MAXSMORRA_MenuLaser");
        laser = laserObject.AddComponent<LineRenderer>();
        laser.positionCount = 2;
        laser.startWidth = 0.008f;
        laser.endWidth = 0.002f;
        laser.material = new Material(Shader.Find("Sprites/Default"));
        laser.startColor = new Color(0.25f, 0.85f, 1f, 0.95f);
        laser.endColor = new Color(0.25f, 0.85f, 1f, 0.1f);
    }

    void Update()
    {
        if (menuCanvas == null || raycaster == null || Camera.main == null)
            return;

        Ray ray;
        bool triggerPressed = false;
        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        if (rightHand.isValid &&
            rightHand.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 localPosition) &&
            rightHand.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion localRotation))
        {
            Transform trackingOrigin = Camera.main.transform.root;
            ray = new Ray(trackingOrigin.TransformPoint(localPosition),
                trackingOrigin.rotation * localRotation * Vector3.forward);

            if (!rightHand.TryGetFeatureValue(CommonUsages.triggerButton, out triggerPressed) &&
                rightHand.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
                triggerPressed = triggerValue > 0.65f;
        }
        else
        {
            ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            triggerPressed = Input.GetMouseButton(0);
        }

        if (laser != null)
        {
            laser.SetPosition(0, ray.origin);
            laser.SetPosition(1, ray.origin + ray.direction * 8f);
        }

        Button targetButton = null;
        Plane canvasPlane = new Plane(menuCanvas.transform.forward, menuCanvas.transform.position);

        if (menuCanvas.worldCamera == null)
            menuCanvas.worldCamera = Camera.main;

        if (canvasPlane.Raycast(ray, out float distance) && distance > 0f)
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            Vector3 screenPoint = menuCanvas.worldCamera.WorldToScreenPoint(hitPoint);
            PointerEventData pointer = new PointerEventData(eventSystem)
            {
                position = new Vector2(screenPoint.x, screenPoint.y),
                button = PointerEventData.InputButton.Left
            };

            hits.Clear();
            raycaster.Raycast(pointer, hits);

            for (int i = 0; i < hits.Count; i++)
            {
                targetButton = hits[i].gameObject.GetComponentInParent<Button>();
                if (targetButton != null && targetButton.interactable)
                    break;
                targetButton = null;
            }
        }

        if (targetButton != null && triggerPressed && !previousTrigger)
            targetButton.onClick.Invoke();

        previousTrigger = triggerPressed;
    }

    void OnDestroy()
    {
        if (laser != null)
            Destroy(laser.gameObject);
    }
}