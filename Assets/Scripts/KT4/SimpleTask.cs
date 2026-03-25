using UnityEngine;
using UnityEngine.Events;

public class SimpleTask : MonoBehaviour
{
    // Это событие, которое мы настроим в инспекторе
    public UnityEvent onSpacePressed;

    void Update()
    {
        // Проверяем нажатие пробела в каждом кадре
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Пробел нажат!");
            onSpacePressed?.Invoke(); // Запускаем реакцию всех подписанных объектов
        }
    }

    // --- ТРИ ВАРИАНТА РЕАКЦИИ (МЕТОДЫ) ---

    // 1. Меняет цвет на случайный
    public void ReactionChangeColor()
    {
        GetComponent<Renderer>().material.color = Random.ColorHSV();
    }

    // 2. Подбрасывает объект вверх (нужен Rigidbody)
    public void ReactionJump()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
    }

    // 3. Увеличивает размер объекта
    public void ReactionScaleUp()
    {
        transform.localScale *= 1.1f;
    }
}
