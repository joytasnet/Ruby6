using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UIBar : MonoBehaviour
{
    Image image;
    public static UIBar instance { get; private set; }
    void Awake()
    {
        instance = this;
        image = GetComponent<Image>();
    }
    public void SetValue(float value) {

        image.DOFillAmount(value, 1f);
    }
}
