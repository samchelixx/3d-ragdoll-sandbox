using UnityEngine;

/// <summary>
/// Компонент физического снаряда.
/// При столкновении с Rigidbody передаёт мощный импульс в точку контакта.
/// </summary>
public class Projectile : MonoBehaviour
{
    [Tooltip("Сила импульса при попадании (Н)")]
    public float impactForce = 500f;

    /// <summary>
    /// Вызывается при физическом столкновении снаряда с другим коллайдером.
    /// </summary>
    void OnCollisionEnter(Collision collision)
    {
        // Проверяем, есть ли у цели Rigidbody
        Rigidbody targetRb = collision.rigidbody;

        if (targetRb != null)
        {
            // Получаем точку контакта (первую)
            ContactPoint contact = collision.contacts[0];

            // Направление импульса — от снаряда к точке контакта
            Vector3 forceDirection = contact.point - transform.position;
            forceDirection.Normalize();

            // Применяем силу в точку контакта
            // AddForceAtPosition создаёт не только линейное, но и вращательное движение,
            // что делает реакцию Ragdoll более реалистичной
            targetRb.AddForceAtPosition(
                forceDirection * impactForce,   // вектор силы
                contact.point,                   // точка приложения
                ForceMode.Impulse                // мгновенный импульс
            );
        }

        // Уничтожаем снаряд при попадании
        Destroy(gameObject);
    }
}
