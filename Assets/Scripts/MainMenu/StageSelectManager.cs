using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSelectManager : MonoBehaviour
{
    [Header("Daftar Nama Scene Game")]
    public string[] gameScenes;

    [Header("Debug Info")]
    public int currentStageIndex = 0;

    public void OnSelectClicked()
    {
        if (currentStageIndex < 0 || currentStageIndex >= gameScenes.Length)
        {
            Debug.LogError("Index Stage tidak valid atau Nama Scene belum diisi di Inspector!");
            return;
        }

        string targetScene = gameScenes[currentStageIndex];

        SceneData.sceneToLoad = targetScene;

        SceneManager.LoadScene("LoadingScreen");
    }

    public void UpdateStageIndex(int newIndex)
    {
        currentStageIndex = newIndex;
        Debug.Log("Stage aktif sekarang index ke: " + currentStageIndex);
    }
}