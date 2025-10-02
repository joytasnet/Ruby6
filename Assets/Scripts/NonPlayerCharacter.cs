using UnityEngine;
using DG.Tweening;
using TMPro;

public class NonPlayerCharacter : MonoBehaviour
{
    public float charPerSec = 0.05f;//１文字あたりの時間
    RectTransform canvas;
    string msg;
    TextMeshProUGUI msgText;
    Sequence seq;
    void Start()
    {
        canvas = transform.GetChild(0).GetComponent<RectTransform>();
        msgText = canvas.GetComponentInChildren<TextMeshProUGUI>();
        msg = msgText.text;
        MsgInit();

    }

    public void DisplayDialog()
    {
        if (seq != null && seq.IsActive())
        {
            seq.Kill();
        }
        seq = DOTween.Sequence();
        seq.Append(canvas.DOScale(Vector2.one * 0.01f, 0.5f))
        .Append(msgText.DOText(msg, msg.Length * charPerSec))
        .AppendInterval(1f)
        .Append(canvas.DOScale(Vector2.zero, 0.5f))
        .OnKill(MsgInit);
    }
    void MsgInit()
    {
        msgText.text = "";
        canvas.localScale = Vector3.zero;
    }
}
