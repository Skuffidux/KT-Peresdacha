using UnityEngine;

public class StatBar : MonoBehaviour
{
    public void UpdateVisual(float value)
    {
        // Ограничиваем значение, чтобы объект не стал нулевым или отрицательным
        // (от 0.1 до 2.0, чтобы он всегда был виден)
        float safeScale = Mathf.Clamp(value, 0.1f, 2.0f);

        // Меняем размер РАВНОМЕРНО по всем осям
        transform.localScale = new Vector3(safeScale, safeScale, safeScale);

        // Меняем цвет, чтобы визуально было понятно, что сработало
        if (GetComponent<Renderer>() != null)
        {
            GetComponent<Renderer>().material.color = Color.Lerp(Color.red, Color.green, value);
        }
    }
}
