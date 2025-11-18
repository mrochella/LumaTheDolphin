using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGameStage1()
    {

        SceneData.sceneToLoad = "Stage 1 Sound Nessa";
        SceneManager.LoadScene("LoadingScreen");
    }

    public void PlayGameStage2()
    {
        SceneData.sceneToLoad = "Stage 2 Collectibles Megan";
        SceneManager.LoadScene("LoadingScreen");
    }
}