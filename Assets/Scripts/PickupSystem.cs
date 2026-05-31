using Leopotam.EcsLite;
using UnityEngine;

public class PickupSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        var pickupPool = world.GetPool<PickupItem>();
        var healthPool = world.GetPool<Health>();
        var ammoPool = world.GetPool<Ammo>();
        var playerTransformPool = world.GetPool<PlayerTransform>();

        var filter = world.Filter<PickupTag>()
            .Inc<PickupItem>()
            .End();

        foreach (var pickupEntity in filter)
        {
            ref var pickup = ref pickupPool.Get(pickupEntity);
            if (pickup.GameObject == null) continue;

            var playerFilter = world.Filter<PlayerTransform>()
                .Inc<Health>()
                .Inc<Ammo>()  // 🔹 Добавлено!
                .End();

            foreach (var playerEntity in playerFilter)
            {
                ref var playerTrans = ref playerTransformPool.Get(playerEntity);

                float distance = Vector3.Distance(
                    pickup.GameObject.transform.position,
                    playerTrans.Transform.position);

                if (distance < 1.5f)  // Дистанция подбора
                {
                    ApplyPickup(world, playerEntity, ref pickup);

                    if (pickup.GameObject != null)
                        GameObject.Destroy(pickup.GameObject);

                    world.DelEntity(pickupEntity);
                    Debug.Log($"✅ Подобрал: {pickup.Type} (+{pickup.Amount})");
                    break;
                }
            }
        }
    }

    private void ApplyPickup(EcsWorld world, int playerEntity, ref PickupItem pickup)
    {
        if (pickup.Type == PickupType.Health)
        {
            if (world.GetPool<Health>().Has(playerEntity))
            {
                ref var health = ref world.GetPool<Health>().Get(playerEntity);
                health.Current = Mathf.Min(health.Current + pickup.Amount, health.Max);
                Debug.Log($"❤️ Здоровье: {health.Current - pickup.Amount} → {health.Current}");
            }
        }
        else if (pickup.Type == PickupType.Ammo)
        {
            if (world.GetPool<Ammo>().Has(playerEntity))
            {
                ref var ammo = ref world.GetPool<Ammo>().Get(playerEntity);
                ammo.Current = Mathf.Min(ammo.Current + pickup.Amount, ammo.Max);
                Debug.Log($"🔫 Патроны: {ammo.Current - pickup.Amount} → {ammo.Current}");
            }
        }
    }
}