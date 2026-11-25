using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Transform shootPoint;
    [SerializeField] private LineRenderer beam;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip impactClip;
    [SerializeField] private GameObject impactEffectPrefab;
    [SerializeField] private float maxDistance = 60f;
    [SerializeField] private float beamDuration = 0.08f;
    [SerializeField] private float fireRate = 0.25f;

    private Camera cam;
    private float nextFireTime;

    private void Start()
    {
        cam = Camera.main;
        beam.widthMultiplier = 0.03f;
        beam.enabled = false;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Mouse.current != null && Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 target = ray.origin + ray.direction * maxDistance;
        bool hitSomething = false;
        Vector3 hitNormal = Vector3.up;
        Collider hitCollider = null;

        RaycastHit[] hits = Physics.RaycastAll(ray, maxDistance, ~0, QueryTriggerInteraction.Ignore);
        float closest = float.MaxValue;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.root == transform.root) continue;

            if (hit.distance < closest)
            {
                closest = hit.distance;
                target = hit.point;
                hitNormal = hit.normal;
                hitCollider = hit.collider;
                hitSomething = true;
            }
        }

        if (shootClip != null) audioSource.PlayOneShot(shootClip);

        if (hitSomething)
        {
            if (impactEffectPrefab != null)
                Instantiate(impactEffectPrefab, target, Quaternion.LookRotation(hitNormal));
            if (impactClip != null)
                AudioSource.PlayClipAtPoint(impactClip, target);

            Obstacle obstacle = hitCollider.GetComponentInParent<Obstacle>();
            if (obstacle != null) obstacle.TakeHit();
            Enemy enemy = hitCollider.GetComponentInParent<Enemy>();
            if (enemy != null) enemy.TakeHit();
        }

        StopAllCoroutines();
        StartCoroutine(ShowBeam(target));
    }

    private IEnumerator ShowBeam(Vector3 target)
    {
        beam.SetPosition(0, shootPoint.position);
        beam.SetPosition(1, target);
        beam.enabled = true;
        yield return new WaitForSeconds(beamDuration);
        beam.enabled = false;
    }
}