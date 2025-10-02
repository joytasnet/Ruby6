using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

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
        DOTween.To(
            () =>mask.rectTransform.rect.width,
            x => mask.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,  x),
            originalSize*value,
            1f


        );

        //mask.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, originalSize * value);
        
    }
}
