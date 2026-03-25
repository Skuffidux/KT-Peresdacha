using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    public Animator animator;

    public void MoveToScene(int sceneIndex)
    {
        StartCoroutine(FadeAndLoad(sceneIndex));
    }

    IEnumerator FadeAndLoad(int sceneIndex)
    {
        // Запускаем анимацию затемнения
        animator.SetTrigger("StartFade");
        // Ждем 1 секунду (длительность анимации)
        yield return new WaitForSeconds(1f);
        // Грузим сцену
        SceneManager.LoadScene(sceneIndex);
    }
}
