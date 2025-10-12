using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemoScript : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public Item[] itemsToPickup;

    // Update is called once per frame
    public void PickupItem(int id)
    {
        inventoryManager.AddItem(itemsToPickup[id]);
    }

    public void SelectCraft(int id)
    {
        inventoryManager.SetNum(id);
    }

    public void ClickCraft(int id)
    {
        inventoryManager.SetCraft();
    }
}
