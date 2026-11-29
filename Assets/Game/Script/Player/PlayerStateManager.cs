using UnityEngine;

public enum PlayerState
{
    Idle,       // Стоит
    Walk,       // Идёт
    Run,        // Бежит
    Jump,       // В прыжке / падает
    UseObject   // Взаимодействует с объектом (осмотр, инвентарь и т.д.)
}

public class PlayerStateManager : MonoBehaviour
{
    public static PlayerStateManager Instance { get; private set; }

    [Header("Ссылки на скрипты")]
    [SerializeField] private MouseLock _mouseLock;
    [SerializeField] private Movement _movement;
    [SerializeField] private Animator _anim;

    // Текущее состояние (доступно только для чтения снаружи)
    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;

    // Событие, на которое могут подписываться другие скрипты
    public event System.Action<PlayerState> OnStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ChangeState(PlayerState.Idle);
    }

    // Главный метод смены состояния
    public void ChangeState(PlayerState newState)
    {
        if (CurrentState == newState) return;

        // Выходим из старого состояния
        OnExitState(CurrentState);

        // Меняем состояние
        CurrentState = newState;

        // Входим в новое
        OnEnterState(CurrentState);

        // Уведомляем всех подписчиков
        OnStateChanged?.Invoke(CurrentState);
    }

    private void OnEnterState(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.Idle:
                _movement.SetWalkMode(false);
                UpdateAnimator("IsWalk", false);
                UpdateAnimator("IsRun", false);
                break;

            case PlayerState.Walk:
                _movement.SetWalkMode(true);
                UpdateAnimator("IsWalk", true);
                UpdateAnimator("IsRun", false);
                break;

            case PlayerState.Run:
                _movement.SetWalkMode(true);
                UpdateAnimator("IsWalk", true);
                UpdateAnimator("IsRun", true);
                break;

            case PlayerState.Jump:
                _movement.SetWalkMode(false);
                UpdateAnimator("IsWalk", false);
                UpdateAnimator("IsRun", false);
                break;

            case PlayerState.UseObject:
                _movement.SetWalkMode(false);
                UpdateAnimator("IsWalk", false);
                UpdateAnimator("IsRun", false);
                break;
        }
    }

    private void OnExitState(PlayerState state)
    {
        // Здесь можно останавливать эффекты, звуки и т.д.
        if (state == PlayerState.UseObject)
        {
            _mouseLock._isUse_Camera = false; // возвращаем камеру
        }
    }

    private void UpdateAnimator(string param, bool value)
    {
        if (_anim != null) _anim.SetBool(param, value);
    }

    // === ПУБЛИЧНЫЕ МЕТОДЫ ДЛЯ ВНЕШНЕГО ВЫЗОВА ===

    // Вызывается из Movement, когда меняется ввод
    public void UpdateMovementState(bool isGrounded, float moveMagnitude, bool isSprintHeld)
    {
        // Если сейчас используется объект — не меняем состояние
        if (CurrentState == PlayerState.UseObject) return;

        if (!isGrounded)
        {
            ChangeState(PlayerState.Jump);
            return;
        }

        if (moveMagnitude > 0.1f)
        {
            if (isSprintHeld)
                ChangeState(PlayerState.Run);
            else
                ChangeState(PlayerState.Walk);
        }
        else
        {
            ChangeState(PlayerState.Idle);
        }
    }

    // Вызывается при взаимодействии
    public void StartUsingObject(GameObject target)
    {
        ChangeState(PlayerState.UseObject);
        _mouseLock._isUse_Camera = true;
        _mouseLock.LookAtObj(target);
        _movement.speedPublic = 2f;
    }

    public void StopUsingObject()
    {
        _movement.speedPublic = 8f;
        ChangeState(PlayerState.Idle);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}