using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int hp_enemy;


    
    void Start()
    {
        hp_enemy = 60;
    }

    void Update()
    {
        if (hp_enemy <1)
        {
            this.gameObject.SetActive(false);
        }
    }

    public void TakeDamage(int dmg)
    {
        hp_enemy -= dmg;
    }
}
