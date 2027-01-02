using System;
using UnityEngine;
using TMPro;

// Hangs on Canvas. Stores how many crystals the player has right now.
public class CrystalWallet : MonoBehaviour
{
    public static CrystalWallet Instance { get; private set; }

    [SerializeField] private TMP_Text crystalsText;
    [SerializeField] private string prefix = "";   // "" shows just "7" next to the crystal icon

    public int Crystals { get; private set; }        // crystals you can spend now
    public int TotalCollected { get; private set; }  // all crystals ever picked up (for light radius later)

    public event Action OnChanged;

    private void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public void Add(int amount)
    {
        Crystals += amount;
        TotalCollected += amount;
        UpdateUI();
    }

    // Returns true and removes crystals if there are enough
    public bool TrySpend(int cost)
    {
        if (Crystals < cost) return false;
        Crystals -= cost;
        UpdateUI();
        return true;
    }

    private void UpdateUI()
    {
        if (crystalsText != null) crystalsText.text = prefix + Crystals;
        OnChanged?.Invoke();
    }
}
