using UnityEngine;

public class EventSubscriber3 : MonoBehaviour
{
    public float moveDistance = 1f;

    public void OnEvent()
    {
        Vector3 dir = Random.value > 0.5f ? Vector3.up : Vector3.down;
        transform.position += dir * moveDistance;
    }
}