using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PistolShoot : MonoBehaviour
{
    [Header("Точка вылета луча")]
    [Tooltip("Объект, из которого будет вылетать луч (дуло пистолета)")]
    [SerializeField] private Transform muzzlePoint;

    [Header("Параметры стрельбы")]
    [SerializeField] private float range = 100f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private LayerMask hitMask = ~0; // все слои по умолчанию

    [Header("Задержка / анимация")]
    [Tooltip("Задержка между нажатием и выстрелом (время на проигрывание анимации)")]
    [SerializeField] private float shootDelay = 0.25f;
    [Tooltip("Кулдаун между выстрелами")]
    [SerializeField] private float fireRate = 0.3f;

    [Header("Input")]
    [SerializeField] private InputActionReference shootAction; // перетащи сюда Shoot из Input Actions

    [Header("Ссылки")]
    [SerializeField] private Animator animator;

    private bool _isShooting;
    private float _nextFireTime;

    private void OnEnable()
    {
        if (shootAction != null) shootAction.action.Enable();
    }

    private void OnDisable()
    {
        if (shootAction != null) shootAction.action.Disable();
    }

    private void Update()
    {
        if (shootAction == null) return;

        // WasPressedThisFrame — реагируем на нажатие, а не на удержание
        if (shootAction.action.WasPressedThisFrame())
        {
            TryShoot();
        }
    }

    private void TryShoot()
    {
        if (_isShooting) return;
        if (Time.time < _nextFireTime) return;

        StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        _isShooting = true;
        _nextFireTime = Time.time + fireRate;

        // 1. Проигрываем анимацию (например, "Recoil" / "Shoot")
        if (animator != null)
            animator.SetTrigger("Shoot");

        // 2. Ждём задержку — в этот момент видна анимация
        yield return new WaitForSeconds(shootDelay);

        // 3. Собственно выстрел — луч из muzzlePoint
        FireRay();

        _isShooting = false;
    }

    private void FireRay()
    {
        if (muzzlePoint == null)
        {
            Debug.LogWarning("muzzlePoint не назначен!");
            return;
        }

        Vector3 origin = muzzlePoint.position;
        Vector3 direction = muzzlePoint.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            Debug.DrawLine(origin, hit.point, Color.red, 1f);

            /* Урон / эффект
            if (hit.collider.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(damage);
            }
            */
        }
        else
        {
            Debug.DrawLine(origin, origin + direction * range, Color.yellow, 1f);
        }
    }
}
