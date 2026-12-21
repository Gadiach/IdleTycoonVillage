using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BuildingUpgradeVFX : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleSystem upgradeParticlesPrefab;
    [SerializeField] private RarityUpgradeSpotLightVFX spotlightVFX;

    [Header("Animation")]
    [SerializeField] private float shrinkDuration = 0.15f;
    [SerializeField] private float popDuration = 0.2f;
    [SerializeField] private float settleDuration = 0.25f;

    [SerializeField] private float shrinkScale = 0.9f;
    [SerializeField] private float popScale = 1.1f;

    private readonly Dictionary<Transform, Sequence> activeSequences = new();

    public void Play(
        Transform buildingVisual,
        Transform particleSpawnPoint,
        Action onTransformation)
    {
        if (buildingVisual == null)
            return;

        if (activeSequences.TryGetValue(buildingVisual, out Sequence previous))
        {
            previous.Kill();
            activeSequences.Remove(buildingVisual);
        }

        Vector3 originalScale = buildingVisual.localScale;

        Sequence sequence = DOTween.Sequence();

        activeSequences[buildingVisual] = sequence;

        // 1. Instant Spotlight
        if (spotlightVFX != null)
        {
            sequence.AppendCallback(() =>
            {
                spotlightVFX.Show();
            });
        }

        // 2. Shrink
        sequence.Append(
            buildingVisual
                .DOScale(originalScale * shrinkScale, shrinkDuration)
                .SetEase(Ease.InBack)
        );

        // 3. Transformation
        sequence.AppendCallback(() =>
        {
            onTransformation?.Invoke();

            if (upgradeParticlesPrefab != null)
            {
                Vector3 spawnPosition = particleSpawnPoint != null
                    ? particleSpawnPoint.position
                    : buildingVisual.position;

                ParticleSystem particles = Instantiate(
                    upgradeParticlesPrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                particles.Play();

                ParticleSystem.MainModule main = particles.main;

                float lifetime = main.startLifetime.constantMax;

                Destroy(
                    particles.gameObject,
                    main.duration + lifetime + 0.5f
                );
            }
        });

        // 4. Pop
        sequence.Append(
            buildingVisual
                .DOScale(originalScale * popScale, popDuration)
                .SetEase(Ease.OutBack)
        );

        // 5. Settle
        sequence.Append(
            buildingVisual
                .DOScale(originalScale, settleDuration)
                .SetEase(Ease.OutQuad)
        );

        // 6. Spotlight Fade Out
        sequence.AppendCallback(() =>
        {
            if (spotlightVFX != null)
                spotlightVFX.Hide();
        });

        sequence.OnComplete(() =>
        {
            activeSequences.Remove(buildingVisual);
        });
    }

    private void OnDisable()
    {
        foreach (var sequence in activeSequences.Values)
            sequence.Kill();

        activeSequences.Clear();
    }
}