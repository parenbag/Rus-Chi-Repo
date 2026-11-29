using UnityEngine;

public class ItemOnPlace : MonoBehaviour
{
    public Inv _inv;
    public GameObject Item;

   void Start()
    {
        Item.SetActive(false);
    }
    public void OnPickUp()
    {
        _inv.AddItem(Item);
        this.gameObject.SetActive(false);
    }
}
