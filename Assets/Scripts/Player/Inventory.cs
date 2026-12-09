using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Serializable]
    public class Item { public string id; public string name; public Sprite icon; }

    public const int MaxSlots = 6;
    private readonly List<Item> items = new List<Item>();

    public event Action OnChanged;
    public IReadOnlyList<Item> Items => items;

    public bool AddItem(string id, string name, Sprite icon)
    {
        if (items.Count >= MaxSlots)
        {
            Debug.Log("Инвентарь полон");
            return false;
        }
        items.Add(new Item { id = id, name = name, icon = icon });
        Debug.Log($"Подобран: {name} ({items.Count}/{MaxSlots})");
        OnChanged?.Invoke();
        return true;
    }

    public bool HasItem(string id) => items.Exists(i => i.id == id);

    public void RemoveItem(string id)
    {
        items.RemoveAll(i => i.id == id);
        OnChanged?.Invoke();
    }
}
