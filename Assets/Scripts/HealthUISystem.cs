using Leopotam.EcsLite;
using UnityEngine;

public class HealthUISystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();
        var healthPool = world.GetPool<Health>();

        var playerFilter = world.Filter<Health>()
            .Inc<PlayerTag>()
            .End();

        foreach (var playerEntity in playerFilter)
        {
            ref var health = ref healthPool.Get(playerEntity);

            // Обновляем через синглтон
            if (HealthUI.Instance != null)
            {
                HealthUI.Instance.UpdateHealth(health.Current, health.Max);
            }
        }
    }
}