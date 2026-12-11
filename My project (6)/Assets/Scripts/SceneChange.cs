using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;


public class SceneChange : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "GameScene";
    [SerializeField] private float delay = 5.0f;
    public UnityEvent _onBeforeLoad;
    private bool _isLoading = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ChangeScene()
    {
        if (_isLoading) return;
        _isLoading = true;
        StartCoroutine(LoadSequence());
    }

    private IEnumerator LoadSequence()
    {
        _onBeforeLoad?.Invoke();
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(nextSceneName);
    }
    // Update is called once per frame
 
}
