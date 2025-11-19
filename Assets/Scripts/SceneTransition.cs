using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private Animator transitionAnim;
    [SerializeField] private string sceneName;
    [SerializeField] private BoxController box1;
    [SerializeField] private BoxController box2;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && box1.isOpened && box2.isOpened) StartCoroutine(LoadLevel());
    }

    IEnumerator LoadLevel()
    {
        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);
        SceneManager.LoadSceneAsync(sceneName);
    }
}
