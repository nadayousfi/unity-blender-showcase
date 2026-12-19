using UnityEngine;

/// <summary>Smoothly follows a target and keeps it in view.</summary>
public sealed class SimpleFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f);
    [SerializeField, Min(0f)] private float smoothSpeed = 7f;
    [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.2f, 0f);

    /// <summary>Assigns the transform followed by this camera.</summary>
    /// <param name="newTarget">The player transform to follow.</param>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + target.TransformDirection(offset);
        float interpolation = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, interpolation);
        transform.LookAt(target.position + lookAtOffset);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        smoothSpeed = Mathf.Max(0f, smoothSpeed);
    }
#endif
}
