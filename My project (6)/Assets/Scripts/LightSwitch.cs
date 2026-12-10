using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    [SerializeField] GameObject _light1;
    [SerializeField] GameObject _light2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _light1.SetActive(true);
        _light2.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _light1.SetActive(!_light1.activeSelf);
            _light2.SetActive(!_light2.activeSelf);
        }
    }
}
