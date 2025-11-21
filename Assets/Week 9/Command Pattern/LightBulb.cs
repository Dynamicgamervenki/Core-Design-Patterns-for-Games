using UnityEngine;

public class LightBulb : MonoBehaviour
{
    public GameObject _light;
    bool _enabled;

    public void ToogleLightBulb()
    {
        if (_enabled)
        {
            _light.SetActive(false);
            _enabled = false;
        }
        else
        {
            _light.SetActive(true);
            _enabled = true;
        }
    }


    public void ChangeRandomColor()
    {
        Color color = Random.ColorHSV();
        if(_light.TryGetComponent<Light>(out Light light))
        {
            light.color = color;
        }
    }

    public void ChangeColor(Color color)
    {
        if (_light.TryGetComponent<Light>(out Light light))
        {
            light.color = color;
        }
    }
}
