using UnityEngine;

public class AmmoOnLoct : MonoBehaviour
{
    public Ammo _ammo;

    public int value = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _ammo.AddAmmo(value);
            this.gameObject.SetActive(false);
        }
        
    }
}
