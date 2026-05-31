using Leopotam.EcsLite;
using UnityEngine;

public class PlayerMoveSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        var moveInputPool = world.GetPool<MoveInput>();
        var dashInputPool = world.GetPool<DashInput>();
        var dashStatePool = world.GetPool<DashState>();
        var jumpInputPool = world.GetPool<JumpInput>();
        var jumpStatePool = world.GetPool<JumpState>();
        var moveSpeedPool = world.GetPool<MoveSpeed>();
        var transformPool = world.GetPool<PlayerTransform>();
        var animatorPool = world.GetPool<PlayerAnimator>();
        var healthPool = world.GetPool<Health>();
        var deathPool = world.GetPool<PlayerDeathState>();

        var filter = world.Filter<MoveInput>()
            .Inc<DashInput>().Inc<DashState>()
            .Inc<JumpInput>().Inc<JumpState>()
            .Inc<MoveSpeed>().Inc<PlayerTransform>()
            .Inc<Health>()
            .End();

        foreach (var entity in filter)
        {
            ref var health = ref healthPool.Get(entity);

            // 💀 Смерть: блокируем всё
            if (health.IsDead)
            {
                if (deathPool.Has(entity))
                {
                    ref var deathState = ref deathPool.Get(entity);
                    deathState.DeathTimer += Time.deltaTime;
                }
                continue;
            }

            ref var moveInput = ref moveInputPool.Get(entity);
            ref var dashInput = ref dashInputPool.Get(entity);
            ref var dashState = ref dashStatePool.Get(entity);
            ref var jumpInput = ref jumpInputPool.Get(entity);
            ref var jumpState = ref jumpStatePool.Get(entity);
            ref var speed = ref moveSpeedPool.Get(entity);
            ref var transformRef = ref transformPool.Get(entity);

            // === 🎯 ПОВОРОТ К ВРАГУ (зажата Q) ===
            if (Input.GetKey(KeyCode.Q))
            {
                Transform nearestEnemy = FindNearestEnemy(world, transformRef.Transform.position, 20f);
                if (nearestEnemy != null)
                {
                    Vector3 lookDir = (nearestEnemy.position - transformRef.Transform.position).normalized;
                    lookDir.y = 0;
                    if (lookDir != Vector3.zero)
                    {
                        Quaternion targetRot = Quaternion.LookRotation(lookDir, Vector3.up);
                        transformRef.Transform.rotation = Quaternion.Slerp(
                            transformRef.Transform.rotation, targetRot, Time.deltaTime * 10f);
                    }
                }
            }

            // === ⚡ РЫВОК (Shift) ===
            if (dashInput.IsPressed && !dashState.IsDashing && jumpState.IsGrounded)
            {
                dashState.IsDashing = true;
                dashState.Timer = 0.2f;
            }
            if (dashState.IsDashing)
            {
                dashState.Timer -= Time.deltaTime;
                if (dashState.Timer <= 0f) dashState.IsDashing = false;
            }

            // === 🦘 ПРЫЖОК — ЕДИНЫЙ БЛОК ===
            if (jumpInput.IsPressed && jumpState.IsGrounded && !dashState.IsDashing)
            {
                jumpState.IsJumping = true;
                jumpState.IsGrounded = false;
                jumpState.Timer = 0.5f;
                transformRef.Transform.position += Vector3.up * 1.5f;
            }

            // Логика полёта
            if (jumpState.IsJumping)
            {
                jumpState.Timer -= Time.deltaTime;

                bool isMoving = Mathf.Abs(moveInput.X) > 0.01f || Mathf.Abs(moveInput.Y) > 0.01f;
                if (isMoving)
                {
                    Transform cam = Camera.main != null ? Camera.main.transform : transformRef.Transform;
                    Vector3 camForward = cam.forward; camForward.y = 0; camForward.Normalize();
                    Vector3 camRight = cam.right; camRight.y = 0; camRight.Normalize();
                    Vector3 moveDirection = (camForward * moveInput.Y) + (camRight * moveInput.X);
                    if (moveDirection.magnitude > 0.01f) moveDirection.Normalize();

                    transformRef.Transform.position += moveDirection * speed.NormalSpeed * Time.deltaTime * 1.5f;
                }

                if (jumpState.Timer <= 0f)
                {
                    jumpState.IsJumping = false;
                    jumpState.IsGrounded = true;
                }
            }

            // === 🚶 ДВИЖЕНИЕ ПО ЗЕМЛЕ ===
            bool isMovingGround = Mathf.Abs(moveInput.X) > 0.01f || Mathf.Abs(moveInput.Y) > 0.01f;

            if (isMovingGround && !jumpState.IsJumping && !dashState.IsDashing)
            {
                Transform cam = Camera.main != null ? Camera.main.transform : transformRef.Transform;
                Vector3 camForward = cam.forward; camForward.y = 0; camForward.Normalize();
                Vector3 camRight = cam.right; camRight.y = 0; camRight.Normalize();
                Vector3 moveDirection = (camForward * moveInput.Y) + (camRight * moveInput.X);
                if (moveDirection.magnitude > 0.01f) moveDirection.Normalize();

                transformRef.Transform.position += moveDirection * speed.NormalSpeed * Time.deltaTime;

                // Поворот только на земле
                Quaternion targetRot = Quaternion.LookRotation(moveDirection, Vector3.up);
                transformRef.Transform.rotation = Quaternion.Slerp(
                    transformRef.Transform.rotation, targetRot, Time.deltaTime * 10f);
            }
            else if (dashState.IsDashing)
            {
                Transform cam = Camera.main != null ? Camera.main.transform : transformRef.Transform;
                Vector3 camForward = cam.forward; camForward.y = 0; camForward.Normalize();
                Vector3 camRight = cam.right; camRight.y = 0; camRight.Normalize();
                Vector3 moveDirection = (camForward * moveInput.Y) + (camRight * moveInput.X);
                if (moveDirection.magnitude > 0.01f) moveDirection.Normalize();

                transformRef.Transform.position += moveDirection * speed.DashSpeed * Time.deltaTime;
            }

            // === 🎬 АНИМАЦИЯ — 🔹 НОВОЕ: бег ТОЛЬКО на земле ===
            if (animatorPool.Has(entity))
            {
                ref var anim = ref animatorPool.Get(entity);
                if (anim.Animator != null)
                {
                    bool isFiring = Input.GetMouseButton(0);
                    bool isMovingAnim = Mathf.Abs(moveInput.X) > 0.01f || Mathf.Abs(moveInput.Y) > 0.01f;

                    var stateInfo = anim.Animator.GetCurrentAnimatorStateInfo(0);
                    int desiredHash = anim.IdleHash;

                    // 🔹 СТРОГИЙ ПРИОРИТЕТ:
                    if (dashState.IsDashing)
                    {
                        desiredHash = anim.DashHash;
                    }
                    else if (jumpState.IsJumping)
                    {
                        // 🦘 В прыжке — ТОЛЬКО Jump, даже если игрок двигается или стреляет
                        desiredHash = anim.JumpHash;
                    }
                    else if (isFiring)
                    {
                        // 🔥 Стрельба: 
                        // - если на земле + двигается → Run1
                        // - если на земле + стоит → Fireball
                        // - если в воздухе → остаётся Jump (выше по приоритету)
                        if (jumpState.IsGrounded)
                        {
                            desiredHash = isMovingAnim ? anim.Run1Hash : anim.FireballHash;
                        }
                    }
                    else if (isMovingAnim)
                    {
                        // 🚶 Бег: 🔹 ТОЛЬКО если игрок на земле!
                        if (jumpState.IsGrounded)
                        {
                            desiredHash = anim.RunHash;
                        }
                        // else: в воздухе остаётся Idle/Jump (не переключаемся на бег)
                    }
                    // else: остаётся IdleHash

                    if (stateInfo.shortNameHash != desiredHash)
                    {
                        anim.Animator.Play(desiredHash, 0);
                    }
                }
            }

            // Сброс инпутов
            dashInput.IsPressed = false;
            jumpInput.IsPressed = false;
        }
    }

    private Transform FindNearestEnemy(EcsWorld world, Vector3 fromPos, float maxRange)
    {
        Transform nearest = null;
        float nearestDist = maxRange;

        var filter = world.Filter<EnemyTag>().Inc<PlayerTransform>().End();
        foreach (var enemyEntity in filter)
        {
            ref var enemyTrans = ref world.GetPool<PlayerTransform>().Get(enemyEntity);
            float dist = Vector3.Distance(fromPos, enemyTrans.Transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = enemyTrans.Transform;
            }
        }
        return nearest;
    }
}