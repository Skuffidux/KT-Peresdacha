using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [Header("Скорость вращения")]
    public float verticalSpeed = 50f;   // Вокруг оси Y (влево-вправо)
    public float horizontalSpeed = 30f; // Вокруг оси X (вверх-вниз)

    void Update()
    {
        // Создаем вектор вращения на основе заданных скоростей
        Vector3 rotation = new Vector3(horizontalSpeed, verticalSpeed, 0);

        // Применяем вращение с поправкой на время (Time.deltaTime)
        transform.Rotate(rotation * Time.deltaTime);
    }
}
