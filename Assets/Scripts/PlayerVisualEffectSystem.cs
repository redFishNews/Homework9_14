using Leopotam.EcsLite;
using UnityEngine;

/// <summary>
/// Система визуальных эффектов: невидимость игрока + смерть врагов
/// </summary>
public class PlayerVisualEffectSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        // === 🎨 ИГРОК: НЕВИДИМОСТЬ ===
        var playerFilter = world.Filter<PlayerVisualEffect>()
            .Inc<PlayerTransform>()
            .End();

        foreach (var entity in playerFilter)
        {
            ref var effect = ref world.GetPool<PlayerVisualEffect>().Get(entity);

            // Трансформация (включение/выключение невидимости)
            if (effect.IsTransforming)
            {
                effect.TransformTimer -= Time.deltaTime;
                float progress = 1f - (effect.TransformTimer / 0.5f);

                if (effect.EffectMaterial != null)
                {
                    float alpha = effect.IsActive ?
                        Mathf.Lerp(1f, 0.3f, progress) :
                        Mathf.Lerp(0.3f, 1f, progress);
                    effect.EffectMaterial.SetFloat("_Opacity", alpha);
                }

                if (effect.TransformTimer <= 0f)
                {
                    effect.IsTransforming = false;

                    if (!effect.IsActive)
                    {
                        RestoreMaterials(effect.TargetRenderers, effect.DefaultMaterials);
                    }
                }
                continue;
            }

            // Активная невидимость
            if (effect.IsActive)
            {
                effect.Timer -= Time.deltaTime;

                if (effect.EffectMaterial != null)
                {
                    effect.EffectMaterial.SetFloat("_Opacity", 0.3f);
                }

                if (effect.Timer <= 0f)
                {
                    effect.IsActive = false;
                    effect.IsTransforming = true;
                    effect.TransformTimer = 0.5f;
                }
            }
        }

        // === 💀 ВРАГ: СМЕРТЬ (РАСТВОРЕНИЕ С ЗАДЕРЖКОЙ) ===
        var enemyFilter = world.Filter<EnemyVisualDeath>()
            .Inc<Health>()
            .End();

        foreach (var entity in enemyFilter)
        {
            ref var visualDeath = ref world.GetPool<EnemyVisualDeath>().Get(entity);
            ref var health = ref world.GetPool<Health>().Get(entity);

            if (health.IsDead)
            {
                // 🔹 Сначала ждём задержку (враг лежит мёртвый)
                if (!visualDeath.IsDissolving)
                {
                    visualDeath.DeathDelayTimer -= Time.deltaTime;

                    if (visualDeath.DeathDelayTimer <= 0f)
                    {
                        // 🔹 Запускаем растворение после задержки
                        visualDeath.IsDissolving = true;
                        visualDeath.DissolveTimer = visualDeath.DissolveDuration;

                        // Применяем материал растворения
                        for (int i = 0; i < visualDeath.TargetRenderers.Length; i++)
                        {
                            if (visualDeath.TargetRenderers[i] != null && visualDeath.DeathMaterial != null)
                            {
                                int matCount = visualDeath.TargetRenderers[i].sharedMaterials.Length;
                                Material[] newMats = new Material[matCount];

                                for (int j = 0; j < matCount; j++)
                                {
                                    newMats[j] = visualDeath.DeathMaterial;
                                }

                                visualDeath.TargetRenderers[i].materials = newMats;
                            }
                        }

                        Debug.Log("🌫️ Враг начинает растворяться...");
                    }
                    continue;
                }

                // 🔹 Растворение активно
                if (visualDeath.IsDissolving)
                {
                    visualDeath.DissolveTimer -= Time.deltaTime;

                    if (visualDeath.DeathMaterial != null)
                    {
                        float alpha = Mathf.Lerp(0f, 1f, visualDeath.DissolveTimer / visualDeath.DissolveDuration);
                        visualDeath.DeathMaterial.SetFloat("_Opacity", alpha);
                    }

                    if (visualDeath.DissolveTimer <= 0f)
                    {
                        visualDeath.IsDissolving = false;
                        RestoreMaterials(visualDeath.TargetRenderers, visualDeath.DefaultMaterials);

                        // 🔹 УНИЧТОЖАЕМ OBJECT СО СЦЕНЫ
                        if (visualDeath.EnemyGameObject != null)
                        {
                            GameObject.Destroy(visualDeath.EnemyGameObject);
                            Debug.Log("🗑️ GameObject врага удалён со сцены");
                        }

                        // Удаляем ECS-сущность
                        world.DelEntity(entity);

                        Debug.Log("✅ Враг полностью исчез");
                    }
                }
            }
        }
    }

    /// <summary>
    /// Восстанавливает оригинальные материалы на рендерерах
    /// </summary>
    private void RestoreMaterials(UnityEngine.Renderer[] renderers, Material[][] defaultMaterials)
    {
        if (renderers == null || defaultMaterials == null) return;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && defaultMaterials[i] != null)
            {
                renderers[i].materials = defaultMaterials[i];
            }
        }
    }
}