using UnityEngine;

public class EventSubscriber1 : MonoBehaviour
{
    private Renderer rend;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
    }

    public void OnEvent()
    {
        if (rend != null)
        {
            Color c = new Color(Random.value, Random.value, Random.value);
            rend.material.color = c;
        }
    }
}