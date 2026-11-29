using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class LevelExit : MonoBehaviour
{
    [SerializeField] private LevelManager level;
    [SerializeField] private Collider goalSurface;

    private void OnTriggerStay(Collider other)
    {
        if (!isActiveAndEnabled || Time.timeScale == 0f || !other.CompareTag("Player") ||
            !(other is CharacterController player) || !player.isGrounded)
            return;

        Vector3 feet = player.bounds.center;
        feet.y = player.bounds.min.y + 0.2f;
        if (goalSurface.Raycast(new Ray(feet, Vector3.down), out _, 0.45f))
            level.TryCompleteAtExit(this);
    }
}
