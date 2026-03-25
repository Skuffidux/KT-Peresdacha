using UnityEngine;
using UnityEngine.Events;

// —оздаем специальный тип событи€, который умеет передавать дробное число (float)
[System.Serializable]
public class FloatEvent : UnityEvent<float> { }

public class CharacterStats : MonoBehaviour
{
    // —обыти€ дл€ каждого показател€
    public FloatEvent onHpChanged;
    public FloatEvent onHungerChanged;
    public FloatEvent onFatigueChanged;

    // —ами показатели (от 0 до 1)
    private float hp = 1.0f;
    private float hunger = 1.0f;
    private float fatigue = 0f;

    void Update()
    {
        // ƒл€ теста будем мен€ть показатели на клавиши 1, 2, 3
        if (Input.GetKeyDown(KeyCode.Alpha1)) ChangeHp(-1f);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ChangeHunger(-2f);
        if (Input.GetKeyDown(KeyCode.Alpha3)) ChangeFatigue(-3f);
    }

    public void ChangeHp(float amount)
    {
        hp = Mathf.Clamp01(hp + amount);
        onHpChanged.Invoke(hp); // –ассылаем новое значение HP всем
    }

    public void ChangeHunger(float amount)
    {
        hunger = Mathf.Clamp01(hunger + amount);
        onHungerChanged.Invoke(hunger);
    }

    public void ChangeFatigue(float amount)
    {
        fatigue = Mathf.Clamp01(fatigue + amount);
        onFatigueChanged.Invoke(fatigue);
    }
}
