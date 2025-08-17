using UnityEngine;
using DG.Tweening;

public class MoveUI : MonoBehaviour
{
    public RectTransform pointA;
    public RectTransform pointB;
    public float moveDuration = 1f;
    public Ease moveEase = Ease.OutQuad;

    private bool isOnA = true;


    public void MoveToTarget()
    {
        if (pointA == null || pointB == null) return;

        RectTransform uiElement = GetComponent<RectTransform>();
        uiElement.DOKill(); 

        if (pointA.parent == uiElement.parent && pointB.parent == uiElement.parent)
        {
            Vector2 targetPos = isOnA ? pointB.anchoredPosition : pointA.anchoredPosition;
            uiElement.DOAnchorPos(targetPos, moveDuration).SetEase(moveEase);
        }
        else
        {
            Vector3 targetPos = isOnA ? pointB.position : pointA.position;
            uiElement.DOMove(targetPos, moveDuration).SetEase(moveEase);
        }

        isOnA = !isOnA;
    }
}
