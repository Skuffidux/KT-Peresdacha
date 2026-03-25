using UnityEngine;

public class BotControl : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        // Программа находит аниматор на кубе при старте
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Нажми 1 для Приветствия (doHi)
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            anim.SetTrigger("doHi");
        }

        // Нажми 2 для Удивления (doWow)
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            anim.SetTrigger("doWow");
        }

        // Нажми 3 для Удара (doPunch)
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            anim.SetTrigger("doPunch");
        }
    }
}
