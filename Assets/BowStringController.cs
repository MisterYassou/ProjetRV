using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class BowStringController : MonoBehaviour
{
    [SerializeField] private BowString bowStringRenderer;
    [SerializeField] private Transform midPointGrabObject;
    [SerializeField] private Transform midPointVisualObject;
    [SerializeField] private Transform midPointParent;
    [SerializeField] private float bowStringStretchLimit = 0.3f;

    public static event Action<float> OnStringReleased;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable interactable;
    private Transform interactor;

    private void Awake()
    {
        interactable = midPointGrabObject.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
    }

    private void Start()
    {
        interactable.selectEntered.AddListener(PrepareBowString);
        interactable.selectExited.AddListener(ResetBowString);
    }

    private void PrepareBowString(SelectEnterEventArgs arg0)
    {
        interactor = arg0.interactorObject.transform;
    }

    private void ResetBowString(SelectExitEventArgs arg0)
    {
        float pullAmount = Mathf.Clamp01(
            Mathf.Abs(midPointVisualObject.localPosition.z) / bowStringStretchLimit
        );

        if (pullAmount > 0.05f)
            OnStringReleased?.Invoke(pullAmount);

        interactor = null;
        midPointGrabObject.localPosition = Vector3.zero;
        midPointVisualObject.localPosition = Vector3.zero;
        bowStringRenderer.CreateString(null);
    }

    private void Update()
    {
        if (interactor == null) return;

        Vector3 localPos = midPointParent.InverseTransformPoint(midPointGrabObject.position);
        float zAbs = Mathf.Abs(localPos.z);

        if (localPos.z >= 0)
            midPointVisualObject.localPosition = Vector3.zero;
        else if (zAbs >= bowStringStretchLimit)
            midPointVisualObject.localPosition = new Vector3(0, 0, -bowStringStretchLimit);
        else
            midPointVisualObject.localPosition = new Vector3(0, 0, localPos.z);

        bowStringRenderer.CreateString(midPointVisualObject.position);
    }
}