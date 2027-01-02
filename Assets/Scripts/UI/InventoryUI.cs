using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Hangs on the same object as before (replace the old text).
// Same items share one slot with a counter: 3 keys = one key icon with "x3".
public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Image[] slotIcons;      // Icon inside each slot
    [SerializeField] private TMP_Text[] slotCounts;  // Count text inside each slot (can be empty)

    private class Stack { public string id; public Sprite icon; public int count; }
    private readonly List<Stack> stacks = new List<Stack>();

    private void OnEnable()
    {
        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        inventory.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        // group items by id, keeping the order they were picked up
        stacks.Clear();
        foreach (var item in inventory.Items)
        {
            Stack s = stacks.Find(x => x.id == item.id);
            if (s == null) stacks.Add(new Stack { id = item.id, icon = item.icon, count = 1 });
            else s.count++;
        }

        for (int i = 0; i < slotIcons.Length; i++)
        {
            bool has = i < stacks.Count;
            slotIcons[i].enabled = has;
            if (has) slotIcons[i].sprite = stacks[i].icon;

            if (slotCounts != null && i < slotCounts.Length && slotCounts[i] != null)
                slotCounts[i].text = has && stacks[i].count > 1 ? "x" + stacks[i].count : "";
        }
    }
}
