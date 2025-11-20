using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGameStage1()
    {

        SceneData.sceneToLoad = "Scene 1 Start";
        SceneManager.LoadScene("Loading Screen New");
    }

    public void PlayGameStage2()
    {
        SceneData.sceneToLoad = "Scene 2 Start";
        SceneManager.LoadScene("Loading Screen New");
    }
}