using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemId = "key_doll";
    [SerializeField] private string itemName = "Ключ";
    [SerializeField] private Sprite icon;
    [SerializeField] private AudioClip pickupSFX;

    public string Prompt => "E — взять";

    public void Interact(GameObject interactor)
    {
        if (!interactor.TryGetComponent(out Inventory inv)) return;
        if (!inv.AddItem(itemId, itemName, icon)) return;

        if (pickupSFX != null) AudioSource.PlayClipAtPoint(pickupSFX, transform.position);
        Destroy(gameObject);
    }
}