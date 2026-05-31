using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAiSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();
        var navPool = world.GetPool<NavAgentRef>();
        var patrolPool = world.GetPool<PatrolData>();
        var targetPool = world.GetPool<TargetRef>();
        var transformPool = world.GetPool<PlayerTransform>();
        var shooterPool = world.GetPool<Shooter>();
        var animatorPool = world.GetPool<EnemyAnimator>();
        var firePointPool = world.GetPool<EnemyFirePoint>();
        var healthPool = world.GetPool<Health>();
        var deathPool = world.GetPool<EnemyDeathState>();

        var filter = world.Filter<EnemyTag>()
            .Inc<NavAgentRef>().Inc<PatrolData>().Inc<TargetRef>()
            .Inc<Shooter>().Inc<PlayerTransform>().Inc<Health>()
            .End();

        foreach (var entity in filter)
        {
            ref var health = ref healthPool.Get(entity);
            if (health.IsDead)
            {
                if (deathPool.Has(entity))
                {
                    ref var deathState = ref deathPool.Get(entity);
                    deathState.DeathTimer += Time.deltaTime;
                }
                continue;
            }

            ref var nav = ref navPool.Get(entity);
            ref var patrol = ref patrolPool.Get(entity);
            ref var target = ref targetPool.Get(entity);
            ref var trans = ref transformPool.Get(entity);
            ref var shooter = ref shooterPool.Get(entity);

            if (target.TargetTransform == null || nav.Agent == null) continue;

            Vector3 playerPos = target.TargetTransform.position;
            Vector3 enemyPos = trans.Transform.position;
            float dist = Vector3.Distance(enemyPos, playerPos);

            int desiredHash = 0;
            bool hasAnim = animatorPool.Has(entity);
            if (hasAnim)
            {
                ref var anim = ref animatorPool.Get(entity);
                desiredHash = anim.IdleHash;

                if (dist <= patrol.DetectionRange)
                {
                    Vector3 lookDir = playerPos - enemyPos;
                    lookDir.y = 0;
                    if (lookDir.magnitude > 0.01f)
                    {
                        Quaternion baseRot = Quaternion.LookRotation(lookDir, Vector3.up);
                        trans.Transform.rotation = baseRot * Quaternion.Euler(0f, patrol.AimOffsetAngle, 0f);
                    }

                    if (dist <= patrol.AttackRange)
                    {
                        nav.Agent.isStopped = true;
                        if (Time.time >= shooter.LastFireTime + shooter.FireRate)
                        {
                            ShootAtTarget(world, entity, target.TargetTransform, shooter.BulletPrefab, firePointPool);
                            shooter.LastFireTime = Time.time;
                        }
                        desiredHash = anim.ShootHash;
                    }
                    else if (dist <= patrol.ChaseRange)
                    {
                        nav.Agent.isStopped = false;
                        nav.Agent.SetDestination(playerPos);
                        desiredHash = anim.WalkHash;
                    }
                    else
                    {
                        nav.Agent.isStopped = true;
                    }
                }
                else
                {
                    nav.Agent.isStopped = false;
                    patrol.WaitTimer = 0f;

                    if (patrol.Waypoints != null && patrol.Waypoints.Length > 0)
                    {
                        Transform wp = patrol.Waypoints[patrol.CurrentIndex];
                        nav.Agent.SetDestination(wp.position);

                        Vector3 moveDir = wp.position - enemyPos;
                        moveDir.y = 0;
                        if (moveDir.magnitude > 0.01f)
                        {
                            trans.Transform.rotation = Quaternion.LookRotation(moveDir, Vector3.up);
                        }

                        if (!nav.Agent.pathPending && nav.Agent.remainingDistance < 0.5f)
                        {
                            patrol.CurrentIndex = (patrol.CurrentIndex + 1) % patrol.Waypoints.Length;
                            patrol.WaitTimer = 2.0f;
                            desiredHash = anim.IdleHash;
                        }
                        else
                        {
                            desiredHash = anim.WalkHash;
                        }
                    }
                }

                if (anim.Animator != null)
                {
                    var stateInfo = anim.Animator.GetCurrentAnimatorStateInfo(0);
                    if (stateInfo.shortNameHash != desiredHash)
                    {
                        anim.Animator.Play(desiredHash, 0);
                    }
                }
            }
        }
    }

    private void ShootAtTarget(EcsWorld world, int enemyEntity, Transform target, GameObject bulletPrefab, EcsPool<EnemyFirePoint> firePointPool)
    {
        Vector3 spawnPos;
        if (firePointPool.Has(enemyEntity))
        {
            ref var fp = ref firePointPool.Get(enemyEntity);
            spawnPos = fp.Transform.position;
        }
        else
        {
            spawnPos = world.GetPool<PlayerTransform>().Get(enemyEntity).Transform.position;
        }

        Vector3 targetPos = target.position + Vector3.up * 1f;
        Vector3 direction = (targetPos - spawnPos).normalized;

        GameObject bulletObj = Object.Instantiate(bulletPrefab, spawnPos, Quaternion.LookRotation(direction));
        int bulletEntity = world.NewEntity();

        ref var bullet = ref world.GetPool<Bullet>().Add(bulletEntity);
        bullet.Speed = 12f;
        bullet.Damage = 10f;
        bullet.LifeTime = 3f;
        bullet.GameObject = bulletObj;

        ref var bTrans = ref world.GetPool<BulletTransform>().Add(bulletEntity);
        bTrans.Position = spawnPos;
        bTrans.Direction = direction;

        world.GetPool<EnemyBulletTag>().Add(bulletEntity);
    }
}