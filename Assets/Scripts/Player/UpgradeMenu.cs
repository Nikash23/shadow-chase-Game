using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

// Hangs on Canvas. U opens/closes the upgrade menu (the game is frozen while it is open).
// Crystals buy 4 upgrades: Run Speed, Stamina, Damage, Cooldown.
public class UpgradeMenu : MonoBehaviour
{
    public enum Stat { RunSpeed, Stamina, Damage, Cooldown }

    [Serializable]
    public class UpgradeRow
    {
        public TMP_Text nameText;    // "Run Speed"
        public TMP_Text valueText;   // "3.0 > 3.5"
        public Image[] pips;         // 3 level squares
        public GameObject costIcon;  // small crystal next to the price
        public TMP_Text costText;    // "4"
        public Button buyButton;
        public TMP_Text buyText;     // "BUY" / "MAX"
        [HideInInspector] public int level;
    }

    [Header("Links")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private PlayerController player;
    [SerializeField] private WandAttack wand;
    [SerializeField] private TMP_Text panelCrystalsText;
    [SerializeField] private Button closeButton;

    [Header("Rows")]
    [SerializeField] private UpgradeRow runSpeedRow;
    [SerializeField] private UpgradeRow staminaRow;
    [SerializeField] private UpgradeRow damageRow;
    [SerializeField] private UpgradeRow cooldownRow;

    [Header("Crystal cost of level 1, 2, 3")]
    [SerializeField] private int[] costs = { 2, 4, 6 };

    [Header("Bonus per level")]
    [SerializeField] private float runSpeedPerLevel = 0.5f;
    [SerializeField] private float staminaPerLevel = 25f;
    [SerializeField] private int damagePerLevel = 10;
    [SerializeField] private float cooldownPerLevel = 0.07f;
    [SerializeField] private float boltScalePerLevel = 0.07f;

    [Header("Look")]
    [SerializeField] private Sprite pipFull;
    [SerializeField] private Sprite pipEmpty;
    [SerializeField] private Color buyColor = new Color32(0x2F, 0xB8, 0xC8, 0xFF);
    [SerializeField] private Color buyTextColor = new Color32(0x10, 0x20, 0x2A, 0xFF);
    [SerializeField] private Color lockedColor = new Color32(0x3A, 0x34, 0x48, 0xFF);
    [SerializeField] private Color lockedTextColor = new Color32(0x7A, 0x74, 0x90, 0xFF);
    [SerializeField] private Color maxColor = new Color32(0xFF, 0xD8, 0x4A, 0xFF);
    [SerializeField] private Color maxTextColor = new Color32(0x3A, 0x2A, 0x10, 0xFF);
    [SerializeField] private Color costColor = new Color32(0xE8, 0xDC, 0xFF, 0xFF);
    [SerializeField] private Color costTooHighColor = new Color32(0xFF, 0x60, 0x60, 0xFF);

    [Header("Sounds")]
    [SerializeField] private AudioClip buyClip;
    [SerializeField] private AudioClip failClip;

    private float baseRunSpeed, baseStamina, baseCooldown, baseBoltScale;
    private int baseDamage;
    private bool isOpen;

    private int MaxLevel => costs.Length;

    private void Start()
    {
        // Inspector values on Player are the starting values
        baseRunSpeed = player.RunSpeed;
        baseStamina = player.MaxStamina;
        baseDamage = wand.Damage;
        baseCooldown = wand.Cooldown;
        baseBoltScale = wand.BoltScale;

        runSpeedRow.buyButton.onClick.AddListener(() => Buy(Stat.RunSpeed));
        staminaRow.buyButton.onClick.AddListener(() => Buy(Stat.Stamina));
        damageRow.buyButton.onClick.AddListener(() => Buy(Stat.Damage));
        cooldownRow.buyButton.onClick.AddListener(() => Buy(Stat.Cooldown));
        if (closeButton != null) closeButton.onClick.AddListener(Close);

        if (CrystalWallet.Instance != null) CrystalWallet.Instance.OnChanged += Refresh;

        upgradePanel.SetActive(false);
        Refresh();
    }

    private void OnDestroy()
    {
        if (CrystalWallet.Instance != null) CrystalWallet.Instance.OnChanged -= Refresh;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.uKey.wasPressedThisFrame)
        {
            if (isOpen) Close();
            else Open();
        }

        // keep the game frozen while the menu is open (e.g. after Resume in the pause menu)
        if (isOpen && Time.timeScale > 0f) Time.timeScale = 0f;
    }

    public void Open()
    {
        if (Time.timeScale == 0f) return; // paused, game over or win
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

        isOpen = true;
        upgradePanel.SetActive(true);
        Time.timeScale = 0f;
        Refresh();
    }

    public void Close()
    {
        isOpen = false;
        upgradePanel.SetActive(false);
        bool paused = pauseMenuPanel != null && pauseMenuPanel.activeSelf;
        if (!paused) Time.timeScale = 1f;
    }

    private void Buy(Stat stat)
    {
        UpgradeRow row = GetRow(stat);
        if (row.level >= MaxLevel) return;

        int cost = costs[row.level];
        if (CrystalWallet.Instance == null || !CrystalWallet.Instance.TrySpend(cost))
        {
            Play(failClip);
            return;
        }

        row.level++;
        Apply();
        Play(buyClip);
        Refresh();
    }

    private void Apply()
    {
        player.RunSpeed = RunSpeedAt(runSpeedRow.level);
        player.SetMaxStamina(StaminaAt(staminaRow.level));
        wand.Damage = DamageAt(damageRow.level);
        wand.BoltScale = baseBoltScale + damageRow.level * boltScalePerLevel;
        wand.Cooldown = CooldownAt(cooldownRow.level);
    }

    private float RunSpeedAt(int lvl) => baseRunSpeed + lvl * runSpeedPerLevel;
    private float StaminaAt(int lvl) => baseStamina + lvl * staminaPerLevel;
    private int DamageAt(int lvl) => baseDamage + lvl * damagePerLevel;
    private float CooldownAt(int lvl) => Mathf.Max(0.05f, baseCooldown - lvl * cooldownPerLevel);

    private void Refresh()
    {
        int crystals = CrystalWallet.Instance != null ? CrystalWallet.Instance.Crystals : 0;
        if (panelCrystalsText != null) panelCrystalsText.text = crystals.ToString();

        int a = runSpeedRow.level, b = staminaRow.level, c = damageRow.level, d = cooldownRow.level;
        SetRow(runSpeedRow, "Run Speed", RunSpeedAt(a).ToString("0.0"), RunSpeedAt(a + 1).ToString("0.0"), crystals);
        SetRow(staminaRow, "Stamina", StaminaAt(b).ToString("0"), StaminaAt(b + 1).ToString("0"), crystals);
        SetRow(damageRow, "Damage", DamageAt(c).ToString(), DamageAt(c + 1).ToString(), crystals);
        SetRow(cooldownRow, "Cooldown", CooldownAt(d).ToString("0.00") + "s", CooldownAt(d + 1).ToString("0.00") + "s", crystals);
    }

    private void SetRow(UpgradeRow row, string title, string now, string next, int crystals)
    {
        bool max = row.level >= MaxLevel;
        int cost = max ? 0 : costs[row.level];
        bool enough = !max && crystals >= cost;

        if (row.nameText != null) row.nameText.text = title;
        if (row.valueText != null) row.valueText.text = max ? now : $"{now} > {next}";

        // level squares: filled for bought levels, empty for the rest
        if (row.pips != null)
            for (int i = 0; i < row.pips.Length; i++)
                if (row.pips[i] != null) row.pips[i].sprite = i < row.level ? pipFull : pipEmpty;

        // price: hidden at MAX, red if not enough crystals
        if (row.costIcon != null) row.costIcon.SetActive(!max);
        if (row.costText != null)
        {
            row.costText.text = max ? "" : cost.ToString();
            row.costText.color = enough ? costColor : costTooHighColor;
        }

        // button: cyan BUY / grey BUY / gold MAX
        if (row.buyText != null)
        {
            row.buyText.text = max ? "MAX" : "BUY";
            row.buyText.color = max ? maxTextColor : (enough ? buyTextColor : lockedTextColor);
        }
        if (row.buyButton != null)
        {
            row.buyButton.interactable = enough;
            if (row.buyButton.image != null)
                row.buyButton.image.color = max ? maxColor : (enough ? buyColor : lockedColor);
        }
    }

    private UpgradeRow GetRow(Stat stat)
    {
        switch (stat)
        {
            case Stat.RunSpeed: return runSpeedRow;
            case Stat.Stamina: return staminaRow;
            case Stat.Damage: return damageRow;
            default: return cooldownRow;
        }
    }

    private void Play(AudioClip clip)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX2D(clip);
    }
}
