using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGameStage1()
    {

        SceneData.sceneToLoad = "Stage 1 Merging Nic";
        SceneManager.LoadScene("LoadingScreen");
    }

    public void PlayGameStage2()
    {
        SceneData.sceneToLoad = "Stage 2 Merging Nic";
        SceneManager.LoadScene("LoadingScreen");
    }
}