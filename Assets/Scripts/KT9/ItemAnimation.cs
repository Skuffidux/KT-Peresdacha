using UnityEngine;

public class ItemAnimation : MonoBehaviour
{
    [Header("Настройки вращения")]
    public float rotationSpeed = 50f;

    [Header("Настройки покачивания")]
    public float amplitude = 0.5f; // Высота покачивания
    public float frequency = 1f;   // Скорость покачивания

    private Vector3 startPosition;

    void Start()
    {
        // Запоминаем начальную позицию предмета
        startPosition = transform.position;
    }

    void Update()
    {
        // 1. Вращение вокруг оси Y
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        // 2. Покачивание вверх-вниз по синусоиде
        float newY = startPosition.y + Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
