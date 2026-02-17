using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class PatternCyclerXR : MonoBehaviour
{
    [Header("UI")]
    public RawImage target;
    public List<Texture> patterns = new List<Texture>();

    [Header("Behavior")]
    public bool wrapAround = true;

    private InputDevice rightController;
    private InputDevice leftController;

    private bool lastRightTrigger = false;
    private bool lastLeftTrigger = false;

    private int index = 0;

    void Start()
    {
        FindControllers();
        Apply();
    }

    void Update()
    {
        // Controllers can become invalid when SteamVR reconnects
        if (!rightController.isValid || !leftController.isValid)
            FindControllers();

        if (target == null || patterns == null || patterns.Count == 0)
            return;

        // Right trigger -> next
        if (rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool rightTrigger))
        {
            if (rightTrigger && !lastRightTrigger)
                Next();
            lastRightTrigger = rightTrigger;
        }

        // Left trigger -> previous
        if (leftController.TryGetFeatureValue(CommonUsages.triggerButton, out bool leftTrigger))
        {
            if (leftTrigger && !lastLeftTrigger)
                Prev();
            lastLeftTrigger = leftTrigger;
        }
    }

    void FindControllers()
    {
        rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        leftController  = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
    }

    void Next()
    {
        if (wrapAround)
            index = (index + 1) % patterns.Count;
        else
            index = Mathf.Min(index + 1, patterns.Count - 1);

        Apply();
    }

    void Prev()
    {
        if (wrapAround)
            index = (index - 1 + patterns.Count) % patterns.Count;
        else
            index = Mathf.Max(index - 1, 0);

        Apply();
    }

    void Apply()
    {
        if (target == null || patterns == null || patterns.Count == 0) return;
        target.texture = patterns[index];
    }
}
