using UnityEngine;

public class EventSubscriber2 : MonoBehaviour
{
    public float moveDistance = 1f;

    public void OnEvent()
    {
        Vector3 dir = Random.value > 0.5f ? Vector3.left : Vector3.right;
        transform.position += dir * moveDistance;
    }
}