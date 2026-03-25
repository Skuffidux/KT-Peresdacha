using UnityEngine;
using UnityEngine.Events; // Обязательно добавь это пространство имен

public class EventButton : MonoBehaviour
{
    // Это событие появится в инспекторе, как у стандартной кнопки Unity
    public UnityEvent onButtonPressed;

    private void OnMouseDown() // Сработает при клике на объект (нужен коллайдер)
    {
        Debug.Log("Кнопка нажата!");
        onButtonPressed?.Invoke(); // Запускаем событие
    }
}
