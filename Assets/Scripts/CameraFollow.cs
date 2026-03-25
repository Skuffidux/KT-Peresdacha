using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Сюда в инспекторе перетащишь куб
    public float smoothness = 0.125f; // Плавность следования
    public Vector3 offset = new Vector3(0, 0, -10); // Отступ (чтобы камеру не впечатало в куб)

    void LateUpdate()
    {
        // Плавно двигаем камеру к позиции куба + отступ
        transform.position = Vector3.Lerp(transform.position, target.position + offset, smoothness);
    }
}
