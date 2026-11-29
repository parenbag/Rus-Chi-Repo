using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;
using UnityEngine.Playables;

[RequireComponent(typeof(Animator))]
public class EnemyShooter : MonoBehaviour
{
    [Header("Target and weapon")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerAimPoint;
    [SerializeField] private Transform weaponPivot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Rigidbody projectilePrefab;

    [Header("Sight")]
    [Tooltip("Откуда враг смотрит. Если поле пустое, используется положение дула.")]
    [SerializeField] private Transform sightOrigin;
    [Tooltip("Слои, закрывающие обзор. Стены должны иметь обычный Collider.")]
    [SerializeField] private LayerMask obstacleMask = Physics.DefaultRaycastLayers;
    [Min(0.1f)] public float detectionRadius = 18f;
    [Min(0.1f)] public float shootRange = 8f;
    [Min(0.1f)] public float projectileSpeed = 30f;

    [Header("Shooting animation")]
    [SerializeField] private Animator animator;
    [Tooltip("Клип выстрела с Animation Event EnemyShoot. Если поле пустое, используется клип EnemyShoot из контроллера.")]
    [SerializeField] private AnimationClip shootAnimation;

    private NavMeshAgent agent;
    private RaycastHit[] sightHits = new RaycastHit[8];
    private Vector3 lastSeenPosition;
    private Vector3 visibleAimPoint;
    private bool hasLastSeenPosition;
    private bool playerVisible;
    private bool searching;
    private float nextPathUpdate;
    private AnimationClip controllerShot;
    private AnimationClip playingShot;
    private PlayableGraph shotGraph;
    private AnimationClipPlayable shotPlayable;

    private bool AgentReady => agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh;
    private Vector3 EyePosition => sightOrigin != null ? sightOrigin.position : muzzle.position;
    private Vector3 AimPoint => playerAimPoint != null ? playerAimPoint.position : player.position + Vector3.up;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        agent = GetComponentInParent<NavMeshAgent>();
        if (agent == null || player == null || weaponPivot == null || muzzle == null || projectilePrefab == null)
        {
            Debug.LogWarning("EnemyShooter: назначьте игрока, модуль оружия, дуло, снаряд и NavMeshAgent.", this);
            enabled = false;
            return;
        }

        agent.stoppingDistance = 0f;
        if (animator.runtimeAnimatorController != null)
        {
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "EnemyShoot")
                {
                    controllerShot = clip;
                    break;
                }
            }
        }
    }

    private void Update()
    {
        if (!AgentReady)
        {
            playerVisible = false;
            searching = false;
            nextPathUpdate = 0f;
            StopShooting();
            return;
        }

        playerVisible = CanSeePlayer(detectionRadius);
        if (playerVisible)
        {
            bool wasSearching = searching;
            searching = false;
            hasLastSeenPosition = true;
            lastSeenPosition = player.position;
            visibleAimPoint = AimPoint;

            if ((lastSeenPosition - agent.transform.position).sqrMagnitude <= shootRange * shootRange)
            {
                StopMoving();
                UpdateShooting();
                nextPathUpdate = 0f;
            }
            else
            {
                StopShooting();
                if (wasSearching || Time.time >= nextPathUpdate)
                {
                    MoveTo(lastSeenPosition);
                    nextPathUpdate = Time.time + 0.15f;
                }
            }
            return;
        }

        StopShooting();
        if (!hasLastSeenPosition)
        {
            StopMoving();
            return;
        }

        if (!searching)
        {
            // После потери зрения цель маршрута задаётся один раз.
            searching = MoveTo(lastSeenPosition);
            if (!searching)
                hasLastSeenPosition = false;
            return;
        }

        if (!agent.pathPending && (!agent.hasPath || agent.remainingDistance <= 0.12f))
        {
            StopMoving();
            searching = false;
            hasLastSeenPosition = false;
            nextPathUpdate = 0f;
        }
    }

    private bool MoveTo(Vector3 position)
    {
        var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
        if (NavMesh.SamplePosition(position, out NavMeshHit hit, Mathf.Max(1f, agent.height), filter))
        {
            agent.isStopped = false;
            if (agent.SetDestination(hit.position))
                return true;
        }

        StopMoving();
        return false;
    }

    private void StopMoving()
    {
        agent.isStopped = true;
        if (agent.hasPath || agent.pathPending)
            agent.ResetPath();
    }

    private bool CanSeePlayer(float range)
    {
        return player != null && player.gameObject.activeInHierarchy
            && (player.position - agent.transform.position).sqrMagnitude <= range * range
            && ClearLine(EyePosition, AimPoint);
    }

    private bool ClearLine(Vector3 origin, Vector3 target)
    {
        Vector3 delta = target - origin;
        float length = delta.magnitude;
        if (length < 0.001f)
            return true;

        Vector3 direction = delta / length;
        int count;
        while ((count = Physics.RaycastNonAlloc(origin, direction, sightHits, length, obstacleMask,
                   QueryTriggerInteraction.Ignore)) == sightHits.Length)
            Array.Resize(ref sightHits, sightHits.Length * 2);

        float playerHit = float.PositiveInfinity;
        float blockerHit = float.PositiveInfinity;
        for (int i = 0; i < count; i++)
        {
            Transform hit = sightHits[i].collider.transform;
            if (hit.IsChildOf(agent.transform))
                continue;
            if (hit.IsChildOf(player))
                playerHit = Mathf.Min(playerHit, sightHits[i].distance);
            else
                blockerHit = Mathf.Min(blockerHit, sightHits[i].distance);
        }
        return float.IsPositiveInfinity(blockerHit) || playerHit < blockerHit;
    }

    private void LateUpdate()
    {
        if (playerVisible && AgentReady)
            AimWeapon(visibleAimPoint);
    }

    private void AimWeapon(Vector3 target)
    {
        Vector3 direction = target - weaponPivot.position;
        if (direction.sqrMagnitude > 0.0001f)
            weaponPivot.rotation = Quaternion.LookRotation(direction);
    }

    private void UpdateShooting()
    {
        AnimationClip clip = shootAnimation != null ? shootAnimation : controllerShot;
        if (clip == null || clip.length <= 0f || !animator.isActiveAndEnabled)
        {
            StopShooting();
            return;
        }

        if (!shotGraph.IsValid() || playingShot != clip)
        {
            StopShooting();
            playingShot = clip;
            shotPlayable = AnimationPlayableUtilities.PlayClip(animator, clip, out shotGraph);
        }
        else if (!clip.isLooping && shotPlayable.GetTime() >= clip.length)
        {
            shotPlayable.SetTime(0);
            shotPlayable.SetDone(false);
        }
    }

    private void StopShooting()
    {
        if (shotGraph.IsValid())
            shotGraph.Destroy();
        playingShot = null;
    }

    // Вызывается событием на нужном кадре клипа выстрела.
    public void EnemyShoot()
    {
        if (!isActiveAndEnabled || !AgentReady || !shotGraph.IsValid() ||
            !CanSeePlayer(Mathf.Min(detectionRadius, shootRange)))
            return;

        Vector3 target = AimPoint;
        AimWeapon(target);
        if (!ClearLine(EyePosition, muzzle.position) || !ClearLine(muzzle.position, target))
            return;

        Vector3 direction = (target - muzzle.position).normalized;
        if (direction.sqrMagnitude == 0f)
            return;

        Rigidbody shot = Instantiate(projectilePrefab, muzzle.position, Quaternion.LookRotation(direction));
        shot.linearVelocity = direction * projectileSpeed;
        Destroy(shot.gameObject, 5f);
    }

    private void OnDisable()
    {
        StopShooting();
        playerVisible = false;
        hasLastSeenPosition = false;
        searching = false;
        nextPathUpdate = 0f;
        if (AgentReady)
            StopMoving();
    }
}

