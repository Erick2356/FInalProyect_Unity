using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(LevelManager))]
public sealed class EnemySpawner : MonoBehaviour
{
    [Serializable]
    private sealed class SpawnZone
    {
        public Transform marker;
        public BoxCollider deck;
        [Min(0)] public int count;
        [Min(0.5f)] public float radius = 2.6f;
        public int minimumVariant;
        public int maximumVariant;
        public bool arena;
        [NonSerialized] public bool visited;
        [NonSerialized] public int spawned;
        [NonSerialized] public int routeIndex;
    }

    [SerializeField] private SpawnZone[] zones;
    [SerializeField] private Enemy[] warrokVariants;
    [SerializeField] private Transform enemyRoot;
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider[] route;
    [SerializeField] private GameObject telegraphPrefab;
    [SerializeField, Min(0.1f)] private float telegraphSeconds = 0.65f;

    private readonly List<SpawnZone> eligible = new();
    private readonly List<Enemy> arenaWave = new(2);
    private NavMeshPath samplePath;
    private LevelManager level;
    private NavMeshQueryFilter filter;
    private int currentRouteIndex;
    public int SpawnedCount { get; private set; }

    private void Start()
    {
        level = GetComponent<LevelManager>();
        samplePath = new NavMeshPath();
        var agent = warrokVariants[0].GetComponent<NavMeshAgent>();
        filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };

        // Both middle zones have fixed minimums. Randomly allocate two extra encounters.
        for (int i = 0; i < 2; i++) zones[UnityEngine.Random.Range(2, 4)].count++;

        int total = 0;
        foreach (SpawnZone zone in zones)
        {
            zone.routeIndex = Array.IndexOf(route, zone.deck);
            total += zone.count;
        }
        if (level.ReserveEnemies(total)) StartCoroutine(SpawnEncounters(total));
    }

    private IEnumerator SpawnEncounters(int total)
    {
        var retry = new WaitForSeconds(0.2f);
        while (SpawnedCount < total)
        {
            SelectEligibleZones();
            if (eligible.Count == 0)
            {
                yield return retry;
                continue;
            }

            SpawnZone zone = eligible[UnityEngine.Random.Range(0, eligible.Count)];
            if (!TryFindPosition(zone, out Vector3 position))
            {
                yield return retry;
                continue;
            }

            GameObject cue = Instantiate(telegraphPrefab, position + Vector3.up * 0.02f,
                Quaternion.identity);
            yield return new WaitForSeconds(telegraphSeconds);
            Destroy(cue);

            SelectEligibleZones();
            if (!eligible.Contains(zone) || !HasClearance(position)) continue;

            int variant = zone.arena && zone.spawned % 2 == 0
                ? zone.maximumVariant
                : UnityEngine.Random.Range(zone.minimumVariant, zone.maximumVariant + 1);
            Enemy enemy = Instantiate(warrokVariants[variant], position,
                Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f), enemyRoot);
            if (!enemy.GetComponent<NavMeshAgent>().isOnNavMesh || !level.RegisterSpawnedEnemy(enemy))
            {
                Destroy(enemy.gameObject);
                yield return retry;
                continue;
            }

            zone.spawned++;
            SpawnedCount++;
            if (zone.arena) arenaWave.Add(enemy);
            yield return retry;
        }
    }

    private void SelectEligibleZones()
    {
        eligible.Clear();
        arenaWave.RemoveAll(enemy => enemy == null || enemy.IsDead);
        Vector3 position = player.position;
        for (int i = 0; i < route.Length; i++)
        {
            if (!IsAboveDeck(position, route[i].bounds)) continue;
            currentRouteIndex = i;
            break;
        }

        foreach (SpawnZone zone in zones)
        {
            if (zone.routeIndex == currentRouteIndex && IsAboveDeck(position, zone.deck.bounds))
                zone.visited = true;

            if (!zone.visited || zone.spawned >= zone.count) continue;
            // A nearby island across the zigzag is not necessarily nearby along the route.
            if (Mathf.Abs(zone.routeIndex - currentRouteIndex) > 4) continue;
            if (Vector3.SqrMagnitude(zone.marker.position - position) > 32f * 32f) continue;

            // The second pair waits for both members of the first pair to die.
            if (zone.arena && zone.spawned == 2 && arenaWave.Count > 0) continue;
            eligible.Add(zone);
        }
    }

    private static bool IsAboveDeck(Vector3 position, Bounds bounds) =>
        position.x >= bounds.min.x && position.x <= bounds.max.x
        && position.z >= bounds.min.z && position.z <= bounds.max.z
        && position.y >= bounds.max.y - 0.3f && position.y <= bounds.max.y + 0.65f;

    private bool TryFindPosition(SpawnZone zone, out Vector3 position)
    {
        position = default;
        Bounds bounds = zone.deck.bounds;
        if (!NavMesh.SamplePosition(zone.marker.position, out NavMeshHit anchor, 0.8f, filter))
            return false;

        for (int i = 0; i < 24; i++)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * zone.radius;
            Vector3 candidate = zone.marker.position + new Vector3(offset.x, 0.1f, offset.y);
            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 0.45f, filter)) continue;
            Vector3 point = hit.position;
            if (point.x < bounds.min.x + 0.7f || point.x > bounds.max.x - 0.7f
                || point.z < bounds.min.z + 0.7f || point.z > bounds.max.z - 0.7f
                || Mathf.Abs(point.y - bounds.max.y) > 0.25f || !HasClearance(point))
                continue;

            if (!NavMesh.CalculatePath(anchor.position, point, filter, samplePath)
                || samplePath.status != NavMeshPathStatus.PathComplete)
                continue;

            position = point;
            return true;
        }

        return false;
    }

    private bool HasClearance(Vector3 point)
    {
        if (Vector3.SqrMagnitude(player.position - point) < 2.1f * 2.1f) return false;
        return !Physics.CheckCapsule(point + Vector3.up * 0.66f, point + Vector3.up * 1.72f,
            0.6f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}
