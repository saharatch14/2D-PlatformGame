using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "NewCraftingRecipe", menuName = "Crafting/Recipe")]
public class CraftingRecipeClass : ScriptableObject
{
    [Serializable]
    private class RecipeRequire
    {
        public Item listItems;
        public int amount;
    }

    [Header("Crafting Recipe")]
    //public SlotClass[] inputItems;
    //public SlotClass outputItem;
    //private List<RecipeRequire> inputItems = new List<RecipeRequire>();
    [SerializeField] private RecipeRequire[] inputItems;
    public Item outputItem;
    //public InventorySlot[] temp;

    public bool CanCraft(InventoryManager inventory)
    {
        for (int i = 0; i < inputItems.Length; i++)
        {
            if (!inventory.Contains(inputItems[i].listItems, inputItems[i].amount))
            {
                return false;
            }
        }
        return true;
    }

    public void Craft(InventoryManager inventory)
    {
        //remove the input items from the inventory
        for (int i = 0; i < inputItems.Length; i++)
        {
            inventory.Remove(inputItems[i].listItems, inputItems[i].amount);
        }

        //add the output item to the inventory
        inventory.AddItem(outputItem);
    }
}