using UnityEngine;

/// <summary>
/// Скрипт инициализации сцены.
/// Создаёт землю (Ground), направленный свет и настраивает курсор.
/// Повесить на любой пустой GameObject в сцене.
/// </summary>
public class SceneSetup : MonoBehaviour
{
    [Header("Настройки земли")]
    [Tooltip("Масштаб плоскости (1 = 10×10 м в Unity)")]
    public float groundScale = 100f;

    [Tooltip("Цвет земли")]
    public Color groundColor = new Color(0.35f, 0.55f, 0.3f); // приглушённый зелёный

    [Header("Настройки света")]
    [Tooltip("Интенсивность направленного света")]
    public float lightIntensity = 1.2f;

    [Tooltip("Цвет света (тёплый)")]
    public Color lightColor = new Color(1f, 0.95f, 0.85f);

    void Awake()
    {
        CreateGround();
        CreateDirectionalLight();
        SetupCursor();
    }

    /// <summary>
    /// Создаёт огромную плоскость-землю с простым цветным материалом.
    /// </summary>
    void CreateGround()
    {
        // Создаём примитивную плоскость — она уже имеет MeshRenderer и MeshCollider
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";

        // Масштабируем до нужного размера (100 → ~1000×1000 метров)
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(groundScale, 1f, groundScale);

        // Создаём и назначаем простой материал
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = groundColor;
        ground.GetComponent<Renderer>().material = mat;

        // Помечаем как статический для оптимизации батчинга
        ground.isStatic = true;
    }

    /// <summary>
    /// Создаёт направленный свет (имитация солнца).
    /// </summary>
    void CreateDirectionalLight()
    {
        GameObject lightObj = new GameObject("Directional Light");

        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;           // направленный свет
        light.color = lightColor;                      // тёплый оттенок
        light.intensity = lightIntensity;              // яркость
        light.shadows = LightShadows.Soft;             // мягкие тени

        // Поворачиваем свет, чтобы имитировать солнце под углом 50°
        lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    /// <summary>
    /// Скрывает и блокирует курсор для First-Person режима.
    /// </summary>
    void SetupCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;  // фиксируем курсор в центре экрана
        Cursor.visible = false;                     // скрываем курсор
    }
}
