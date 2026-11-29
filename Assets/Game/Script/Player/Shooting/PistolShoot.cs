using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PistolShoot : MonoBehaviour
{
    [Header("Точка вылета луча")]
    [SerializeField] private Transform muzzlePoint;

    [Header("Параметры стрельбы")]
    [SerializeField] private float range = 100f;
    [SerializeField] private int damage = 60;
    [SerializeField] private LayerMask hitMask = ~0; // все слои по умолчанию

    [Header("Задержка / анимация")]
    [Tooltip("Задержка между нажатием и выстрелом (время на проигрывание анимации)")]
    [SerializeField] private float shootDelay = 0.25f;
    [Tooltip("Кулдаун между выстрелами")]
    [SerializeField] private float fireRate = 0.3f;

    [Header("Input")]
    [SerializeField] private InputActionReference shootAction; 

    [Header("Ссылки")]
    [SerializeField] private Animator animator;


    
    public PlayerRes _playerRes;
    public Ammo _ammo;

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

        if (shootAction.action.WasPressedThisFrame())
        {
            TryShoot();
        }
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            _ammo.ReloadAmmo();
        }
    }

    


    private void TryShoot()
    {
        if (_isShooting) return;
        if (Time.time < _nextFireTime) return;
        if (_playerRes.bullet == 0) return;


        StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        _isShooting = true;
        _nextFireTime = Time.time + fireRate;

        // 1 анимацию 
        if (animator != null)
            animator.SetTrigger("Shoot");

        // 2 Ждём задержку — в этот момент видна анимация
        yield return new WaitForSeconds(shootDelay);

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

             
            if (hit.collider.TryGetComponent<Enemy>(out var target))
            {
                target.TakeDamage(damage);
                _playerRes.bullet -= 1;

            }
            
        }
        else
        {
            Debug.DrawLine(origin, origin + direction * range, Color.yellow, 1f);
        }
    }
}
