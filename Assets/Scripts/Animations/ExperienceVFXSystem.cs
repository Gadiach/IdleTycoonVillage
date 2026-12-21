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
    [SerializeField] private Camera worldCamera;
    [SerializeField] private ColorDatabase colorDatabase;

    [Header("Animation")]
    [SerializeField] private int flyingIconCount = 8;
    [SerializeField] private float scatterDuration = 0.15f;
    [SerializeField] private float flyDuration = 0.6f;
    [SerializeField] private float spawnInterval = 0.05f;
    [SerializeField] private int bumpCount = 4;

    [Header("Scatter")]
    [SerializeField] private float scatterRadiusX = 50f;
    [SerializeField] private float scatterRadiusY = 60f;
    [SerializeField] private float iconScale = 1f;

    [Header("Building Bump")]
    [SerializeField] private float buildingBumpStrength = 0.035f;
    [SerializeField] private float buildingBumpDuration = 0.2f;
    [SerializeField] private int buildingBumpVibrato = 4;
    [SerializeField] private float buildingBumpElasticity = 0.5f;

    [Header("Worker Bump")]
    [SerializeField] private float workerBumpStrength = 0.08f;
    [SerializeField] private float workerBumpDuration = 0.2f;
    [SerializeField] private int workerBumpVibrato = 4;
    [SerializeField] private float workerBumpElasticity = 0.5f;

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
            info.ExperienceType,
            info.SourcePosition
        );
    }

    private void PulseTarget(Transform target, ExperienceType experienceType)
    {
        if (target == null)
            return;

        if (!targetOriginalScales.TryGetValue(target, out Vector3 originalScale))
        {
            originalScale = target.localScale;
            targetOriginalScales[target] = originalScale;
        }

        float strength = experienceType == ExperienceType.ForWorker
            ? workerBumpStrength
            : buildingBumpStrength;

        float duration = experienceType == ExperienceType.ForWorker
            ? workerBumpDuration
            : buildingBumpDuration;

        int vibrato = experienceType == ExperienceType.ForWorker
            ? workerBumpVibrato
            : buildingBumpVibrato;

        float elasticity = experienceType == ExperienceType.ForWorker
            ? workerBumpElasticity
            : buildingBumpElasticity;

        target.DOKill();
        target.localScale = originalScale;

        target
            .DOPunchScale(
                originalScale * strength,
                duration,
                vibrato,
                elasticity
            )
            .OnComplete(() =>
            {
                if (target != null)
                    target.localScale = originalScale;
            });
    }

    private void PlayExperienceVFX(
        ExperienceType experienceType,
        Vector3 sourcePosition)
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null ||
            university.Placeable == null ||
            worldCamera == null ||
            colorDatabase == null ||
            flyingExperienceIconPrefab == null ||
            flyingExperiencePrefabsContainer == null)
        {
            return;
        }

        Transform target;
        Transform bumpTarget;
        Rarities currentRarity;

        switch (experienceType)
        {
            case ExperienceType.ForBuilding:
                target = university.Placeable.BuildingExperienceTarget;
                bumpTarget = university.Placeable.BuildingExperienceBump;
                currentRarity = university.CurrentRarity;
                break;

            case ExperienceType.ForWorker:
                WorkerData worker = university.Placeable.GetAssignedWorker();

                if (worker == null)
                    return;

                target = university.Placeable.WorkerExperienceTarget;
                bumpTarget = university.Placeable.WorkerExperienceBump;
                currentRarity = worker.CurrentRarity;
                break;

            default:
                return;
        }

        if (target == null)
            return;

        ColorCategory colorCategory =
            RaritySystem.GetColorCategory(currentRarity);

        Color pearlColor = colorDatabase.GetColor(colorCategory);

        for (int i = 0; i < flyingIconCount; i++)
        {
            SpawnExperienceIcon(
                sourcePosition,
                target,
                bumpTarget,
                pearlColor,
                experienceType,
                i
            );
        }
    }

    private void SpawnExperienceIcon(
    Vector3 startPosition,
    Transform target,
    Transform bumpTarget,
    Color pearlColor,
    ExperienceType experienceType,
    int index)
    {
        GameObject experienceObject = Instantiate(
            flyingExperienceIconPrefab,
            flyingExperiencePrefabsContainer
        );

        RectTransform experienceRect =
            experienceObject.GetComponent<RectTransform>();

        Image spawnedPearlIcon = experienceObject.transform
            .GetChild(0)
            .GetComponent<Image>();

        spawnedPearlIcon.color = pearlColor;

        experienceRect.position = startPosition;
        experienceRect.localScale = Vector3.zero;

        // Такий самий Scatter, як у CurrencyVFXSystem
        Vector3 scatterPosition = startPosition + new Vector3(
            Random.Range(-50f, 50f),
            Random.Range(-30f, 60f),
            0f
        );

        Sequence sequence = DOTween.Sequence();

        sequence.SetDelay(index * spawnInterval);

        // Поява перлини
        sequence.Append(
            experienceRect
                .DOScale(1f, scatterDuration)
                .SetEase(Ease.OutBack)
        );

        // Розліт у випадкову позицію
        sequence.Join(
            experienceRect
                .DOMove(scatterPosition, scatterDuration)
                .SetEase(Ease.OutQuad)
        );

        // Прямолінійний політ до будівлі з оновленням її позиції
        sequence.Append(
            DOTween.To(
                () => 0f,
                progress =>
                {
                    if (experienceRect == null || target == null)
                        return;

                    Vector3 targetScreenPosition =
                        worldCamera.WorldToScreenPoint(target.position);

                    experienceRect.position = Vector3.Lerp(
                        scatterPosition,
                        targetScreenPosition,
                        progress
                    );
                },
                1f,
                flyDuration
            ).SetEase(Ease.InQuad)
        );

        // Зменшення перлини під час польоту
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

                int previousBumps =
                    index * totalBumps / totalIcons;

                int currentBumps =
                    (index + 1) * totalBumps / totalIcons;

                if (currentBumps > previousBumps)
                {
                    PulseTarget(bumpTarget, experienceType);
                }
            }

            Destroy(experienceObject);
        });
    }
}
