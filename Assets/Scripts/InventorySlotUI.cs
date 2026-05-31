using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [Header("Элементы")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Text amountText;
    [SerializeField] private Button slotButton;

    private int _index;
    private Sprite _healthIcon;
    private Sprite _ammoIcon;

    public void Initialize(int index, Sprite healthIcon, Sprite ammoIcon)
    {
        _index = index;
        _healthIcon = healthIcon;
        _ammoIcon = ammoIcon;
    }

    public void UseItem()
    {
        if (InventoryUI.Instance != null)
        {
            InventoryUI.Instance.UseSlot(_index);
        }
    }

    public void UpdateSlot(InventorySlot slot)
    {
        if (iconImage != null)
        {
            iconImage.sprite = slot.ItemType == PickupType.Health ? _healthIcon : _ammoIcon;
            iconImage.enabled = !slot.IsEmpty;
        }

        if (amountText != null)
        {
            amountText.text = slot.IsEmpty ? "" : slot.Amount.ToString();
            amountText.enabled = !slot.IsEmpty;
        }

        if (slotButton != null)
        {
            slotButton.interactable = !slot.IsEmpty;
        }
    }
}