using UnityEngine;

public class CameraRotate : MonoBehaviour
{
    public Transform target;
    public float sensitivity = 5f;
    public float zoomSpeed = 5f;

    public float minDistance = 1.5f;
    public float maxDistance = 10f;
    private float currentDistance = 5f;
    private float desiredDistance = 5f;

    private float rotX, rotY;
    public LayerMask obstacleLayers; // В Инспекторе выбери "Default" или слой пола

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        currentDistance = desiredDistance;
    }

    void LateUpdate()
    {
        rotY += Input.GetAxis("Mouse X") * sensitivity;
        rotX -= Input.GetAxis("Mouse Y") * sensitivity;
        rotX = Mathf.Clamp(rotX, -15f, 75f); // Запрещаем камере уходить слишком низко

        // Зум на колесико
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        desiredDistance = Mathf.Clamp(desiredDistance - scroll * zoomSpeed, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(rotX, rotY, 0);
        Vector3 direction = rotation * Vector3.forward;
        Vector3 targetPosition = target.position - (direction * desiredDistance);

        // --- ЛОГИКА ПРОВЕРКИ ПОЛА/СТЕН ---
        RaycastHit hit;
        // Пускаем луч от центра куба к камере
        if (Physics.Raycast(target.position, -direction, out hit, desiredDistance, obstacleLayers))
        {
            // Если луч ударился, ставим камеру чуть ближе точки удара (на 0.2f), чтобы не видеть изнанку
            currentDistance = hit.distance - 0.2f;
        }
        else
        {
            // Если препятствий нет, плавно возвращаемся к желаемому зуму
            currentDistance = Mathf.Lerp(currentDistance, desiredDistance, Time.deltaTime * 10f);
        }

        transform.position = target.position - (direction * currentDistance);
        transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}
