using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inv : MonoBehaviour
{
    

    public List<GameObject> items = new List<GameObject>();
    public void AddItem(GameObject newItem)
    {
        if (!items.Contains(newItem))
        {
            items.Add(newItem);
        }
    }

    
    public void ActivateItem(int index)
    {
        
        if (index < 0 || index >= items.Count) return;

        for (int i = 0; i < items.Count; i++)
        {
            
            items[i].SetActive(i == index);
        }
    }


    private void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            ActivateItem(0);
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            ActivateItem(1);
        }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            ActivateItem(2);
        }
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            ActivateItem(3);
        }
    }
}
