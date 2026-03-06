using UnityEngine;

/// <summary>
/// Контроллер игрока: First-Person Fly Camera + стрельба + спавн + взрыв.
/// Повесить на основную камеру (Main Camera).
/// </summary>
[RequireComponent(typeof(Camera))]
public class PlayerController : MonoBehaviour
{
    [Header("Движение камеры")]
    [Tooltip("Базовая скорость полёта (м/с)")]
    public float moveSpeed = 15f;

    [Tooltip("Множитель ускорения при зажатом Shift")]
    public float sprintMultiplier = 3f;

    [Header("Обзор мышью")]
    [Tooltip("Чувствительность мыши")]
    public float lookSpeed = 2f;

    [Tooltip("Максимальный угол наклона камеры вверх/вниз")]
    public float maxLookAngle = 89f;

    [Header("Стрельба (LMB)")]
    [Tooltip("Скорость снаряда (м/с)")]
    public float projectileSpeed = 80f;

    [Tooltip("Масса снаряда (кг)")]
    public float projectileMass = 5f;

    [Tooltip("Радиус снаряда")]
    public float projectileRadius = 0.2f;

    [Tooltip("Сила импульса при попадании")]
    public float projectileImpactForce = 500f;

    [Header("Взрыв (RMB)")]
    [Tooltip("Сила взрыва")]
    public float explosionForce = 2000f;

    [Tooltip("Радиус взрыва")]
    public float explosionRadius = 8f;

    [Tooltip("Подъём взрыва (смещает центр вниз для подброса)")]
    public float explosionUpward = 1.5f;

    [Tooltip("Максимальная дальность Raycast для взрыва")]
    public float explosionRange = 100f;

    [Header("Спавн Ragdoll (G)")]
    [Tooltip("Дистанция спавна перед камерой")]
    public float spawnDistance = 5f;

    // Ссылка на спавнер Ragdoll (ищем на старте)
    private RagdollSpawner ragdollSpawner;

    // Текущий угол поворота по вертикали (pitch)
    private float pitch = 0f;

    void Start()
    {
        // Ищем RagdollSpawner в сцене
        ragdollSpawner = FindObjectOfType<RagdollSpawner>();

        if (ragdollSpawner == null)
        {
            Debug.LogWarning("[PlayerController] RagdollSpawner не найден в сцене! " +
                             "Спавн Ragdoll по клавише G не будет работать.");
        }
    }

    void Update()
    {
        HandleMovement();   // WASD + QE + Shift
        HandleLook();       // мышь
        HandleInput();      // G, LMB, RMB
    }

    /// <summary>
    /// Обработка движения камеры (WASD + Q/E для вверх/вниз).
    /// </summary>
    void HandleMovement()
    {
        // Считываем оси ввода
        float horizontal = Input.GetAxis("Horizontal");  // A/D
        float vertical = Input.GetAxis("Vertical");      // W/S
        float upDown = 0f;

        // Q — вниз, E — вверх
        if (Input.GetKey(KeyCode.E)) upDown = 1f;
        if (Input.GetKey(KeyCode.Q)) upDown = -1f;

        // Формируем вектор движения в локальных координатах камеры
        Vector3 direction = transform.right * horizontal +
                            transform.forward * vertical +
                            transform.up * upDown;

        // Ускорение при зажатом Left Shift
        float currentSpeed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
            currentSpeed *= sprintMultiplier;

        // Применяем перемещение
        transform.position += direction * currentSpeed * Time.deltaTime;
    }

    /// <summary>
    /// Обработка вращения камеры мышью.
    /// </summary>
    void HandleLook()
    {
        // Получаем дельту мыши
        float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;

        // Горизонтальный поворот (Yaw) — вращаем весь объект
        transform.Rotate(Vector3.up, mouseX, Space.World);

        // Вертикальный поворот (Pitch) — ограничиваем, чтобы не перевернуться
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

        // Применяем итоговый поворот
        Vector3 euler = transform.eulerAngles;
        euler.x = pitch;
        transform.eulerAngles = euler;
    }

    /// <summary>
    /// Обработка игровых действий: спавн, стрельба, взрыв.
    /// </summary>
    void HandleInput()
    {
        // [G] — Спавн Ragdoll перед камерой
        if (Input.GetKeyDown(KeyCode.G))
        {
            SpawnRagdoll();
        }

        // [LMB] — Выстрел физическим шаром
        if (Input.GetMouseButtonDown(0))
        {
            ShootProjectile();
        }

        // [RMB] — Взрывная сила в точку прицела
        if (Input.GetMouseButtonDown(1))
        {
            ExplodeAtCrosshair();
        }
    }

    /// <summary>
    /// Спавнит Ragdoll на расстоянии spawnDistance перед камерой.
    /// </summary>
    void SpawnRagdoll()
    {
        if (ragdollSpawner == null) return;

        // Вычисляем точку спавна: от камеры вперёд на spawnDistance метров,
        // немного приподнимаем (1.5 м), чтобы Ragdoll не застрял в земле
        Vector3 spawnPos = transform.position + transform.forward * spawnDistance + Vector3.up * 1.5f;
        ragdollSpawner.SpawnRagdoll(spawnPos);
    }

    /// <summary>
    /// Стреляет физическим шаром-снарядом в направлении взгляда.
    /// </summary>
    void ShootProjectile()
    {
        // Создаём сферу-снаряд
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Projectile";
        ball.transform.localScale = Vector3.one * projectileRadius * 2f;

        // Позиция — чуть перед камерой, чтобы не сталкивался с игроком
        ball.transform.position = transform.position + transform.forward * 1f;

        // Красный материал для наглядности
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = Color.red;
        mat.SetFloat("_Metallic", 0.8f);
        mat.SetFloat("_Glossiness", 0.9f);
        ball.GetComponent<Renderer>().material = mat;

        // Добавляем физику
        Rigidbody rb = ball.AddComponent<Rigidbody>();
        rb.mass = projectileMass;                                   // большая масса для мощного импульса
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // предотвращаем «пролетание» сквозь объекты

        // Придаём начальную скорость в направлении взгляда
        rb.linearVelocity = transform.forward * projectileSpeed;

        // Добавляем компонент Projectile для обработки столкновений
        Projectile proj = ball.AddComponent<Projectile>();
        proj.impactForce = projectileImpactForce;

        // Снаряд самоуничтожится через 5 секунд
        Destroy(ball, 5f);
    }

    /// <summary>
    /// Применяет взрывную силу (AddExplosionForce) в точку прицела.
    /// </summary>
    void ExplodeAtCrosshair()
    {
        // Бросаем луч из центра камеры вперёд
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, explosionRange))
        {
            // Точка попадания луча — центр взрыва
            Vector3 explosionPos = hit.point;

            // Находим все коллайдеры в радиусе взрыва
            Collider[] colliders = Physics.OverlapSphere(explosionPos, explosionRadius);

            foreach (Collider col in colliders)
            {
                Rigidbody rb = col.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    // Применяем взрывную силу к каждому найденному Rigidbody
                    rb.AddExplosionForce(
                        explosionForce,       // сила
                        explosionPos,         // центр взрыва
                        explosionRadius,      // радиус
                        explosionUpward,      // подъём (смещает центр вниз → подбрасывает вверх)
                        ForceMode.Impulse     // мгновенный импульс
                    );
                }
            }

            // Визуальная отладка: рисуем сферу взрыва на 1 секунду
            Debug.DrawRay(explosionPos, Vector3.up * 3f, Color.yellow, 1f);
        }
    }
}
