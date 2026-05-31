using Leopotam.EcsLite;
using UnityEngine;

public class BulletMovementSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        var bulletPool = world.GetPool<Bullet>();
        var transformPool = world.GetPool<BulletTransform>();
        var homingPool = world.GetPool<HomingTarget>();
        var homingTagPool = world.GetPool<HomingBullet>();

        // Фильтр: пули игрока
        var playerBulletFilter = world.Filter<PlayerBulletTag>()
            .Inc<Bullet>()
            .Inc<BulletTransform>()
            .End();

        foreach (var entity in playerBulletFilter)
        {
            ref var bullet = ref bulletPool.Get(entity);
            ref var bulletTrans = ref transformPool.Get(entity);

            // 🎯 Логика автонаведения
            if (homingTagPool.Has(entity) && homingPool.Has(entity))
            {
                ref var homing = ref homingPool.Get(entity);
                if (homing.Target != null)
                {
                    Vector3 targetDir = (homing.Target.position - bulletTrans.Position).normalized;
                    bulletTrans.Direction = Vector3.Slerp(bulletTrans.Direction, targetDir, Time.deltaTime * homing.TurnSpeed);
                }
            }

            // Движение пули
            bulletTrans.Position += bulletTrans.Direction * bullet.Speed * Time.deltaTime;
            bullet.LifeTime -= Time.deltaTime;

            // Обновляем визуал
            if (bullet.GameObject != null)
            {
                bullet.GameObject.transform.position = bulletTrans.Position;
                bullet.GameObject.transform.rotation = Quaternion.LookRotation(bulletTrans.Direction);
            }

            // Удаление по времени
            if (bullet.LifeTime <= 0f)
            {
                if (bullet.GameObject != null)
                    GameObject.Destroy(bullet.GameObject);
                world.DelEntity(entity);
            }
        }

        // Фильтр: пули врага (без автонаведения)
        var enemyBulletFilter = world.Filter<EnemyBulletTag>()
            .Inc<Bullet>()
            .Inc<BulletTransform>()
            .End();

        foreach (var entity in enemyBulletFilter)
        {
            ref var bullet = ref bulletPool.Get(entity);
            ref var bulletTrans = ref transformPool.Get(entity);

            bulletTrans.Position += bulletTrans.Direction * bullet.Speed * Time.deltaTime;
            bullet.LifeTime -= Time.deltaTime;

            if (bullet.GameObject != null)
            {
                bullet.GameObject.transform.position = bulletTrans.Position;
                bullet.GameObject.transform.rotation = Quaternion.LookRotation(bulletTrans.Direction);
            }

            if (bullet.LifeTime <= 0f)
            {
                if (bullet.GameObject != null)
                    GameObject.Destroy(bullet.GameObject);
                world.DelEntity(entity);
            }
        }
    }
}