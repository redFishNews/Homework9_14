using Leopotam.EcsLite;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Threading.Tasks;

public class Bootstrap : MonoBehaviour
{
    // 🔹 === КОНФИГУРАЦИЯ ===
    [Header("⚙️ КОНФИГУРАЦИЯ")]
    [Header("🎮 Игрок")]
    [SerializeField] private int playerMaxHealth = 100;
    [SerializeField] private int playerStartAmmo;
    [SerializeField] private int playerMaxAmmo;
    [SerializeField] private float playerMoveSpeed;
    [SerializeField] private float playerDashSpeed;

    [Header("🤖 Враги")]
    [SerializeField] private int enemyMaxHealth = 50;
    [SerializeField] private float enemyDamage = 10f;

    [Header(" Предметы")]
    [SerializeField] private int healthRestoreAmount = 25;
    [SerializeField] private int ammoRestoreAmount = 10;

    // 🔹 === ССЫЛКИ ===
    [Header("🎮 ИГРОК")]
    public GameObject playerObject;
    public GameObject playerBulletPrefab;
    public GameObject enemyBulletPrefab;
    public CinemachineCamera virtualCamera;
    public Transform firePoint;

    [Header("🤖 ВРАГИ")]
    public EnemyConfig[] enemyConfigs;
    public Transform playerTarget;

    [Header("🎨 Визуальные эффекты")]
    public Material invisibilityMaterial;
    public float invisibilityDuration = 5f;

    [Header(" UI")]
    public Text healthText;
    public Text maxHealthText;
    public Text ammoText;
    public Text maxAmmoText;
    public GameObject inventoryPanel;

    // 🔹 === ВНУТРЕННИЕ ===
    private EcsWorld world;
    private IEcsSystems systems;
    private int playerEntity;
    private bool _isInitialized = false;

    // 🔹 === ЗАПУСК С АСИНХРОННОСТЬЮ ===
    private async void Start()
    {
        // 🔹 Асинхронная пауза (требование задания, не блокирует поток)
        await Task.Yield();

        Debug.Log($"⚙️ Конфигурация: HP={playerMaxHealth}, Ammo={playerMaxAmmo}");

        InitECS();
        if (playerObject != null) CreatePlayerEntity(playerObject);
        InitializeEnemiesFromScene();

        _isInitialized = true;
        Debug.Log("✅ LeoECS запущен!");
    }

    private void InitECS()
    {
        world = new EcsWorld();
        systems = new EcsSystems(world);

        systems
            .Add(new PlayerInputSystem())
            .Add(new PlayerMoveSystem())
            .Add(new ShootingSystem())      // ✅ Только игрок стреляет
            .Add(new BulletMovementSystem())
            .Add(new CollisionSystem())
            .Add(new HealthUISystem())
            .Add(new AmmoUISystem())
            .Add(new PickupSystem())
            .Add(new EnemyAiSystem())       // ✅ Враги стреляют только здесь
            .Add(new PlayerVisualEffectSystem());

        systems.Init();
    }

    private void CreatePlayerEntity(GameObject playerObj)
    {
        playerEntity = world.NewEntity();

        world.GetPool<MoveInput>().Add(playerEntity);
        world.GetPool<DashInput>().Add(playerEntity);
        world.GetPool<DashState>().Add(playerEntity);
        world.GetPool<JumpInput>().Add(playerEntity);

        var jumpStatePool = world.GetPool<JumpState>();
        ref var jumpState = ref jumpStatePool.Add(playerEntity);
        jumpState.IsGrounded = true;
        jumpState.IsJumping = false;
        jumpState.Timer = 0f;

        world.GetPool<MoveSpeed>().Add(playerEntity);
        world.GetPool<PlayerTransform>().Add(playerEntity);

        var shooterPool = world.GetPool<Shooter>();
        ref var shooter = ref shooterPool.Add(playerEntity);
        shooter.FireRate = 0.2f;
        shooter.LastFireTime = 0f;
        shooter.BulletPrefab = playerBulletPrefab;
        world.GetPool<ShootDirection>().Add(playerEntity);

        var healthPool = world.GetPool<Health>();
        ref var health = ref healthPool.Add(playerEntity);
        health.Current = playerMaxHealth;
        health.Max = playerMaxHealth;
        health.IsDead = false;

        var ammoPool = world.GetPool<Ammo>();
        ref var ammo = ref ammoPool.Add(playerEntity);
        ammo.Current = playerStartAmmo;
        ammo.Max = playerMaxAmmo;

        var deathPool = world.GetPool<PlayerDeathState>();
        ref var deathState = ref deathPool.Add(playerEntity);
        deathState.IsDead = false;
        deathState.DeathTimer = 0f;

        var saveTriggerPool = world.GetPool<SaveTrigger>();
        ref var saveTrigger = ref saveTriggerPool.Add(playerEntity);
        saveTrigger.ShouldSave = false;
        saveTrigger.ShouldLoad = false;

        if (virtualCamera != null && playerObj != null)
        {
            virtualCamera.Follow = playerObj.transform;
            virtualCamera.LookAt = playerObj.transform;
        }

        var firePointPool = world.GetPool<FirePoint>();
        ref var firePointRef = ref firePointPool.Add(playerEntity);
        firePointRef.Transform = firePoint;

        ref var transformRef = ref world.GetPool<PlayerTransform>().Get(playerEntity);
        transformRef.Transform = playerObj.transform;

        ref var speed = ref world.GetPool<MoveSpeed>().Get(playerEntity);
        speed.NormalSpeed = playerMoveSpeed;
        speed.DashSpeed = playerDashSpeed;

        ref var direction = ref world.GetPool<ShootDirection>().Get(playerEntity);
        direction.Direction = playerObj.transform.forward;

        var animator = playerObj.GetComponent<Animator>();
        if (animator != null)
        {
            var animPool = world.GetPool<PlayerAnimator>();
            ref var animRef = ref animPool.Add(playerEntity);
            animRef.Animator = animator;
            animRef.IdleHash = Animator.StringToHash("Idle");
            animRef.RunHash = Animator.StringToHash("Run");
            animRef.Run1Hash = Animator.StringToHash("Run1");
            animRef.FireballHash = Animator.StringToHash("Fireball");
            animRef.JumpHash = Animator.StringToHash("Jump");
            animRef.DashHash = Animator.StringToHash("Dash");
            animRef.DeathHash = Animator.StringToHash("Death");
        }

        var effectPool = world.GetPool<PlayerVisualEffect>();
        ref var visualEffect = ref effectPool.Add(playerEntity);
        visualEffect.EffectMaterial = invisibilityMaterial;

        Renderer[] allRenderers = playerObj.GetComponentsInChildren<Renderer>(true);
        visualEffect.TargetRenderers = allRenderers;
        visualEffect.DefaultMaterials = new Material[allRenderers.Length][];

        for (int i = 0; i < allRenderers.Length; i++)
        {
            if (allRenderers[i] != null)
                visualEffect.DefaultMaterials[i] = allRenderers[i].sharedMaterials;
            else
                visualEffect.DefaultMaterials[i] = new Material[0];
        }

        visualEffect.IsActive = false;
        visualEffect.Timer = 0f;
        visualEffect.Duration = invisibilityDuration;
        visualEffect.IsTransforming = false;
        visualEffect.TransformTimer = 0f;

        // 🎒 ИНВЕНТАРЬ
        var inventoryPool = world.GetPool<Inventory>();
        ref var inventory = ref inventoryPool.Add(playerEntity);
        inventory.SlotCount = 8;
        inventory.Slots = new InventorySlot[inventory.SlotCount];
        inventory.SelectedSlot = -1;

        for (int i = 0; i < inventory.SlotCount; i++)
        {
            inventory.Slots[i] = new InventorySlot
            {
                ItemType = PickupType.Health,
                Amount = 0,
                ValuePerItem = healthRestoreAmount,
                MaxStack = 99
            };
        }

        world.GetPool<InventoryTag>().Add(playerEntity);
        world.GetPool<PlayerTag>().Add(playerEntity);
    }

    private void InitializeEnemiesFromScene()
    {
        GameObject[] enemiesInScene = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var enemyObj in enemiesInScene)
        {
            EnemyConfig config = null;
            int index = enemyObj.GetInstanceID() % (enemyConfigs?.Length ?? 1);
            if (enemyConfigs != null && enemyConfigs.Length > 0)
                config = enemyConfigs[index];

            if (config != null) InitEnemyEntity(enemyObj, config);
        }
        Debug.Log($"🤖 Найдено врагов: {enemiesInScene.Length}");
    }

    private void InitEnemyEntity(GameObject enemyObj, EnemyConfig config)
    {
        int enemyEntity = world.NewEntity();

        var nav = enemyObj.GetComponent<NavMeshAgent>();
        if (nav == null) nav = enemyObj.AddComponent<NavMeshAgent>();
        nav.updateRotation = false;
        nav.speed = 3f;
        nav.angularSpeed = 120f;
        nav.stoppingDistance = 0.5f;

        var navPool = world.GetPool<NavAgentRef>();
        ref var navRef = ref navPool.Add(enemyEntity);
        navRef.Agent = nav;

        world.GetPool<PlayerTransform>().Add(enemyEntity).Transform = enemyObj.transform;

        var shPool = world.GetPool<Shooter>();
        ref var sh = ref shPool.Add(enemyEntity);
        sh.FireRate = config.fireRate;
        sh.LastFireTime = 0f;
        sh.BulletPrefab = enemyBulletPrefab;

        var tgtPool = world.GetPool<TargetRef>();
        ref var tgt = ref tgtPool.Add(enemyEntity);
        tgt.TargetTransform = playerTarget != null ? playerTarget : playerObject.transform;

        var patPool = world.GetPool<PatrolData>();
        ref var pat = ref patPool.Add(enemyEntity);
        pat.Waypoints = config.waypoints;
        pat.CurrentIndex = 0;
        pat.WaitTimer = 0f;
        pat.DetectionRange = config.detectionRange;
        pat.AttackRange = config.attackRange;
        pat.ChaseRange = config.chaseRange;
        pat.LoseRange = config.loseRange;
        pat.AimRotationSpeed = config.aimRotationSpeed;
        pat.AimOffsetAngle = config.aimOffsetAngle;

        if (config.enemyFirePoint != null)
        {
            var fpPool = world.GetPool<EnemyFirePoint>();
            ref var fp = ref fpPool.Add(enemyEntity);
            fp.Transform = config.enemyFirePoint;
        }

        var healthPool = world.GetPool<Health>();
        ref var enemyHealth = ref healthPool.Add(enemyEntity);
        enemyHealth.Current = enemyMaxHealth;
        enemyHealth.Max = enemyMaxHealth;
        enemyHealth.IsDead = false;

        var deathPool = world.GetPool<EnemyDeathState>();
        ref var deathState = ref deathPool.Add(enemyEntity);
        deathState.IsDead = false;
        deathState.DeathTimer = 0f;

        var anim = enemyObj.GetComponent<Animator>();
        if (anim != null)
        {
            var aPool = world.GetPool<EnemyAnimator>();
            ref var aRef = ref aPool.Add(enemyEntity);
            aRef.Animator = anim;
            aRef.IdleHash = Animator.StringToHash("Idle");
            aRef.WalkHash = Animator.StringToHash("Walk");
            aRef.ShootHash = Animator.StringToHash("Shoot");
            aRef.DeathHash = Animator.StringToHash("Death");
        }

        var visualDeathPool = world.GetPool<EnemyVisualDeath>();
        ref var visualDeath = ref visualDeathPool.Add(enemyEntity);
        visualDeath.DeathMaterial = config.enemyDeathMaterial;
        visualDeath.IsDissolving = false;
        visualDeath.DissolveTimer = 0f;
        visualDeath.DissolveDuration = 2f;
        visualDeath.DeathDelayTimer = 1.5f;
        visualDeath.DeathDelayDuration = 1.5f;
        visualDeath.EnemyGameObject = enemyObj;

        Renderer[] allRenderers = enemyObj.GetComponentsInChildren<Renderer>(true);
        visualDeath.TargetRenderers = allRenderers;
        visualDeath.DefaultMaterials = new Material[allRenderers.Length][];

        for (int i = 0; i < allRenderers.Length; i++)
        {
            if (allRenderers[i] != null)
                visualDeath.DefaultMaterials[i] = allRenderers[i].sharedMaterials;
            else
                visualDeath.DefaultMaterials[i] = new Material[0];
        }

        world.GetPool<EnemyTag>().Add(enemyEntity);
    }

    // 🔹 === ИНВЕНТАРЬ ===
    public bool AddItemToInventory(PickupType type, int quantity, int valuePerItem)
    {
        var inventoryFilter = world.Filter<Inventory>().Inc<InventoryTag>().End();
        foreach (var entity in inventoryFilter)
        {
            ref var inventory = ref world.GetPool<Inventory>().Get(entity);

            for (int i = 0; i < inventory.SlotCount; i++)
            {
                ref var slot = ref inventory.Slots[i];
                if (slot.ItemType == type && slot.Amount < slot.MaxStack)
                {
                    int canAdd = Mathf.Min(quantity, slot.MaxStack - slot.Amount);
                    slot.Amount += canAdd;
                    slot.ValuePerItem = valuePerItem;
                    quantity -= canAdd;
                    if (quantity <= 0) return true;
                }
            }

            for (int i = 0; i < inventory.SlotCount; i++)
            {
                ref var slot = ref inventory.Slots[i];
                if (slot.IsEmpty)
                {
                    slot.ItemType = type;
                    slot.Amount = Mathf.Min(quantity, slot.MaxStack);
                    slot.ValuePerItem = valuePerItem;
                    return true;
                }
            }
            return false;
        }
        return false;
    }

    public InventorySlot[] GetInventorySlots()
    {
        var inventoryFilter = world.Filter<Inventory>().Inc<InventoryTag>().End();
        foreach (var entity in inventoryFilter)
        {
            ref var inventory = ref world.GetPool<Inventory>().Get(entity);
            return inventory.Slots;
        }
        return null;
    }

    public void ClearSlot(int index)
    {
        var filter = world.Filter<Inventory>().Inc<InventoryTag>().End();
        foreach (var e in filter)
        {
            ref var inv = ref world.GetPool<Inventory>().Get(e);
            if (index >= 0 && index < inv.SlotCount)
            {
                inv.Slots[index].Amount = 0;
                inv.Slots[index].ValuePerItem = 0;
            }
            break;
        }
    }

    // 🔹 === ЗДОРОВЬЕ И ПАТРОНЫ ===
    public void HealPlayer(int amount)
    {
        var healthFilter = world.Filter<Health>().Inc<PlayerTag>().End();
        foreach (var entity in healthFilter)
        {
            ref var health = ref world.GetPool<Health>().Get(entity);
            health.Current = Mathf.Min(health.Current + amount, health.Max);
        }
        UpdateHealthUI();
    }

    public void DamagePlayer(int amount)
    {
        var healthFilter = world.Filter<Health>().Inc<PlayerTag>().End();
        foreach (var entity in healthFilter)
        {
            ref var health = ref world.GetPool<Health>().Get(entity);
            health.Current = Mathf.Max(health.Current - amount, 0);
            if (health.Current <= 0) health.IsDead = true;
        }
        UpdateHealthUI();
    }

    public void AddAmmo(int amount)
    {
        var ammoFilter = world.Filter<Ammo>().Inc<PlayerTag>().End();
        foreach (var entity in ammoFilter)
        {
            ref var ammo = ref world.GetPool<Ammo>().Get(entity);
            ammo.Current = Mathf.Min(ammo.Current + amount, ammo.Max);
        }
        UpdateAmmoUI();
    }

    public void SpendAmmo(int amount)
    {
        var ammoFilter = world.Filter<Ammo>().Inc<PlayerTag>().End();
        foreach (var entity in ammoFilter)
        {
            ref var ammo = ref world.GetPool<Ammo>().Get(entity);
            ammo.Current = Mathf.Max(ammo.Current - amount, 0);
        }
        UpdateAmmoUI();
    }

    // 🔹 === ОБНОВЛЕНИЕ UI ===
    public void UpdateHealthUI()
    {
        if (HealthUI.Instance == null) return;
        var healthFilter = world.Filter<Health>().Inc<PlayerTag>().End();
        foreach (var entity in healthFilter)
        {
            ref var health = ref world.GetPool<Health>().Get(entity);
            HealthUI.Instance.UpdateHealth(health.Current, health.Max);
            break;
        }
    }

    public void UpdateAmmoUI()
    {
        if (AmmoUI.Instance == null) return;
        var ammoFilter = world.Filter<Ammo>().Inc<PlayerTag>().End();
        foreach (var entity in ammoFilter)
        {
            ref var ammo = ref world.GetPool<Ammo>().Get(entity);
            AmmoUI.Instance.UpdateAmmo(ammo.Current, ammo.Max);
            break;
        }
    }

    // 🔹 === ВСПОМОГАТЕЛЬНЫЕ ===
    private void Update()
    {
        if (!_isInitialized) return;
        UpdateShootDirection();
        systems.Run();
    }

    private void UpdateShootDirection()
    {
        var dirPool = world.GetPool<ShootDirection>();
        var transPool = world.GetPool<PlayerTransform>();
        var filter = world.Filter<ShootDirection>().Inc<PlayerTransform>().End();
        foreach (var e in filter)
        {
            ref var dir = ref dirPool.Get(e);
            ref var tr = ref transPool.Get(e);
            dir.Direction = tr.Transform.forward;
        }
    }

    public void TriggerSave()
    {
        var pool = world.GetPool<SaveTrigger>();
        if (pool.Has(playerEntity)) { ref var t = ref pool.Get(playerEntity); t.ShouldSave = true; }
    }

    public EcsWorld GetWorld() => world;

    private void OnDestroy() { systems?.Destroy(); world?.Destroy(); }
}