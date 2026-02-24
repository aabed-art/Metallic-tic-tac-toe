using UnityEngine;
using DG.Tweening;

public class VisualJuice : MonoBehaviour
{
    public enum PieceType 
    { 
        CrossOrCircle, 
        WinLine 
    }

    [SerializeField] private PieceType pieceType;

    private void Start()
    {
        // Start runs locally on EVERY client the moment the NetworkObject spawns
        if (pieceType == PieceType.CrossOrCircle)
        {
            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutElastic);
            transform.DORotate(new Vector3(0, 0, 360f), 0.5f, RotateMode.FastBeyond360)
                .SetRelative(true)
                .SetEase(Ease.OutCubic);
            transform.DOScale(new Vector3(1.08f, 1.08f, 1.08f), 1f)
                .SetDelay(0.6f)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }
        else if (pieceType == PieceType.WinLine)
        {
            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one, 0.7f).SetEase(Ease.OutElastic);
            transform.DOScale(new Vector3(1.15f, 1.15f, 1.15f), 0.4f)
                .SetDelay(0.7f)
                .SetLoops(-1, LoopType.Yoyo);
        }
    }

    private void OnDestroy()
    {
        // Always clean up tweens when the object is destroyed
        transform.DOKill();
    }
}