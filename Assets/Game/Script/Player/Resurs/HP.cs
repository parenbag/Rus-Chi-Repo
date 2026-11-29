using UnityEngine;
using TMPro;
using System;

public class HP : MonoBehaviour
{
    public PlayerRes _playerRes;

    public TMP_Text ui_HP;



    
    void Start()
    {
        _playerRes.hp = 100;
        ui_HP.text = Convert.ToString(_playerRes.hp);   
    }

    
    public void Damage(int damage)
    {
        _playerRes.hp -= damage;
        ui_HP.text = Convert.ToString(_playerRes.hp);

    }

    public void Health(int health)
    {
        _playerRes.hp += health;
        ui_HP.text = Convert.ToString(_playerRes.hp);
    }
}
