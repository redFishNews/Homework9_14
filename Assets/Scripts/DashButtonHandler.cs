using UnityEngine;
using Leopotam.EcsLite;

public class DashButtonHandler : MonoBehaviour
{
    private EcsWorld world;

    private void Start()
    {
        // Новый API Unity 6 (вместо FindObjectOfType)
        var bootstrap = FindFirstObjectByType<Bootstrap>();
        if (bootstrap != null)
        {
            world = bootstrap.GetWorld();
            Debug.Log("DashButtonHandler подключён к ECS!");
        }
        else
        {
            Debug.LogError("Не найден Bootstrap в сцене!");
        }
    }

    public void OnDashPressed()
    {
        if (world != null)
        {
            var dashInputPool = world.GetPool<DashInput>();
            var filter = world.Filter<DashInput>().End();

            foreach (var entity in filter)
            {
                ref var dashInput = ref dashInputPool.Get(entity);
                dashInput.IsPressed = true;
            }

            Debug.Log("РЫВОК!");
        }
        else
        {
            Debug.Log("⚠ ECS мир не найден!");
        }
    }
}