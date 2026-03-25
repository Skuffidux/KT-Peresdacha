using UnityEngine;

public class CubeController : MonoBehaviour
{
    [Header("Базовые настройки")]
    public float walkSpeed = 8f;
    public float jumpHeight = 2.5f;     // Уменьшил еще в два раза (очень низкий)
    public float rotationSpeed = 15f;
    public Transform camTransform;

    [Header("Настройки Shift (Дальность)")]
    public float sprintMultiplier = 2.0f;
    private float currentSpeed;

    [Header("Проверка земли")]
    public LayerMask groundLayer;
    public float checkRadius = 0.3f; // Уменьшил радиус, чтобы не прыгал в воздухе
    private bool isGrounded;

    private Rigidbody rb;
    private Vector3 moveDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Если слой не выбран в инспекторе, выберем Everything (кроме самого игрока)
        if (groundLayer == 0) groundLayer = ~(1 << gameObject.layer);
    }

    void Update()
    {
        // 1. Проверка земли (Сфера СТРОГО под кубом)
        // Смещаем точку проверки чуть ниже центра куба
        Vector3 spherePos = transform.position + Vector3.down * 0.45f;
        isGrounded = Physics.CheckSphere(spherePos, checkRadius, groundLayer);

        // 2. Логика SHIFT (Для дальности прыжка)
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = walkSpeed * sprintMultiplier;
        }
        else
        {
            currentSpeed = walkSpeed;
        }

        // 3. Ввод WASD
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 forward = camTransform.forward;
        Vector3 right = camTransform.right;
        forward.y = 0;
        right.y = 0;

        moveDirection = (forward.normalized * vertical + right.normalized * horizontal).normalized;

        // 4. Прыжок (ТОЛЬКО если на земле)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Обнуляем текущую вертикальную скорость перед прыжком
            // Это гарантирует, что прыжок всегда будет одной высоты
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpHeight, rb.linearVelocity.z);
        }

        // 5. Поворот
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        if (moveDirection != Vector3.zero)
        {
            Vector3 targetVel = moveDirection * currentSpeed;
            targetVel.y = rb.linearVelocity.y;
            rb.linearVelocity = targetVel;
        }
        else
        {
            // Торможение на земле
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }

    // Визуализация проверки земли (желтый шарик под кубом)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 spherePos = transform.position + Vector3.down * 0.45f;
        Gizmos.DrawWireSphere(spherePos, checkRadius);
    }
}
