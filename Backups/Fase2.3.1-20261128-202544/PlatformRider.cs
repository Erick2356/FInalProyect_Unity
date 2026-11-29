using UnityEngine;

[DefaultExecutionOrder(-200)]
[RequireComponent(typeof(CharacterController))]
public sealed class PlatformRider : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayers = 1;

    private CharacterController controller;
    private MovingPlatform support;

    private void Awake() => controller = GetComponent<CharacterController>();

    private void Update()
    {
        MovingPlatform nextSupport = null;
        if (controller.enabled && controller.velocity.y <= 0.25f && Time.deltaTime > 0f)
        {
            Bounds bounds = controller.bounds;
            Vector3 origin = new(bounds.center.x, bounds.min.y + 0.27f, bounds.center.z);
            float radius = controller.radius * 0.65f;
            if (Physics.SphereCast(origin, radius, Vector3.down, out RaycastHit hit,
                    0.15f, groundLayers, QueryTriggerInteraction.Ignore))
                nextSupport = hit.collider.GetComponentInParent<MovingPlatform>();
        }

        if (support == nextSupport) return;
        if (support != null) support.SetRider(null);
        support = nextSupport;
        if (support != null) support.SetRider(this);
    }

    internal void Carry(Vector3 displacement)
    {
        // A second Move would replace the velocity that Starter Assets uses for acceleration.
        if (controller.enabled) transform.position += displacement;
    }

    private void OnDisable()
    {
        if (support != null) support.SetRider(null);
        support = null;
    }
}
