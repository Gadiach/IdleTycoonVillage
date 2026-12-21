using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RarityUpgradeSpotLightVFX : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image spotlightImage;

    [Header("Spotlight Settings")]
    [SerializeField, Range(0f, 1f)] private float radius = 0.25f;
    [SerializeField, Range(0f, 1f)] private float softness = 0.15f;
    [SerializeField, Range(0f, 1f)] private float darkness = 0.7f;

    [Header("Animation")]
    [SerializeField] private float fadeInDuration = 0.25f;
    [SerializeField] private float fadeOutDuration = 0.4f;

    private static readonly int RadiusID = Shader.PropertyToID("_Radius");
    private static readonly int SoftnessID = Shader.PropertyToID("_Softness");
    private static readonly int DarknessID = Shader.PropertyToID("_Darkness");

    private Material materialInstance;
    private Tween fadeTween;

    private void Awake()
    {
        materialInstance = new Material(spotlightImage.material);
        spotlightImage.material = materialInstance;

        materialInstance.SetFloat(RadiusID, radius);
        materialInstance.SetFloat(SoftnessID, softness);
        materialInstance.SetFloat(DarknessID, 0f);

        spotlightImage.gameObject.SetActive(false);
    }

    public void Show()
    {
        fadeTween?.Kill();

        materialInstance.SetFloat(RadiusID, radius);
        materialInstance.SetFloat(SoftnessID, softness);
        materialInstance.SetFloat(DarknessID, darkness);

        spotlightImage.gameObject.SetActive(true);
    }

    public void Hide()
    {
        fadeTween?.Kill();

        float currentDarkness = materialInstance.GetFloat(DarknessID);

        fadeTween = DOTween.To(
            () => currentDarkness,
            value =>
            {
                currentDarkness = value;
                materialInstance.SetFloat(DarknessID, value);
            },
            0f,
            fadeOutDuration
        )
        .SetEase(Ease.InQuad)
        .OnComplete(() =>
        {
            spotlightImage.gameObject.SetActive(false);
        });
    }

    private void OnDestroy()
    {
        fadeTween?.Kill();

        if (materialInstance != null)
            Destroy(materialInstance);
    }
}