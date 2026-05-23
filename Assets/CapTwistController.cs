using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CapTwistController : MonoBehaviour
{
    [Header("References")]
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;     // your XR Socket Interactor
    public Animator capAnimator;          // Animator on the Cap object
    public Transform finalAttachTransform; // empty GameObject at final seated pose
    public float lerpDuration = 0.5f;      // time to lerp to final pose

    private Transform capTransform;
    private bool isSnapped;

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnCapSnapped);
        socket.selectExited.AddListener(OnCapUnsnapped);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnCapSnapped);
        socket.selectExited.RemoveListener(OnCapUnsnapped);
    }

    void OnCapSnapped(SelectEnterEventArgs args)
    {
        capTransform = args.interactableObject.transform;
        isSnapped = true;

        // trigger the animator to start 360 twist animation
        capAnimator.SetTrigger("StartTwist");

        // after the animation clip, lerp into final seated pose
        float clipLength = capAnimator.GetCurrentAnimatorStateInfo(0).length;
        StartCoroutine(LerpToFinalPose(clipLength));
    }

    void OnCapUnsnapped(SelectExitEventArgs args)
    {
        isSnapped = false;
        capTransform = null;
    }

    System.Collections.IEnumerator LerpToFinalPose(float delay)
    {
        // wait for the animation to finish first
        yield return new WaitForSeconds(delay);

        if (!isSnapped || capTransform == null) yield break;

        Vector3 startPos = capTransform.position;
        Quaternion startRot = capTransform.rotation;
        Vector3 endPos = finalAttachTransform.position;
        Quaternion endRot = finalAttachTransform.rotation;

        float elapsed = 0f;
        while (elapsed < lerpDuration)
        {
            float t = elapsed / lerpDuration;
            capTransform.position = Vector3.Lerp(startPos, endPos, t);
            capTransform.rotation = Quaternion.Slerp(startRot, endRot, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // snap exactly at the end
        capTransform.position = endPos;
        capTransform.rotation = endRot;
    }
}