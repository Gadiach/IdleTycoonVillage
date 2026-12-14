using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceVFXSystem : MonoBehaviour
{
    private readonly Dictionary<Transform, Vector3> targetOriginalScales = new();

    [Header("References")]
    [SerializeField] private RectTransform flyingExperiencePrefabsContainer;
    [SerializeField] private GameObject flyingExperienceIconPrefab;
    [SerializeField] private Sprite experienceIcon;
    [SerializeField] private Camera worldCamera;

    [Header("Animation")]
    [SerializeField] private int flyingIconCount = 8;
    [SerializeField] private float scatterDuration = 0.15f;
    [SerializeField] private float flyDuration = 0.6f;
    [SerializeField] private float spawnInterval = 0.05f;

    [SerializeField] private int bumpCount = 3;

    private void OnEnable()
    {
        EventManager.Instance.AddListener<ExperienceRewardClaimedEvent>(
            OnExperienceRewardClaimed
        );
    }

    private void OnDisable()
    {
        if (EventManager.Instance == null)
            return;

        EventManager.Instance.RemoveListener<ExperienceRewardClaimedEvent>(
            OnExperienceRewardClaimed
        );
    }

    private void OnExperienceRewardClaimed(ExperienceRewardClaimedEvent info)
    {
        PlayExperienceVFX(
            info.MissionType,
            info.SourcePosition
        );
    }

    private void PulseTarget(Transform target)
    {
        if (target == null)
            return;

        if (!targetOriginalScales.TryGetValue(target, out Vector3 originalScale))
        {
            originalScale = target.localScale;
            targetOriginalScales[target] = originalScale;
        }

        target.DOKill();
        target.localScale = originalScale;

        target
            .DOPunchScale(originalScale * 0.035f, 0.2f, 4, 0.5f)
            .OnComplete(() =>
            {
                if (target != null)
                    target.localScale = originalScale;
            });
    }

    private void PlayExperienceVFX(
        MissionType missionType,
        Vector3 sourcePosition)
    {
        Transform target = GetExperienceTarget(missionType);
        Transform bumpTarget = GetExperienceBump(missionType);

        if (target == null || experienceIcon == null || worldCamera == null)
            return;

        for (int i = 0; i < flyingIconCount; i++)
        {
            SpawnExperienceIcon(
    sourcePosition,
    target,
    bumpTarget,
    i
);
        }
    }

    private Transform GetExperienceTarget(MissionType missionType)
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null || university.Placeable == null)
            return null;

        if (missionType == MissionType.UpgradeBuilding)
            return university.Placeable.BuildingExperienceTarget;

        if (missionType == MissionType.UpgradeWorker)
            return university.Placeable.WorkerExperienceTarget;

        return null;
    }

    private Transform GetExperienceBump(MissionType missionType)
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null || university.Placeable == null)
            return null;

        if (missionType == MissionType.UpgradeBuilding)
            return university.Placeable.BuildingExperienceBump;

        if (missionType == MissionType.UpgradeWorker)
            return university.Placeable.WorkerExperienceBump;

        return null;
    }

    private void SpawnExperienceIcon(
    Vector3 startPosition,
    Transform target,
    Transform bumpTarget,
    int index)
    {
        GameObject experienceObject = Instantiate(
            flyingExperienceIconPrefab,
            flyingExperiencePrefabsContainer
        );

        RectTransform experienceRect =
            experienceObject.GetComponent<RectTransform>();

        Image experienceImage =
            experienceObject.GetComponent<Image>();

        experienceImage.sprite = experienceIcon;

        experienceRect.position = startPosition;
        experienceRect.localScale = Vector3.zero;

        Vector3 scatterPosition = startPosition + new Vector3(
            Random.Range(-50f, 50f),
            Random.Range(-30f, 60f),
            0f
        );

        Sequence sequence = DOTween.Sequence();

        sequence.SetDelay(index * spawnInterval);

        sequence.Append(
            experienceRect
                .DOScale(1f, scatterDuration)
                .SetEase(Ease.OutBack)
        );

        sequence.Join(
            experienceRect
                .DOMove(scatterPosition, scatterDuration)
                .SetEase(Ease.OutQuad)
        );

        sequence.Append(
            DOTween.To(
                () => experienceRect.position,
                position => experienceRect.position = position,
                GetTargetScreenPosition(target),
                flyDuration
            )
            .SetEase(Ease.InQuad)
        );

        sequence.Join(
            experienceRect
                .DOScale(0.6f, flyDuration)
                .SetEase(Ease.InQuad)
        );

        sequence.OnComplete(() =>
        {
            if (bumpTarget != null && bumpCount > 0)
            {
                int totalIcons = Mathf.Max(1, flyingIconCount);
                int totalBumps = Mathf.Min(bumpCount, totalIcons);

                int previousBumps = index * totalBumps / totalIcons;
                int currentBumps = (index + 1) * totalBumps / totalIcons;

                if (currentBumps > previousBumps)
                {
                    PulseTarget(bumpTarget);
                }
            }

            Destroy(experienceObject);
        });
    }

    private Vector3 GetTargetScreenPosition(Transform target)
    {
        return worldCamera.WorldToScreenPoint(target.position);
    }
}