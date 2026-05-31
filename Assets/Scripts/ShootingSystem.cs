using Leopotam.EcsLite;
using UnityEngine;

public class ShootingSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        // 🔹 БЛОКИРОВКА: пауза или инвентарь
        if (Time.timeScale == 0f || (InventoryUI.Instance != null && InventoryUI.Instance.IsOpen))
            return;

        var world = systems.GetWorld();
        var shooterPool = world.GetPool<Shooter>();
        var directionPool = world.GetPool<ShootDirection>();
        var firePointPool = world.GetPool<FirePoint>();
        var bulletPool = world.GetPool<Bullet>();
        var bulletTransformPool = world.GetPool<BulletTransform>();
        var ammoPool = world.GetPool<Ammo>();
        var playerTransformPool = world.GetPool<PlayerTransform>();

        var filter = world.Filter<Shooter>()
            .Inc<ShootDirection>()
            .Inc<FirePoint>()
            .Inc<PlayerTransform>()
            .Inc<PlayerTag>()
            .End();

        foreach (var entity in filter)
        {
            ref var shooter = ref shooterPool.Get(entity);
            ref var direction = ref directionPool.Get(entity);
            ref var firePoint = ref firePointPool.Get(entity);
            ref var playerTrans = ref playerTransformPool.Get(entity);

            // 🔹 ОДИНОЧНОЕ НАВЕДЕНИЕ ПО Q
            if (Input.GetKeyDown(KeyCode.Q))
            {
                SnapAimOnce(playerTrans.Transform.position, ref direction);
            }

            // Проверка патронов
            bool hasAmmo = false;
            int ammoEntity = -1;
            var ammoFilter = world.Filter<Ammo>().Inc<PlayerTag>().End();
            foreach (var ae in ammoFilter)
            {
                if (ammoPool.Get(ae).Current > 0)
                {
                    hasAmmo = true;
                    ammoEntity = ae;
                    break;
                }
            }

            // Стрельба
            if (Input.GetMouseButton(0) && hasAmmo && Time.time - shooter.LastFireTime >= shooter.FireRate)
            {
                shooter.LastFireTime = Time.time;

                if (ammoEntity != -1)
                {
                    ref var ammo = ref ammoPool.Get(ammoEntity);
                    ammo.Current--;
                    Bootstrap bootstrap = Object.FindObjectOfType<Bootstrap>();
                    bootstrap?.UpdateAmmoUI();
                }

                Vector3 spawnPos = firePoint.Transform.position;
                Quaternion spawnRot = Quaternion.LookRotation(direction.Direction, Vector3.up);

                GameObject bulletObj = Object.Instantiate(shooter.BulletPrefab, spawnPos, spawnRot);
                bulletObj.transform.SetParent(null);
                bulletObj.transform.position = spawnPos;

                int bulletEntity = world.NewEntity();

                ref var bullet = ref bulletPool.Add(bulletEntity);
                bullet.Speed = 20f;
                bullet.Damage = 10f;
                bullet.LifeTime = 5f;
                bullet.GameObject = bulletObj;

                ref var bTrans = ref bulletTransformPool.Add(bulletEntity);
                bTrans.Position = spawnPos;
                bTrans.Direction = direction.Direction;

                world.GetPool<PlayerBulletTag>().Add(bulletEntity);
            }

            // 🔹 ЗАЩИТА ОТ ДВОЙНОГО СРАБАТЫВАНИЯ
            // Обрабатываем только первую найденную сущность игрока
            break;
        }
    }

    /// <summary>
    /// 🔹 Мгновенно наводит прицел на ближайшего врага (радиус 25м). Срабатывает строго 1 раз.
    /// </summary>
    private void SnapAimOnce(Vector3 playerPos, ref ShootDirection direction)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDist = Mathf.Infinity;
        Vector3 bestDir = direction.Direction;

        foreach (var enemy in enemies)
        {
            float dist = Vector3.Distance(playerPos, enemy.transform.position);
            if (dist < closestDist && dist < 25f)
            {
                closestDist = dist;
                bestDir = (enemy.transform.position - playerPos).normalized;
            }
        }

        direction.Direction = bestDir;
    }
}