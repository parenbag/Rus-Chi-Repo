using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator))]
public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerAimPoint;
    [SerializeField] private Transform weaponPivot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Rigidbody projectilePrefab;

    [Min(0.1f)] public float detectionRadius = 18f;
    [Min(0.1f)] public float shootRange = 8f;
    [Min(0.1f)] public float projectileSpeed = 30f;

    private static readonly int IsShooting = Animator.StringToHash("IsShooting");
    private Animator animator;
    private NavMeshAgent agent;
    private float nextPathUpdate;

    private bool AgentReady =>
        agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh;

    private float PlayerDistance =>
        player != null && player.gameObject.activeInHierarchy
            ? Vector3.Distance(agent.transform.position, player.position)
            : float.PositiveInfinity;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponentInParent<NavMeshAgent>();

        if (agent == null || player == null || weaponPivot == null ||
            muzzle == null || projectilePrefab == null)
        {
            Debug.LogError("EnemyShooter: проверь NavMeshAgent и ссылки в Inspector.", this);
            enabled = false;
            return;
        }

        agent.stoppingDistance = 0f;
    }

    private void Update()
    {
        if (!AgentReady)
        {
            animator.SetBool(IsShooting, false);
            return;
        }

        float distance = PlayerDistance;
        bool detected = distance <= detectionRadius;
        bool shooting = detected && distance <= shootRange;
        bool chasing = detected && !shooting;

        animator.SetBool(IsShooting, shooting);
        agent.isStopped = !chasing;

        if (!chasing)
        {
            nextPathUpdate = 0f;
            return;
        }

        if (Time.time >= nextPathUpdate)
        {
            agent.SetDestination(player.position);
            nextPathUpdate = Time.time + 0.15f;
        }
    }

    private void LateUpdate()
    {
        if (AgentReady && PlayerDistance <= detectionRadius)
            AimWeapon();
    }

    private void AimWeapon()
    {
        Vector3 target = playerAimPoint != null
            ? playerAimPoint.position
            : player.position + Vector3.up;

        Vector3 direction = target - weaponPivot.position;
        if (direction.sqrMagnitude > 0.0001f)
            weaponPivot.rotation = Quaternion.LookRotation(direction);
    }

    // Этот метод вызывает событие в клипе выстрела.
    public void EnemyShoot()
    {
        if (!isActiveAndEnabled || !AgentReady ||
            PlayerDistance > Mathf.Min(detectionRadius, shootRange))
            return;

        AimWeapon();
        Rigidbody shot = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        shot.linearVelocity = muzzle.forward * projectileSpeed;
        Destroy(shot.gameObject, 5f);
    }

    private void OnDisable()
    {
        if (AgentReady)
            agent.isStopped = true;

        if (animator != null && animator.isInitialized)
            animator.SetBool(IsShooting, false);
    }
}