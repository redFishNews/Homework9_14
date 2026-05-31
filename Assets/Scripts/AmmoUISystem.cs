using Leopotam.EcsLite;
using UnityEngine;

public class AmmoUISystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();
        var ammoPool = world.GetPool<Ammo>();

        var playerFilter = world.Filter<Ammo>()
            .Inc<PlayerTag>()
            .End();

        foreach (var playerEntity in playerFilter)
        {
            ref var ammo = ref ammoPool.Get(playerEntity);

            if (AmmoUI.Instance != null)
            {
                AmmoUI.Instance.UpdateAmmo(ammo.Current, ammo.Max);

                // ❌ Убрали вызов FlashLowAmmo()
            }
        }
    }
}