using UnityEngine;

public class PickupItemMono : MonoBehaviour
{
    [Header("Тип предмета")]
    [SerializeField] private PickupType pickupType;

    [Header("Значение одного предмета")]
    [SerializeField] private int valuePerItem = 25;

    [Header("Звук и эффекты")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private GameObject pickupEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // ✅ Замени FindObjectOfType на FindFirstObjectByType
        Bootstrap bootstrap = FindFirstObjectByType<Bootstrap>();
        if (bootstrap == null)
        {
            Debug.LogError("❌ Bootstrap не найден!");
            return;
        }

        bool added = bootstrap.AddItemToInventory(pickupType, 1, valuePerItem);

        if (added)
        {
            Debug.Log($"🎒 Добавлено: {pickupType} (1 шт, значение={valuePerItem})");

            if (InventoryUI.Instance != null)
                InventoryUI.Instance.ForceUpdate();

            if (pickupEffect != null)
                Instantiate(pickupEffect, transform.position, Quaternion.identity);
            if (pickupSound != null)
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);

            Destroy(gameObject);
        }
        else
        {
            Debug.LogWarning("⚠️ Инвентарь полон!");
        }
    }
}