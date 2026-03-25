using UnityEngine;

public class PendulumMotor : MonoBehaviour
{
    private HingeJoint hinge;
    public float targetSpeed = 200f; // Скорость качания

    void Start()
    {
        hinge = GetComponent<HingeJoint>();
    }

    void Update()
    {
        // Если маятник дошел до верхнего лимита (почти 100)
        if (hinge.angle >= hinge.limits.max - 5f)
        {
            JointMotor motor = hinge.motor;
            motor.targetVelocity = -targetSpeed; // Едем назад
            hinge.motor = motor;
        }

        // Если маятник дошел до нижнего лимита (почти -100)
        if (hinge.angle <= hinge.limits.min + 5f)
        {
            JointMotor motor = hinge.motor;
            motor.targetVelocity = targetSpeed; // Едем вперед
            hinge.motor = motor;
        }
    }
}
