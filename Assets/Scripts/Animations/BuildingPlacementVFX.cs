using UnityEngine;
using DG.Tweening;

public class BuildingPlacementVFX : MonoBehaviour
{
    public static BuildingPlacementVFX Instance { get; private set; }

    [Header("Placement Animation")]
    [SerializeField] private float startScale = 0.85f;
    [SerializeField] private float bumpScale = 1.1f;
    [SerializeField] private float duration = 0.3f;

    private void Awake()
    {
        Instance = this;
    }

    public void Play(Transform target)
    {
        if (target == null)
            return;

        target.DOKill();

        Vector3 originalScale = target.localScale;

        target.localScale = originalScale * startScale;

        DOTween.Sequence()
            .Append(
                target.DOScale(originalScale * bumpScale, duration * 0.5f)
                    .SetEase(Ease.OutQuad)
            )
            .Append(
                target.DOScale(originalScale, duration * 0.5f)
                    .SetEase(Ease.OutBack)
            )
            .SetLink(target.gameObject);
    }
}