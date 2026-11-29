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

    private NavMeshAgent agent;
    private Animator animator;
    private Transform player;
    private PlayerHealth playerHealth;
    private int currentHits;
    private bool isDead;
    private float nextAttackTime;

    internal LevelManager Level { get; set; }
    internal bool IsDead => isDead;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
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

        if (distance <= attackRange)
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
        else if (distance <= detectionRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
            animator.SetBool("IsAttacking", false);
        }
        else
        {
            agent.isStopped = true;
            animator.SetBool("IsAttacking", false);
        }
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
