using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] private PlayerStateManager _playerStateManager;
    [SerializeField] private CharacterController controller;

    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _sprintAction;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 8f;
    public float speedPublic = 8f; // Оставил public, так как ты его меняешь извне
    private float _gravity = -19.62f;
    [SerializeField] private float jumpHeight = 2f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask groundMaskStone;
    [SerializeField] private LayerMask groundMaskWood;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] StoneWalkSoundsClips;
    [SerializeField] private AudioClip[] WoodWalkSoundsClips;

    // Внутренние переменные
    private Vector3 _velocity;
    private bool _isGrounded;
    private bool _isGroundedStone;
    private bool _isGroundedWood;
    private float _stepTimer = 0f;
    private float _speedPercent;
    private bool _isWalkModeEnabled = false; // Аналог старого _aWalk

    private void Awake()
    {
        var map = inputActions.FindActionMap("Player");
        _moveAction = map.FindAction("Move");
        _jumpAction = map.FindAction("Jump");
        _sprintAction = map.FindAction("Sprint");

        if (_moveAction == null) Debug.LogError("Move не найден в карте Player");
        if (_jumpAction == null) Debug.LogError("Jump не найден в карте Player");
        if (_sprintAction == null) Debug.LogError("Sprint не найден в карте Player");

        if (_playerStateManager == null)
            _playerStateManager = GetComponent<PlayerStateManager>();
    }

    bool a = false;

    private void OnEnable() => inputActions.FindActionMap("Player").Enable();
    private void OnDisable() => inputActions.FindActionMap("Player").Disable();

    // Этот метод вызывает PlayerStateManager при смене состояния
    public void SetWalkMode(bool isWalking)
    {
        _isWalkModeEnabled = isWalking;
    }

    void Update()
    {
        // 1. Проверка земли
        _isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        _isGroundedStone = Physics.CheckSphere(groundCheck.position, groundDistance, groundMaskStone);
        _isGroundedWood = Physics.CheckSphere(groundCheck.position, groundDistance, groundMaskWood);

        if (_isGrounded && _velocity.y < 0)
            _velocity.y = -2f;

        // 2. Чтение ввода
        Vector2 input = _moveAction.ReadValue<Vector2>();
        float x = input.x;
        float z = input.y;
        float moveMagnitude = input.magnitude;

        bool sprintHeld = _sprintAction.IsPressed();
        bool isUseState = _playerStateManager.CurrentState == PlayerState.UseObject;

        // 3. Сообщаем менеджеру состояний, что происходит
        _playerStateManager.UpdateMovementState(_isGrounded, moveMagnitude, sprintHeld && !isUseState);

        // 4. Расчет скорости в зависимости от состояния
        if (_playerStateManager.CurrentState == PlayerState.Run)
        {
            speed = speedPublic + Percent(speedPublic, 15f, _speedPercent);
        }
        else if (_playerStateManager.CurrentState == PlayerState.Walk)
        {
            speed = speedPublic;
        }
        else if (!_isGrounded)
        {
            speed = speedPublic - Percent(speedPublic, 60f, _speedPercent);
        }
        else
        {
            speed = speedPublic; // Idle
        }

        // 5. Движение
        Vector3 move = transform.right * x + transform.forward * z;

        // Замедление на диагонали (если нужно оставить)
        if (((x < -0.1f && z > 0.1f) || (x < -0.1f && z < -0.1f) ||
             (x > 0.1f && z > 0.1f) || (x > 0.1f && z < -0.1f)) && _isWalkModeEnabled)
        {
            speed = speedPublic / 1.3f;
        }

        controller.Move(move * speed * Time.deltaTime);

        // 6. Прыжок
        if (_jumpAction.WasPressedThisFrame() && _isGrounded && !isUseState && a)
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * _gravity);

        _velocity.y += _gravity * Time.deltaTime;
        controller.Move(_velocity * Time.deltaTime);

        // 7. Шаги (звук)
        if (_isWalkModeEnabled && _isGrounded)
        {
            _stepTimer += Time.deltaTime;

            if (_stepTimer >= 0.45f && _isGroundedStone)
            {
                PlayStoneFootstep();
                _stepTimer = 0;
            }
            if (_stepTimer >= 0.5f && _isGroundedWood)
            {
                PlayWoodFootstep();
                _stepTimer = 0;
            }
        }
    }

    private void PlayStoneFootstep()
    {
        if (StoneWalkSoundsClips != null && StoneWalkSoundsClips.Length > 0)
        {
            AudioClip randomClip = StoneWalkSoundsClips[Random.Range(0, StoneWalkSoundsClips.Length)];
            audioSource.PlayOneShot(randomClip, 0.3f);
        }
    }

    private void PlayWoodFootstep()
    {
        if (WoodWalkSoundsClips != null && WoodWalkSoundsClips.Length > 0)
        {
            AudioClip randomClip = WoodWalkSoundsClips[Random.Range(0, WoodWalkSoundsClips.Length)];
            audioSource.PlayOneShot(randomClip, 0.35f);
        }
    }

    private float Percent(float n, float percent, float outparam)
    {
        outparam = n / 100 * percent;
        return outparam;
    }
}