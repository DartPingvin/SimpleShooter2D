using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private Button changeSceneButton;
    [SerializeField] private int sceneId;

    private void Awake()
    {
        changeSceneButton.onClick.AddListener(LoadScene);
    }
    private void LoadScene()
    {
        SceneManager.LoadScene(sceneId);
    }
}
