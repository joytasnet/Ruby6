using UnityEngine;
using UnityEngine.UI;

public class UIHealtthBar : MonoBehaviour
{
    public static UIHealtthBar instance { get; private set; }
    public Image mask;
    float originalSize;
    void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalSize = mask.rectTransform.rect.width;
    }

    // Update is called once per frame
    public void SetValue(float value)
    {
        mask.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, originalSize * value);
        
    }
}
