using UnityEngine;

public class SoundSystem : MonoBehaviour
{
    public static SoundSystem Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip buildingPlacedSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        EventManager.Instance.AddListener<BuildingPlacedEvent>(
            OnBuildingPlaced
        );

        EventManager.Instance.AddListener<WorkerAssignedToBuildingEvent>(
    OnWorkerAssignedToBuilding
);
    }

    private void OnDisable()
    {
        if (EventManager.Instance == null)
            return;

        EventManager.Instance.RemoveListener<BuildingPlacedEvent>(
            OnBuildingPlaced
        );

        EventManager.Instance.RemoveListener<WorkerAssignedToBuildingEvent>(
    OnWorkerAssignedToBuilding
);
    }

    private void OnBuildingPlaced(BuildingPlacedEvent eventData)
    {
        PlaySFX(buildingPlacedSound);
    }

    private void OnWorkerAssignedToBuilding(
    WorkerAssignedToBuildingEvent eventData)
    {
        PlaySFX(buildingPlacedSound);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }
}