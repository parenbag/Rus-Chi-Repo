using UnityEngine;

public class ItemOnPlace : MonoBehaviour
{
    public Inv _inv;
    public GameObject Item;
    public void OnPickUp()
    {
        _inv.AddItem(Item);
        this.gameObject.SetActive(false);
    }
}
