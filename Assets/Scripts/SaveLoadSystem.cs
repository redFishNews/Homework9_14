using Leopotam.EcsLite;
using UnityEngine;

public class SaveLoadSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();
        var healthPool = world.GetPool<Health>();
        var saveTriggerPool = world.GetPool<SaveTrigger>();

        var playerFilter = world.Filter<Health>()
            .Inc<PlayerTag>()
            .End();

        foreach (var playerEntity in playerFilter)
        {
            ref var health = ref healthPool.Get(playerEntity);

            if (saveTriggerPool.Has(playerEntity))
            {
                ref var trigger = ref saveTriggerPool.Get(playerEntity);

                if (trigger.ShouldSave)
                {
                    LocalSaveManager.Instance.SaveHealthData(health.Current, health.Max, "DogPlayer");
                    trigger.ShouldSave = false;
                }
            }
        }
    }
}