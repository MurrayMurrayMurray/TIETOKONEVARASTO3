using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SceneChanger : MonoBehaviour
{
#if UNITY_EDITOR
    [Header("Drag & Drop Scene Here")]
    [SerializeField] private SceneAsset sceneAsset;
#endif

    // Stores the scene name automatically for builds
    [SerializeField, HideInInspector] private string sceneName;

#if UNITY_EDITOR
    // Runs automatically whenever you drag a scene into the Inspector slot
    private void OnValidate()
    {
        if (sceneAsset != null)
        {
            sceneName = sceneAsset.name;
        }
        else
        {
            sceneName = string.Empty;
        }
    }
#endif

    public void ChangeScene()
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("No scene assigned in the SceneChanger script!");
        }
    }
}