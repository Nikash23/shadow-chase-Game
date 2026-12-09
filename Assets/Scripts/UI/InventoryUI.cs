using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Image[] slotIcons;    // 6 Image из дочерних объектов Icon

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
        for (int i = 0; i < slotIcons.Length; i++)
        {
            bool hasItem = i < inventory.Items.Count;
            slotIcons[i].enabled = hasItem;
            if (hasItem)
                slotIcons[i].sprite = inventory.Items[i].icon;
        }
    }
}
