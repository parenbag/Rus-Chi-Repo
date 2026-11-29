using Unity.VisualScripting;
using UnityEngine;

public class HeathOnLoct : MonoBehaviour
{
    public HP _hP;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _hP.Health(40);
            this.gameObject.SetActive(false);
        }
        
    }
}
