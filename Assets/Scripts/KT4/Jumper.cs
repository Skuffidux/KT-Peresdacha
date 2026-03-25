using UnityEngine;

public class Jumper : MonoBehaviour
{
    public float force = 5f;
    public void Jump()
    {
        GetComponent<Rigidbody>().AddForce(Vector3.up * force, ForceMode.Impulse);
    }
}
