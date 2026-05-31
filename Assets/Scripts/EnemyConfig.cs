using UnityEngine;
using System;

[Serializable]
public class EnemyConfig
{
    [Header(" Здоровье")]
    public int maxHealth = 50;

    [Header("💥 Урон врага")]
    public float enemyDamage = 10f;
    public float fireRate = 1.5f;

    [Header("📏 Дистанции ИИ")]
    public float detectionRange = 15f;
    public float attackRange = 8f;
    public float chaseRange = 12f;
    public float loseRange = 20f;

    [Header("🎯 Поворот")]
    [Range(1f, 10f)] public float aimRotationSpeed = 4f;
    [Range(-45f, 45f)] public float aimOffsetAngle = 30f;

    [Header("🗺️ Маршрут")]
    public Transform[] waypoints;

    [Header("🎭 Визуал")]
    public GameObject enemyPrefab;
    public Transform enemyFirePoint;
    public Vector3 spawnPosition = Vector3.zero;
    public Material enemyDeathMaterial;  // 🆕 Материал для растворения при смерти
}