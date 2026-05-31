using UnityEngine;
using UnityEngine.AI;
using System;

// ==================== ИГРОК ====================
public struct MoveInput { public float X; public float Y; }
public struct DashInput { public bool IsPressed; }
public struct DashState { public bool IsDashing; public float Timer; }
public struct JumpInput { public bool IsPressed; }
public struct JumpState { public bool IsJumping; public bool IsGrounded; public float Timer; }
public struct MoveSpeed { public float NormalSpeed; public float DashSpeed; }
public struct PlayerTransform { public Transform Transform; }
public struct FirePoint { public Transform Transform; }
public struct ShootDirection { public Vector3 Direction; }
public struct Shooter { public float FireRate; public float LastFireTime; public GameObject BulletPrefab; }
public struct Health { public int Current; public int Max; public bool IsDead; }
public struct Ammo { public int Current; public int Max; }

// ==================== ПУЛИ ====================
public struct Bullet { public float Speed; public float Damage; public float LifeTime; public GameObject GameObject; }
public struct BulletTransform { public Vector3 Position; public Vector3 Direction; }

// 🔹 САМОНАВОДЯЩИЕСЯ ПУЛИ
public struct HomingBullet { }  // Маркер: пуля самонаводящаяся
public struct HomingTarget { public Transform Target; public float TurnSpeed; }

// ==================== ПРЕДМЕТЫ ====================
public enum PickupType { Health, Ammo }
public struct PickupItem { public PickupType Type; public int Amount; public GameObject GameObject; }

// ==================== ТЕГИ ====================
public struct PlayerTag { }
public struct PlayerBulletTag { }
public struct EnemyTag { }
public struct EnemyBulletTag { }
public struct DamageCubeTag { }
public struct PickupTag { }
public struct SaveTrigger { public bool ShouldSave; public bool ShouldLoad; }

// ==================== АНИМАЦИИ ====================
public struct PlayerAnimator
{
    public Animator Animator;
    public int IdleHash, RunHash, Run1Hash, FireballHash, JumpHash, DashHash, DeathHash;
}
public struct EnemyAnimator
{
    public Animator Animator;
    public int IdleHash, WalkHash, ShootHash, DeathHash;
}

// ==================== AI ВРАГА ====================
public struct NavAgentRef { public NavMeshAgent Agent; }
public struct TargetRef { public Transform TargetTransform; }
public struct EnemyFirePoint { public Transform Transform; }
public struct EnemyLunge { public Transform Target; public float Speed; }

public struct PatrolData
{
    public Transform[] Waypoints;
    public int CurrentIndex;
    public float WaitTimer;
    public float DetectionRange;
    public float AttackRange;
    public float ChaseRange;
    public float LoseRange;
    public float AimRotationSpeed;
    public float AimOffsetAngle;
}

// ==================== СМЕРТЬ ====================
public struct EnemyDeathState { public bool IsDead; public float DeathTimer; }
public struct PlayerDeathState { public bool IsDead; public float DeathTimer; }

// ==================== ВИЗУАЛЬНЫЕ ЭФФЕКТЫ ====================
public struct PlayerVisualEffect
{
    public Material EffectMaterial;
    public Material[][] DefaultMaterials;
    public bool IsActive;
    public float Timer;
    public float Duration;
    public Renderer[] TargetRenderers;
    public bool IsTransforming;
    public float TransformTimer;
}
public struct EnemyVisualDeath
{
    public Material DeathMaterial;
    public Material[][] DefaultMaterials;
    public bool IsDissolving;
    public float DissolveTimer;
    public float DissolveDuration;
    public Renderer[] TargetRenderers;
    public float DeathDelayTimer;
    public float DeathDelayDuration;
    public GameObject EnemyGameObject;
}

// ==================== ИНВЕНТАРЬ ====================
public struct InventorySlot
{
    public PickupType ItemType;
    public int Amount;
    public int ValuePerItem;
    public int MaxStack;
    public bool IsEmpty => Amount <= 0;
}
public struct Inventory { public InventorySlot[] Slots; public int SlotCount; public int SelectedSlot; }
public struct InventoryTag { }