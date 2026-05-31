using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    // 🔹 Свойство для проверки состояния (нужно ShootingSystem)
    public bool IsOpen => _isOpen;

    [Header("Панель")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private List<InventorySlotUI> slotUIs = new List<InventorySlotUI>();

    [Header("Иконки")]
    [SerializeField] private Sprite healthIcon;
    [SerializeField] private Sprite ammoIcon;

    [Header("Управление")]
    [SerializeField] private KeyCode openInventoryKey = KeyCode.X;

    private Bootstrap _bootstrap;
    private bool _isOpen = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        _bootstrap = FindObjectOfType<Bootstrap>();
        if (inventoryPanel != null) inventoryPanel.SetActive(false);

        for (int i = 0; i < slotUIs.Count; i++)
            if (slotUIs[i] != null) slotUIs[i].Initialize(i, healthIcon, ammoIcon);
    }

    private void Update()
    {
        if (Input.GetKeyDown(openInventoryKey))
            ToggleInventory();
    }

    private void ToggleInventory()
    {
        _isOpen = !_isOpen;
        if (inventoryPanel != null) inventoryPanel.SetActive(_isOpen);

        // ️ Пауза игры
        Time.timeScale = _isOpen ? 0f : 1f;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }

    /// <summary>
    /// Вызывается кнопкой слота
    /// </summary>
    public void UseSlot(int index)
    {
        if (_bootstrap == null) return;

        var slots = _bootstrap.GetInventorySlots();
        if (slots == null || index >= slots.Length) return;

        var slot = slots[index];
        if (slot.IsEmpty) return;

        int value = slot.Amount * slot.ValuePerItem;

        if (slot.ItemType == PickupType.Health)
            _bootstrap.HealPlayer(value);
        else if (slot.ItemType == PickupType.Ammo)
            _bootstrap.AddAmmo(value);

        _bootstrap.ClearSlot(index);
        ForceUpdate();

        //  Обновляем HUD
        _bootstrap.UpdateHealthUI();
        _bootstrap.UpdateAmmoUI();
    }

    public void ForceUpdate()
    {
        if (_bootstrap == null) return;
        var slots = _bootstrap.GetInventorySlots();
        if (slots == null) return;

        for (int i = 0; i < slotUIs.Count && i < slots.Length; i++)
            if (slotUIs[i] != null) slotUIs[i].UpdateSlot(slots[i]);
    }

    // Для тестов
    public void AddHealth() { _bootstrap?.AddItemToInventory(PickupType.Health, 1, 25); ForceUpdate(); }
    public void AddAmmo() { _bootstrap?.AddItemToInventory(PickupType.Ammo, 1, 10); ForceUpdate(); _bootstrap?.UpdateAmmoUI(); }
}