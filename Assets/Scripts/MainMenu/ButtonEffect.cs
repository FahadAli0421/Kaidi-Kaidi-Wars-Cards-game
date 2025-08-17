using UnityEngine;
using DG.Tweening; // DOTween ka namespace

public class ButtonEffect : MonoBehaviour
{
    [Header("Effect Settings")]
    public float scaleUpSize = 1.1f;
    public float duration = 0.5f;     
    public Ease easeType = Ease.InOutSine; 

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;

        // Continuous pulse effect
        transform
            .DOScale(originalScale * scaleUpSize, duration)
            .SetEase(easeType)
            .SetLoops(-1, LoopType.Yoyo); // Infinite loop
    }

    void OnDisable()
    {
        transform.DOKill(); // Stop DOTween when object is disabled
        transform.localScale = originalScale; // Reset scale
    }
}
