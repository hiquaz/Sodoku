using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
public class CanvasAutofitScreen : MonoBehaviour
{
    private CanvasScaler _canvasScaler;
    private RectTransform _rect;
    
    const float threshold = 0.01f;

    private void Awake()
    {
        _canvasScaler = GetComponent<CanvasScaler>();
        _rect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        UpdateScale();
    }

    // private void OnRectTransformDimensionsChange()
    // {
    //     UpdateScale();
    // }

    private void UpdateScale()
    {
        float screenRatio = _rect.rect.height / _rect.rect.width;
        float refRatio = _canvasScaler.referenceResolution.y /
                         _canvasScaler.referenceResolution.x;

        // _canvasScaler.matchWidthOrHeight =
        //     screenRatio > refRatio ? 0f : 1f;
        
        if (Mathf.Abs(screenRatio - refRatio) <= threshold)
        {
            _canvasScaler.matchWidthOrHeight = 0.5f;
        }
        else if (screenRatio > refRatio)
        {
            _canvasScaler.matchWidthOrHeight = 0f; // màn hình cao
        }
        else
        {
            _canvasScaler.matchWidthOrHeight = 1f; // màn hình bè
        }

    }
}