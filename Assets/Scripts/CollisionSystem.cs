using Leopotam.EcsLite;
using UnityEngine;

public class CollisionSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        var bulletPool = world.GetPool<Bullet>();
        var bulletTransformPool = world.GetPool<BulletTransform>();
        var healthPool = world.GetPool<Health>();
        var playerTransformPool = world.GetPool<PlayerTransform>();
        var enemyDeathPool = world.GetPool<EnemyDeathState>();
        var animatorPool = world.GetPool<EnemyAnimator>();
        var playerAnimatorPool = world.GetPool<PlayerAnimator>();
        var playerDeathPool = world.GetPool<PlayerDeathState>();
        var visualDeathPool = world.GetPool<EnemyVisualDeath>();

        // === ПУЛИ ИГРОКА → ВРАГИ ===
        var playerBulletFilter = world.Filter<PlayerBulletTag>()
            .Inc<Bullet>()
            .Inc<BulletTransform>()
            .End();

        foreach (var bulletEntity in playerBulletFilter)
        {
            ref var bullet = ref bulletPool.Get(bulletEntity);
            ref var bulletTrans = ref bulletTransformPool.Get(bulletEntity);
            if (bullet.GameObject == null) continue;

            Collider[] hits = Physics.OverlapSphere(bulletTrans.Position, 0.5f);
            foreach (var col in hits)
            {
                if (col.CompareTag("Enemy"))
                {
                    var enemyFilter = world.Filter<EnemyTag>()
                        .Inc<Health>()
                        .Inc<PlayerTransform>()
                        .End();

                    foreach (var enemyEntity in enemyFilter)
                    {
                        ref var enemyTrans = ref playerTransformPool.Get(enemyEntity);
                        if (enemyTrans.Transform == col.transform)
                        {
                            ref var enemyHealth = ref healthPool.Get(enemyEntity);
                            if (!enemyHealth.IsDead)
                            {
                                enemyHealth.Current -= (int)bullet.Damage;
                                if (enemyHealth.Current <= 0)
                                {
                                    enemyHealth.Current = 0;
                                    enemyHealth.IsDead = true;

                                    // 🔹 Только анимация смерти (растворение запустится позже)
                                    if (animatorPool.Has(enemyEntity))
                                    {
                                        ref var anim = ref animatorPool.Get(enemyEntity);
                                        anim.Animator.Play(anim.DeathHash, 0);
                                    }

                                    Debug.Log("💀 Враг погиб (ждем анимацию)...");
                                }
                            }
                            DestroyBullet(world, bulletEntity);
                            break;
                        }
                    }
                }
            }
        }

        // === ПУЛИ ВРАГА → ИГРОК ===
        var enemyBulletFilter = world.Filter<EnemyBulletTag>()
            .Inc<Bullet>()
            .Inc<BulletTransform>()
            .End();

        foreach (var bulletEntity in enemyBulletFilter)
        {
            ref var bullet = ref bulletPool.Get(bulletEntity);
            ref var bulletTrans = ref bulletTransformPool.Get(bulletEntity);
            if (bullet.GameObject == null) continue;

            Collider[] hits = Physics.OverlapSphere(bulletTrans.Position, 0.5f);
            foreach (var col in hits)
            {
                if (col.CompareTag("Player"))
                {
                    var playerFilter = world.Filter<PlayerTag>()
                        .Inc<Health>()
                        .End();

                    foreach (var playerEntity in playerFilter)
                    {
                        ref var playerHealth = ref healthPool.Get(playerEntity);
                        if (!playerHealth.IsDead)
                        {
                            playerHealth.Current -= (int)bullet.Damage;
                            if (playerHealth.Current <= 0)
                            {
                                playerHealth.Current = 0;
                                playerHealth.IsDead = true;

                                if (playerDeathPool.Has(playerEntity))
                                {
                                    ref var deathState = ref playerDeathPool.Get(playerEntity);
                                    deathState.IsDead = true;
                                    deathState.DeathTimer = 0f;
                                }

                                if (playerAnimatorPool.Has(playerEntity))
                                {
                                    ref var anim = ref playerAnimatorPool.Get(playerEntity);
                                    anim.Animator.Play(anim.DeathHash, 0);
                                }
                            }
                        }
                    }
                    DestroyBullet(world, bulletEntity);
                    break;
                }
            }
        }
    }

    private void DestroyBullet(EcsWorld world, int bulletEntity)
    {
        var bulletPool = world.GetPool<Bullet>();
        if (bulletPool.Has(bulletEntity))
        {
            ref var bullet = ref bulletPool.Get(bulletEntity);
            if (bullet.GameObject != null)
                GameObject.Destroy(bullet.GameObject);
        }
        world.DelEntity(bulletEntity);
    }
}