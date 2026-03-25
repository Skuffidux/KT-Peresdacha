using UnityEngine;
using UnityEngine.Events;

public class Publisher : MonoBehaviour
{
    public UnityEvent OnButtonPressed;

    public void ButtonPressed()
    {
        OnButtonPressed?.Invoke();
    }

#if UNITY_EDITOR
    private void Reset()
    {
        if (OnButtonPressed == null)
            OnButtonPressed = new UnityEvent();
    }
#endif
}