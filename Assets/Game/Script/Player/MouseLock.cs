using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLock : MonoBehaviour
{
    [Header("Sensitivity")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float gamepadSensitivity = 150f;

    [Header("References")]
    [SerializeField] private Transform playerBody;
    [SerializeField] private InputActionAsset inputActions;

    public bool _isUse_Camera = false;

    private InputAction _lookAction;
    private float xRotation = 0f;

    // Блокировка камеры (пауза, диалог и т.д.)
    private bool _isCameraLocked = false;

    private void Awake()
    {
        if (inputActions == null)
        {
            Debug.LogError("MouseLock: поле 'Input Actions' не заполнено!", this);
            enabled = false;
            return;
        }

        var map = inputActions.FindActionMap("Player");
        if (map == null)
        {
            Debug.LogError("MouseLock: карта 'Player' не найдена!", this);
            enabled = false;
            return;
        }

        _lookAction = map.FindAction("Look");
        if (_lookAction == null)
            Debug.LogError("MouseLock: действие 'Look' не найдено!", this);
    }

    private void OnEnable()
    {
        if (inputActions == null) return;
        var map = inputActions.FindActionMap("Player");
        if (map != null) map.Enable();
    }

    private void OnDisable()
    {
        if (inputActions == null) return;
        var map = inputActions.FindActionMap("Player");
        if (map != null) map.Disable();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (_lookAction == null || _isUse_Camera || _isCameraLocked) return;

        Vector2 lookInput = _lookAction.ReadValue<Vector2>();
        float mouseX, mouseY;

        if (Mathf.Abs(lookInput.x) > 1f || Mathf.Abs(lookInput.y) > 1f)
        {
            mouseX = lookInput.x * mouseSensitivity;
            mouseY = lookInput.y * mouseSensitivity;
        }
        else
        {
            mouseX = lookInput.x * gamepadSensitivity * Time.deltaTime;
            mouseY = lookInput.y * gamepadSensitivity * Time.deltaTime;
        }

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
            playerBody.Rotate(Vector3.up * mouseX);
    }

    // === ПУБЛИЧНЫЕ МЕТОДЫ УПРАВЛЕНИЯ КАМЕРОЙ ===

    // Блокирует вращение камеры. Вызывай при паузе, диалоге, катсцене и т.д.
    public void LockCamera()
    {
        _isCameraLocked = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Разблокирует вращение камеры.
    public void UnlockCamera()
    {
        _isCameraLocked = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    // Удобный метод — переключает блокировку и возвращает новое состояние.
    public bool ToggleCameraLock()
    {
        if (_isCameraLocked) UnlockCamera();
        else LockCamera();
        return _isCameraLocked;
    }


    // Свойство для чтения состояния из других скриптов.
    public bool IsCameraLocked => _isCameraLocked;

    public void LookAtObj(GameObject targetOBJ)
    {
        if (targetOBJ == null) return;

        Vector3 direction = targetOBJ.transform.position - transform.position;
        Quaternion targetLookRotation = Quaternion.LookRotation(direction);
        Vector3 eulerAngles = targetLookRotation.eulerAngles;

        float targetXRotation = eulerAngles.x;
        if (targetXRotation > 180) targetXRotation -= 360;
        targetXRotation = Mathf.Clamp(targetXRotation, -90f, 90f);

        xRotation = Mathf.LerpAngle(xRotation, targetXRotation, Time.deltaTime * 5f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        float targetYRotation = eulerAngles.y;
        if (targetYRotation > 180) targetYRotation -= 360;

        Quaternion targetBodyRotation = Quaternion.Euler(0f, targetYRotation, 0f);

        if (playerBody != null)
            playerBody.rotation = Quaternion.Slerp(playerBody.rotation, targetBodyRotation, Time.deltaTime * 5f);
    }

    public void AltLookAround() { }
}