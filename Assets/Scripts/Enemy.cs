using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int hitsToDie = 3;
    [SerializeField] private int points = 20;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private AudioClip deathClip;
    [SerializeField, Range(0f, 1f)] private float deathVolume = 1f;
    [SerializeField] private bool requireLocalEngagement;

    private NavMeshAgent agent;
    private Animator animator;
    private Transform player;
    private PlayerHealth playerHealth;
    private int currentHits;
    private bool isDead;
    private float nextAttackTime;
    private NavMeshPath localPath;
    private Vector3 localDestination;
    private float nextPathCheck;
    private bool hasLocalPath;

    internal LevelManager Level { get; set; }
    internal bool IsDead => isDead;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        if (requireLocalEngagement) localPath = new NavMeshPath();
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }
    }

    private void Update()
    {
        if (isDead || player == null || !agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, player.position);
        bool canPursue = distance <= detectionRange && (!requireLocalEngagement || HasLocalPath());

        if (distance <= attackRange && (!requireLocalEngagement || canPursue && CanReachWithAttack()))
        {
            agent.isStopped = true;
            animator.SetBool("IsAttacking", true);
            LookAtPlayer();

            if (Time.time >= nextAttackTime && playerHealth != null)
            {
                nextAttackTime = Time.time + attackCooldown;
                playerHealth.TakeDamage(attackDamage);
            }
        }
        else if (canPursue)
        {
            agent.isStopped = false;
            agent.SetDestination(requireLocalEngagement ? localDestination : player.position);
            animator.SetBool("IsAttacking", false);
        }
        else
        {
            agent.isStopped = true;
            animator.SetBool("IsAttacking", false);
        }
    }

    private bool HasLocalPath()
    {
        if (Time.time < nextPathCheck) return hasLocalPath;

        nextPathCheck = Time.time + 0.25f;
        var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
        hasLocalPath = NavMesh.SamplePosition(player.position, out NavMeshHit hit, 0.45f, filter)
            && agent.CalculatePath(hit.position, localPath)
            && localPath.status == NavMeshPathStatus.PathComplete;
        if (hasLocalPath) localDestination = hit.position;
        return hasLocalPath;
    }

    private bool CanReachWithAttack()
    {
        if (Mathf.Abs(player.position.y - transform.position.y) > 0.65f) return false;

        Vector3 origin = transform.position + Vector3.up * 0.95f;
        Vector3 offset = player.position + Vector3.up * 0.95f - origin;
        foreach (RaycastHit hit in Physics.RaycastAll(origin, offset.normalized, offset.magnitude,
                     Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.IsChildOf(player) || hit.collider.GetComponentInParent<Enemy>() != null)
                continue;
            return false;
        }
        return true;
    }

    private void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 8f);
        }
    }

    public void TakeHit()
    {
        if (isDead) return;

        currentHits++;
        if (currentHits >= hitsToDie) Die();
    }

    private void Die()
    {
        isDead = true;
        if (agent.isOnNavMesh) agent.isStopped = true;
        agent.enabled = false;
        animator.SetTrigger("Die");

        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddPoints(points);

        if (deathClip != null)
        {
            GameObject go = new GameObject("TempAudio");
            AudioSource src = go.AddComponent<AudioSource>();
            src.clip = deathClip;
            src.volume = deathVolume;
            src.spatialBlend = 0f;
            src.Play();
            Destroy(go, deathClip.length + 0.1f);
        }

        Destroy(gameObject, 4f);
        if (Level != null) Level.ReportDeath(this);
    }
}
