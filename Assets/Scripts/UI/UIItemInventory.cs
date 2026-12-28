using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SearchService;
using UnityEngine.UI;
using UnityEngine.Localization;

public class UIItemInventory : MonoBehaviour
{
    [SerializeField]
    private GameObject itemsListParent;
    [SerializeField]
    private Button nextEquipmentPageButton;
    [SerializeField]
    private Button previousEquipmentPageButton;
    [SerializeField]
    private SerializedDictionary<PlayerItem.ItemSlotType, UIItemSlot> equippedSlots;
    [SerializeField]
    private Text statsText;
    [SerializeField]
    private LocalizedString statsString;

    private PlayerItemsInventory inventory;
    private PlayerStats stats;
    private UIItemSlot[] inventorySlots;

    int equipmentPage = 0;

    private void Start()
    {
        inventorySlots ??= itemsListParent.GetComponentsInChildren<UIItemSlot>();
    }

    public void OnMenuEnabled()
    {
        inventory = FindObjectOfType<PlayerItemsInventory>();
        stats = FindObjectOfType<PlayerStats>();
        inventorySlots ??= itemsListParent.GetComponentsInChildren<UIItemSlot>();

        equipmentPage = 0;
        previousEquipmentPageButton.interactable = false;
        if (inventory.Items.Count <= (equipmentPage + 1) * inventorySlots.Length)
        {
            nextEquipmentPageButton.interactable = false;
        }
        else
        {
            nextEquipmentPageButton.interactable = true;
        }
        PopulateEquipment();
        PopulateInventory();

        statsText.text = string.Format(statsString.GetLocalizedString(),
            stats.SprintSpeed,
            stats.MaxStamina,
            stats.StaminaRegen,
            stats.JumpCost,
            stats.AdditionalVegetableChance,
            stats.MinigameBonus,
            stats.SenseRange);
    }

    private void PopulateInventory()
    {
        inventorySlots ??= itemsListParent.GetComponentsInChildren<UIItemSlot>();
        if (inventory.Items.Count > inventorySlots.Length)
        {
            nextEquipmentPageButton.interactable = true;
        }
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            inventorySlots[i].Item = null;
        }
        for (int i = 0; i < inventorySlots.Length && (equipmentPage * inventorySlots.Length) + i < inventory.Items.Count; i++)
        {
            inventorySlots[i].Item = inventory.Items[(equipmentPage * inventorySlots.Length) + i];
            inventorySlots[i].OnItemPressed -= EquipItem;
            inventorySlots[i].OnItemPressed += EquipItem;
        }
    }

    private void PopulateEquipment()
    {
        PlayerItem.ItemSlotType[] slots = (PlayerItem.ItemSlotType[])Enum.GetValues(typeof(PlayerItem.ItemSlotType));
        foreach (PlayerItem.ItemSlotType slot in slots)
        {
            equippedSlots[slot].Item = inventory.Slots[slot];
        }
    }

    private void EquipItem(object slotObject, ItemInstance item)
    {
        UIItemSlot slot = (UIItemSlot)slotObject;
        PlayerItem.ItemSlotType slotType = item.Item.SlotType;
        ItemInstance currentInSlot = inventory.Slots[slotType];
        inventory.Slots[slotType] = item;
        inventory.UpdateItemsInSlots();
        PopulateEquipment();
        slot.Item = currentInSlot;
        inventory.Items.Remove(item);
        inventory.Items.Add(currentInSlot);
        statsText.text = string.Format(statsString.GetLocalizedString(),
            stats.SprintSpeed,
            stats.MaxStamina,
            stats.StaminaRegen,
            stats.JumpCost,
            stats.AdditionalVegetableChance,
            stats.MinigameBonus,
            stats.SenseRange);
    }

    public void NextEquipmentPage()
    {
        inventorySlots ??= itemsListParent.GetComponentsInChildren<UIItemSlot>();
        equipmentPage++;
        PopulateInventory();

        previousEquipmentPageButton.interactable = true;
        if (inventory.Items.Count <= (equipmentPage + 1) * inventorySlots.Length)
        {
            nextEquipmentPageButton.interactable = false;
        }
    }

    public void PreviousEquipmentPage()
    {
        equipmentPage--;
        PopulateInventory();

        nextEquipmentPageButton.interactable = true;
        if (equipmentPage == 0)
        {
            previousEquipmentPageButton.interactable = false;
        }
    }
}
