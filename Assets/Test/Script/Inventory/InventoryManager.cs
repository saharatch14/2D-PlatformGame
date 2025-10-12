using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Progress;

public class InventoryManager : MonoBehaviour
{
    public int maxStackedItems = 10;
    public InventorySlot[] inventorySlots;
    public InventorySlot[] hotbarSlots;
    public GameObject InventoryItemPrefab;

    [SerializeField] private List<CraftingRecipeClass> craftingRecipes = new List<CraftingRecipeClass>();


    public GameObject InventoryMenu;
    public GameObject CraftingMenu;
    private bool menuActivated;

    //int selectedSlot = -1;
    int selectedSlot = 0;
    int selectedCraftSlot = 0;

    void Start()
    {
        InventoryMenu.SetActive(false);
        CraftingMenu.SetActive(false);
        menuActivated = false;
        ChangeSelectedSlot(0);
    }

    void Update()
    {
        if (Input.inputString != null)
        {
            bool isNumber = int.TryParse(Input.inputString, out int number);
            if (isNumber && number > 0 && number < 8)
            {
                ChangeSelectedSlot(number - 1);
            }
        }

        if (Input.GetAxis("Mouse ScrollWheel") > 0) //scrolling up
        {
            ChangeSelectedSlot(Mathf.Clamp(selectedSlot + 1, 0, hotbarSlots.Length - 1));
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0) //scrolling down
        {
            ChangeSelectedSlot(Mathf.Clamp(selectedSlot - 1, 0, hotbarSlots.Length - 1));
        }


        if (Input.GetButtonDown("Inventory") && menuActivated)
        {
            InventoryMenu.SetActive(false);
            menuActivated = false;
        }

        else if (Input.GetButtonDown("Inventory") && !menuActivated)
        {
            InventoryMenu.SetActive(true);
            menuActivated = true;
        }

        if (Input.GetButtonDown("Crafting") && menuActivated)
        {
            CraftingMenu.SetActive(false);
            menuActivated = false;
        }

        else if (Input.GetButtonDown("Crafting") && !menuActivated)
        {
            CraftingMenu.SetActive(true);
            menuActivated = true;
        }
    }

    public InventorySlot[] getInventorySlot()
    {
        return inventorySlots;
    }

    void ChangeSelectedSlot(int newValue)
    {
        if (selectedSlot >= 0)
        {
            inventorySlots[selectedSlot].Deselect();
        }

        inventorySlots[newValue].Select();
        selectedSlot = newValue;
    }

    public bool AddItem(Item item)
    {

        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot != null &&
                itemInSlot.item == item &&
                itemInSlot.count < maxStackedItems)
            {
                itemInSlot.count++;
                itemInSlot.RefreshCount();
                return true;
            }
        }

        // Find any empty slot
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot == null)
            {
                SpawnNewItem(item, slot);
                return true;
            }
        }

        return false;
    }

    void SpawnNewItem(Item item, InventorySlot slot)
    {
        GameObject newItemGo = Instantiate(InventoryItemPrefab, slot.transform);
        InventoryItem inventoryItem = newItemGo.GetComponent<InventoryItem>();
        inventoryItem.InitialiseItem(item);

    }

    public Item GetSelectedItem(bool use)
    {
        InventorySlot slot = inventorySlots[selectedSlot];
        InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
        if (itemInSlot != null)
        {
            Item item = itemInSlot.item;
            if (use == true)
            {
                itemInSlot.count--;
                if (itemInSlot.count <= 0)
                {
                    Destroy(itemInSlot.gameObject);
                }
                else
                {
                    itemInSlot.RefreshCount();
                }
            }
            return item;
        }

        return null;
    }

    public bool Remove(Item item, int quantity)
    {
        //InventorySlot slot = inventorySlots[selectedSlot];
        //InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
        // items.Remove(item);
        //InventorySlot temp = Contains(item);
        /*InventorySlot tempslot = Contains(item);
        InventoryItem tempitemInSlot = tempslot.GetComponentInChildren<InventoryItem>();
        if (tempslot != null)
        {
            if (tempitemInSlot.count > 1)
            {
                tempitemInSlot.count -= quantity;
                if(tempitemInSlot.count <= 0)
                {
                    tempitemInSlot.count = 0;
                }
            }
            else
            {
                int slotToRemoveIndex = 0;

                for (int i = 0; i < inventorySlots.Length; i++)
                {
                    InventoryItem itemInSlot = inventorySlots[i].GetComponentInChildren<InventoryItem>();
                    if (itemInSlot.item == item)
                    {
                        slotToRemoveIndex = i;
                        break;
                    }
                }
                inventorySlots[slotToRemoveIndex].GetComponentInChildren<InventoryItem>().count -= quantity;
                if (inventorySlots[slotToRemoveIndex].GetComponentInChildren<InventoryItem>().count <= 0)
                {
                    inventorySlots[slotToRemoveIndex].GetComponentInChildren<InventoryItem>().count = 0;
                }
            }
        }*/
        int remind = quantity;
        //InventoryItem tempitemInSlot = tempslot.GetComponentInChildren<InventoryItem>();
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot != null && itemInSlot.item == item && remind > 0)
            {
                remind -= itemInSlot.count;
                if (remind <= 0 && itemInSlot.count == 10)
                {
                    itemInSlot.count -= quantity;
                }
                else
                {
                    itemInSlot.count -= remind;
                }

                if (itemInSlot.count <= 0 && remind > 0)
                {
                    Destroy(itemInSlot.gameObject);
                }
                else
                {
                    itemInSlot.RefreshCount();
                }
            }
            else
            {
                continue;
            }
        }

        //RefreshUI();
        return true;
    }

    public InventorySlot Contains(Item item)
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot != null && itemInSlot.item == item)
            {
                return slot;
            }
        }
        return null;
    }

    public bool Contains(Item item, int quantity)
    {
        int haveleft = 0;
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            //haveleft += itemInSlot.count;
            if (itemInSlot != null && itemInSlot.item == item /*&& haveleft >= quantity*/)
            {
                return true;
            }
        }
        return false;
    }

    public void Craft(CraftingRecipeClass recipe)
    {
        if (recipe.CanCraft(this))
            recipe.Craft(this);
        else
            Debug.Log("Can't craft item");
    }

    public void SetCraft()
    {
        Craft(craftingRecipes[selectedCraftSlot]);
    }

    public void SetNum(int num)
    {
        selectedCraftSlot = num;
    }
}