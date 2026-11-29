using UnityEngine;


public class OXRlocate : MonoBehaviour
{
    public bool enter;


    public void OnTriggerEnter(Collider other)
    {
        enter = true;
    }

    public void OnTriggerExit(Collider other)
    {
        enter = false;
    }
}
