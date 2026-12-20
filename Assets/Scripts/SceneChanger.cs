using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private Button changeSceneButton;
    [SerializeField] private GameObject panel;
    [SerializeField] private int sceneId;

    private void Awake()
    {
        changeSceneButton.onClick.AddListener(LoadScene);
    }
    private void LoadScene()
    {
        StartCoroutine(Transit());
    }
    private IEnumerator Transit()
    {
        var a = panel.GetComponent<Image>().color.a;
        while (a < 1)
        {
            yield return new WaitForSeconds(0.1f);
            a += 0.1f;
            panel.GetComponent<Image>().color = new Color(0f,0f,0f,a+0.1f);
        }
        SceneManager.LoadScene(sceneId);
    }
}
