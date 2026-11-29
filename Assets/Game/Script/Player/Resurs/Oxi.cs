using TMPro;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class Oxi : MonoBehaviour
{
    public OXRlocate _oXRlocate;

    public PlayerRes _playerRes;
    public Scrollbar scrOxi;

    void Start()
    {
        _playerRes.oxi = 0.2f;
        scrOxi.size = Mathf.Clamp01(_playerRes.oxi);
    }

    
    void Update()
    {
        if (Keyboard.current.spaceKey.isPressed && _playerRes.oxi < 1 && _oXRlocate.enter)
        {
            _playerRes.oxi += 0.7f * Time.deltaTime;
            scrOxi.size = Mathf.Clamp01(_playerRes.oxi);
        }
        
        else if (_playerRes.oxi > 0.2f)
        {
            _playerRes.oxi -= 0.2f * Time.deltaTime;
            scrOxi.size = Mathf.Clamp01(_playerRes.oxi);
        }
        
    }



}
