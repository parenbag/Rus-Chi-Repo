using System;
using TMPro;
using UnityEngine;

public class Ammo : MonoBehaviour
{
    public PlayerRes _playerRes;
    public TMP_Text ui_Ammo;


    void Start()
    {
        _playerRes.ammo = 0;
        ui_Ammo.text = Convert.ToString(_playerRes.ammo);
    }

    public void AddAmmo(int value)
    {
        _playerRes.ammo += value;
        ui_Ammo.text = Convert.ToString(_playerRes.ammo);
    }
    public void ReloadAmmo()
    {
        _playerRes.bullet = 15;
        _playerRes.ammo -= 1;

        ui_Ammo.text = Convert.ToString(_playerRes.ammo);
    }

    public void BulletCost()
    {
        _playerRes.bullet -= 1;
    }
}
