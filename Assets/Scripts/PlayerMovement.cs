using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;        // Скорость бега
    public float jumpForce = 10f;   // Сила прыжка
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Движение ВЛЕВО (A) и ВПРАВО (D)
        float moveInput = 0;

        if (Input.GetKey(KeyCode.A))
        {
            moveInput = -1; // Идем влево
        }
        else if (Input.GetKey(KeyCode.D))
        {
            moveInput = 1;  // Идем вправо
        }

        // Применяем скорость к физике (по горизонтали moveInput, по вертикали оставляем как есть)
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);

        // ПРЫЖОК на W
        // Проверяем нажатие W и что куб почти не двигается по вертикали (чтобы не прыгать в воздухе)
        if (Input.GetKeyDown(KeyCode.W) && Mathf.Abs(rb.velocity.y) < 0.05f)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}
