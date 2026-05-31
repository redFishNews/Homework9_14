using Leopotam.EcsLite;
using UnityEngine;

public class PlayerInputSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();
        var moveInputPool = world.GetPool<MoveInput>();
        var dashInputPool = world.GetPool<DashInput>();
        var jumpInputPool = world.GetPool<JumpInput>();
        var effectPool = world.GetPool<PlayerVisualEffect>();
        var transformPool = world.GetPool<PlayerTransform>();

        var filter = world.Filter<MoveInput>()
            .Inc<DashInput>()
            .Inc<JumpInput>()
            .End();

        foreach (var entity in filter)
        {
            ref var transformRef = ref transformPool.Get(entity);

            // === ДВИЖЕНИЕ (WASD) ===
            float x = 0f, y = 0f;
            if (Input.GetKey(KeyCode.W)) y = 1f;
            if (Input.GetKey(KeyCode.S)) y = -1f;
            if (Input.GetKey(KeyCode.A)) x = -1f;
            if (Input.GetKey(KeyCode.D)) x = 1f;

            ref var moveInput = ref moveInputPool.Get(entity);
            moveInput.X = x;
            moveInput.Y = y;

            // === РЫВОК (Shift) ===
            ref var dashInput = ref dashInputPool.Get(entity);
            dashInput.IsPressed = Input.GetKeyDown(KeyCode.LeftShift);

            // === ПРЫЖОК (Пробел) ===
            ref var jumpInput = ref jumpInputPool.Get(entity);
            jumpInput.IsPressed = Input.GetKeyDown(KeyCode.Space);

            // === 🎨 НЕВИДИМОСТЬ (Z) ===
            if (Input.GetKeyDown(KeyCode.Z))
            {
                if (effectPool.Has(entity))
                {
                    ref var effect = ref effectPool.Get(entity);

                    // 🔹 Включение невидимости
                    if (!effect.IsActive && !effect.IsTransforming && effect.EffectMaterial != null && effect.TargetRenderers != null)
                    {
                        effect.IsActive = true;
                        effect.IsTransforming = true;
                        effect.TransformTimer = 0.5f;
                        effect.Timer = effect.Duration;

                        // Применяем материал невидимости ко всем рендерерам
                        for (int i = 0; i < effect.TargetRenderers.Length; i++)
                        {
                            if (effect.TargetRenderers[i] != null && effect.EffectMaterial != null)
                            {
                                int matCount = effect.TargetRenderers[i].sharedMaterials.Length;
                                Material[] newMats = new Material[matCount];

                                for (int j = 0; j < matCount; j++)
                                {
                                    newMats[j] = effect.EffectMaterial;
                                }

                                effect.TargetRenderers[i].materials = newMats;
                            }
                        }

                        Debug.Log("👻 Начало превращения в невидимку...");
                    }
                    // 🔹 Выключение невидимости
                    else if (effect.IsActive && !effect.IsTransforming)
                    {
                        effect.IsTransforming = true;
                        effect.TransformTimer = 0.5f;

                        Debug.Log("✅ Возвращение в физическую форму...");
                    }
                }
            }
        }
    }
}