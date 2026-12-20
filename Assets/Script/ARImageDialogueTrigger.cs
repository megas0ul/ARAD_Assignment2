using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ARImageDialogueTrigger : MonoBehaviour
{
    [Header("References")]
    public DialogueLines dialogueManager;

    private ARTrackedImageManager trackedImageManager;
    private bool hasTriggered = false;

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        trackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    }

    void OnDisable()
    {
        trackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs) //AI helped with this function
    {
        // Triggers the first time the simulated or real image is detected
        if (!hasTriggered && eventArgs.added.Count > 0)
        {
            hasTriggered = true;
            dialogueManager.StartDialogue();
            return;
        }

        // Handles cases where the image was added earlier with Limited/None tracking and becomes Tracked
        if (!hasTriggered)
        {
            foreach (var trackedImage in eventArgs.updated)
            {
                if (trackedImage.trackingState == TrackingState.Tracking)
                {
                    hasTriggered = true;
                    dialogueManager.StartDialogue();
                    break;
                }
            }
        }
    }
}