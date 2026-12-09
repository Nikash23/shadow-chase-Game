using UnityEngine;

public class LockedDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private string requiredItemId = "key_doll";
    [SerializeField] private AudioClip openSFX;

    public string Prompt => "E — открыть";

    public void Interact(GameObject interactor)
    {
        if (!interactor.TryGetComponent(out Inventory inv)) return;

        if (!inv.HasItem(requiredItemId))
        {
            Debug.Log("Закрыто. Нужен предмет.");
            return;
        }

        inv.RemoveItem(requiredItemId);
        if (openSFX != null) AudioSource.PlayClipAtPoint(openSFX, transform.position);
        gameObject.SetActive(false);   // дверь исчезает, проход свободен
    }
}