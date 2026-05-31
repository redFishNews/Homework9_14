using UnityEngine;

public class Trap : MonoBehaviour
{
    [Header("Урон ловушки")]
    [SerializeField] private int damage = 10;

    [Header("Эффекты")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private GameObject hitEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Bootstrap bootstrap = FindFirstObjectByType<Bootstrap>();
        if (bootstrap == null)
        {
            Debug.LogError("❌ Bootstrap не найден!");
            return;
        }

        // 🔹 Наносим урон через Bootstrap
        bootstrap.DamagePlayer(damage);
        Debug.Log($"💀 Ловушка: -{damage} HP");

        // 🔹 Эффекты
        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        if (hitSound != null)
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
    }
}