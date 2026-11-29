using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRayPickup : MonoBehaviour
{
    public Inv inventory; 
    public float distance = 3f;       

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            
            Ray ray = new Ray(transform.position, transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, distance))
            {
                if (hit.collider.TryGetComponent(out ItemOnPlace item))
                {
                    item.OnPickUp();
                    
                }
                else if (hit.collider.TryGetComponent(out DoorCase door))
                {
                    if (!door._door)
                    {
                        door.DoorOpen();
                    }
                    else if (door._door)
                    {
                        door.DoorClose();
                    }
                    

                }
            }
        }
    }
}
