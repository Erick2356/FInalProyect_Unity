using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(BoxCollider))]
public sealed class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField, Min(0.05f)] private float speed = 0.8f;

    private PlatformRider rider;
    private float phase;

    private void Awake()
    {
        if (startPoint != null) transform.position = startPoint.position;
    }

    internal void SetRider(PlatformRider passenger) => rider = passenger;

    private void Update()
    {
        if (startPoint == null || endPoint == null || Time.deltaTime <= 0f) return;

        Vector3 start = startPoint.position;
        Vector3 end = endPoint.position;
        float length = Vector3.Distance(start, end);
        if (length < 0.01f) return;

        // Sinusoidal turnaround is continuous, and speed is the peak in metres per second.
        phase = Mathf.Repeat(phase + 2f * speed * Time.deltaTime / (Mathf.PI * length), 2f);
        float t = 0.5f - 0.5f * Mathf.Cos(phase * Mathf.PI);
        Vector3 next = Vector3.LerpUnclamped(start, end, t);
        Vector3 displacement = next - transform.position;
        transform.position = next;

        if (rider == null) return;
        rider.Carry(displacement);
        Physics.SyncTransforms();
    }
}
