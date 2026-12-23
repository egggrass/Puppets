using UnityEngine;
using UnityEngine.SceneManagement;

// Put on a button and call Load from its OnClick event.
public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void Load()
    {
        SceneManager.LoadScene(sceneName);
    }
}
