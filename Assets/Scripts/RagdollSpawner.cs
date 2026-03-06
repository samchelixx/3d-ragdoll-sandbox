using UnityEngine;

/// <summary>
/// Спавнер Ragdoll-персонажей из простых примитивов.
/// Программно создаёт гуманоидную фигуру с CharacterJoint и реалистичными ограничениями.
/// Повесить на любой GameObject в сцене (вместе с PlayerController или отдельно).
/// </summary>
public class RagdollSpawner : MonoBehaviour
{
    [Header("Физика Ragdoll")]
    [Tooltip("Перетаскивание (Drag) для всех Rigidbody частей тела")]
    public float bodyDrag = 0.1f;

    [Tooltip("Угловое перетаскивание (Angular Drag)")]
    public float bodyAngularDrag = 0.5f;

    // ===========================
    //  Цвета частей тела
    // ===========================
    private readonly Color skinColor = new Color(0.85f, 0.7f, 0.55f);     // кожа
    private readonly Color torsoColor = new Color(0.2f, 0.4f, 0.7f);      // торс — синий
    private readonly Color legColor = new Color(0.25f, 0.25f, 0.3f);       // ноги — тёмно-серые
    private readonly Color armColor = new Color(0.2f, 0.4f, 0.7f);         // руки — синие (как торс)
    private readonly Color headColor = new Color(0.85f, 0.7f, 0.55f);      // голова — кожа

    /// <summary>
    /// Публичный метод для спавна Ragdoll в указанной позиции.
    /// Вызывается из PlayerController.
    /// </summary>
    public void SpawnRagdoll(Vector3 position)
    {
        // Корневой объект для Ragdoll
        GameObject ragdoll = new GameObject("Ragdoll");
        ragdoll.transform.position = position;

        // ====================================================
        //  1) HIPS (бёдра) — корень иерархии, всё крепится к ним
        // ====================================================
        GameObject hips = CreateBodyPart(
            "Hips", ragdoll.transform, Vector3.zero,
            PrimitiveType.Cube, new Vector3(0.32f, 0.2f, 0.22f),
            torsoColor, 8f
        );

        // ====================================================
        //  2) TORSO (торс) — крепится к бёдрам
        // ====================================================
        GameObject torso = CreateBodyPart(
            "Torso", ragdoll.transform, new Vector3(0f, 0.38f, 0f),
            PrimitiveType.Cube, new Vector3(0.35f, 0.45f, 0.22f),
            torsoColor, 10f
        );
        CreateJoint(torso, hips.GetComponent<Rigidbody>(),
            twistLow: -20f, twistHigh: 20f, swing1: 15f, swing2: 15f);

        // ====================================================
        //  3) HEAD (голова) — крепится к торсу
        // ====================================================
        GameObject head = CreateBodyPart(
            "Head", ragdoll.transform, new Vector3(0f, 0.75f, 0f),
            PrimitiveType.Sphere, new Vector3(0.22f, 0.22f, 0.22f),
            headColor, 3f
        );
        CreateJoint(head, torso.GetComponent<Rigidbody>(),
            twistLow: -40f, twistHigh: 40f, swing1: 30f, swing2: 45f);

        // ====================================================
        //  4) НОГИ (Left / Right)
        // ====================================================
        // --- Левая нога ---
        CreateLeg(ragdoll.transform, hips.GetComponent<Rigidbody>(),
            side: -1f, label: "Left");

        // --- Правая нога ---
        CreateLeg(ragdoll.transform, hips.GetComponent<Rigidbody>(),
            side: 1f, label: "Right");

        // ====================================================
        //  5) РУКИ (Left / Right)
        // ====================================================
        // --- Левая рука ---
        CreateArm(ragdoll.transform, torso.GetComponent<Rigidbody>(),
            side: -1f, label: "Left");

        // --- Правая рука ---
        CreateArm(ragdoll.transform, torso.GetComponent<Rigidbody>(),
            side: 1f, label: "Right");

        // Автоудаление через 30 секунд (чтобы не засорять сцену)
        Destroy(ragdoll, 30f);
    }

    /// <summary>
    /// Создаёт ногу (бедро + голень) и крепит к бёдрам.
    /// </summary>
    /// <param name="parent">Родитель (корень Ragdoll)</param>
    /// <param name="hipsRb">Rigidbody бёдер (точка крепления)</param>
    /// <param name="side">-1 = лево, +1 = право</param>
    /// <param name="label">"Left" / "Right"</param>
    void CreateLeg(Transform parent, Rigidbody hipsRb, float side, string label)
    {
        float xOffset = side * 0.12f; // смещение влево/вправо

        // Верхняя часть ноги (бедро)
        GameObject upperLeg = CreateBodyPart(
            label + " UpperLeg", parent, new Vector3(xOffset, -0.32f, 0f),
            PrimitiveType.Capsule, new Vector3(0.12f, 0.22f, 0.12f),
            legColor, 5f
        );
        CreateJoint(upperLeg, hipsRb,
            twistLow: -5f, twistHigh: 60f, swing1: 80f, swing2: 30f);

        // Нижняя часть ноги (голень)
        GameObject lowerLeg = CreateBodyPart(
            label + " LowerLeg", parent, new Vector3(xOffset, -0.68f, 0f),
            PrimitiveType.Capsule, new Vector3(0.1f, 0.22f, 0.1f),
            legColor, 4f
        );
        // Колено сгибается только назад (twistLow ≈ -130°, twistHigh ≈ 0°)
        CreateJoint(lowerLeg, upperLeg.GetComponent<Rigidbody>(),
            twistLow: -130f, twistHigh: 5f, swing1: 10f, swing2: 5f);
    }

    /// <summary>
    /// Создаёт руку (плечо + предплечье) и крепит к торсу.
    /// </summary>
    void CreateArm(Transform parent, Rigidbody torsoRb, float side, string label)
    {
        float xOffset = side * 0.32f; // смещение от центра торса

        // Верхняя часть руки (плечо)
        GameObject upperArm = CreateBodyPart(
            label + " UpperArm", parent, new Vector3(xOffset, 0.48f, 0f),
            PrimitiveType.Capsule, new Vector3(0.09f, 0.18f, 0.09f),
            armColor, 3f
        );
        CreateJoint(upperArm, torsoRb,
            twistLow: -70f, twistHigh: 70f, swing1: 90f, swing2: 50f);

        // Нижняя часть руки (предплечье)
        GameObject lowerArm = CreateBodyPart(
            label + " LowerArm", parent, new Vector3(xOffset + side * 0.14f, 0.2f, 0f),
            PrimitiveType.Capsule, new Vector3(0.08f, 0.16f, 0.08f),
            skinColor, 2f
        );
        // Локоть сгибается только в одном направлении
        CreateJoint(lowerArm, upperArm.GetComponent<Rigidbody>(),
            twistLow: -5f, twistHigh: 135f, swing1: 10f, swing2: 10f);
    }

    /// <summary>
    /// Создаёт одну часть тела из примитива с Rigidbody.
    /// </summary>
    /// <param name="name">Имя объекта</param>
    /// <param name="parent">Родительский Transform</param>
    /// <param name="localPos">Позиция относительно корня Ragdoll</param>
    /// <param name="primitive">Тип примитива (Cube, Capsule, Sphere)</param>
    /// <param name="scale">Масштаб (размер)</param>
    /// <param name="color">Цвет материала</param>
    /// <param name="mass">Масса Rigidbody (кг)</param>
    /// <returns>Созданный GameObject</returns>
    GameObject CreateBodyPart(string name, Transform parent, Vector3 localPos,
                               PrimitiveType primitive, Vector3 scale,
                               Color color, float mass)
    {
        // Создаём примитив (уже имеет Collider и MeshRenderer)
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = localPos;
        part.transform.localScale = scale;

        // Назначаем материал с цветом
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        part.GetComponent<Renderer>().material = mat;

        // Добавляем и настраиваем Rigidbody
        Rigidbody rb = part.AddComponent<Rigidbody>();
        rb.mass = mass;
        rb.drag = bodyDrag;
        rb.angularDrag = bodyAngularDrag;

        // Непрерывное обнаружение коллизий для мелких/быстрых частей
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        return part;
    }

    /// <summary>
    /// Создаёт CharacterJoint между двумя частями тела с заданными ограничениями.
    /// </summary>
    /// <param name="child">Дочерняя часть тела (та, к которой добавляется Joint)</param>
    /// <param name="parentRb">Rigidbody родительской части тела</param>
    /// <param name="twistLow">Минимальный угол закручивания (Twist)</param>
    /// <param name="twistHigh">Максимальный угол закручивания</param>
    /// <param name="swing1">Лимит качания по первой оси</param>
    /// <param name="swing2">Лимит качания по второй оси</param>
    void CreateJoint(GameObject child, Rigidbody parentRb,
                     float twistLow, float twistHigh,
                     float swing1, float swing2)
    {
        CharacterJoint joint = child.AddComponent<CharacterJoint>();

        // Подключаем к родительскому Rigidbody
        joint.connectedBody = parentRb;

        // Якорная точка — текущая позиция дочернего объекта в локальных координатах
        // (CharacterJoint по умолчанию использует позицию объекта)

        // --- Ограничения закручивания (Twist) ---
        SoftJointLimit lowTwist = new SoftJointLimit();
        lowTwist.limit = twistLow;
        joint.lowTwistLimit = lowTwist;

        SoftJointLimit highTwist = new SoftJointLimit();
        highTwist.limit = twistHigh;
        joint.highTwistLimit = highTwist;

        // --- Ограничения качания (Swing) ---
        SoftJointLimit s1 = new SoftJointLimit();
        s1.limit = swing1;
        joint.swing1Limit = s1;

        SoftJointLimit s2 = new SoftJointLimit();
        s2.limit = swing2;
        joint.swing2Limit = s2;

        // Включаем предобработку для стабильности физики
        joint.enablePreprocessing = false;
    }
}
