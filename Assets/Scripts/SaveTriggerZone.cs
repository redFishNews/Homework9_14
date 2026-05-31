using UnityEngine;

public class SaveTriggerZone : MonoBehaviour
{
    private void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.magenta;
        }

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("🟣 РОЗОВЫЙ куб — СОХРАНЕНИЕ!");

            var bootstrap = FindFirstObjectByType<Bootstrap>();
            if (bootstrap != null)
            {
                bootstrap.TriggerSave();
            }
        }
    }
}