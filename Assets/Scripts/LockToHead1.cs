using UnityEngine;

public class LockToHead : MonoBehaviour
{
    [Header("References")]
    public Transform head;

    [Header("Placement")]
    [Min(0.05f)] public float distanceMeters = 1.0f;
    public Vector3 localOffsetMeters = new Vector3(0f, -0.05f, 0f); // slightly down for comfort

    [Header("Behavior")]
    public bool matchYawOnly = true; // keep panel level

    void LateUpdate()
    {
        if (head == null) return;

        Vector3 forward = head.forward;
        Vector3 up = Vector3.up;

        Vector3 targetPos = head.position + forward * distanceMeters
                          + head.right * localOffsetMeters.x
                          + up * localOffsetMeters.y
                          + head.forward * localOffsetMeters.z;

        transform.position = targetPos;

        if (matchYawOnly)
        {
            Vector3 flatForward = Vector3.ProjectOnPlane(forward, Vector3.up);
            if (flatForward.sqrMagnitude < 1e-6f) flatForward = Vector3.forward;
            transform.rotation = Quaternion.LookRotation(flatForward.normalized, Vector3.up);
        }
        else
        {
            transform.rotation = Quaternion.LookRotation(forward, up);
        }
    }
}
