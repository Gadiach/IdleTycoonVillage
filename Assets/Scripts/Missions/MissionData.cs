using UnityEngine;

[CreateAssetMenu(fileName = "Mission", menuName = "Missions/Mission")]
public class MissionData : ScriptableObject
{
    [Header("Identification")]
    public string id;

    [Header("UI")]
    public string missionName;

    [Header("Mission")]
    public MissionType missionType;
    public int targetValue;

    [SerializeField] private bool needBusinessType;
    [SerializeField] private BusinessType targetBusinessType;

    [SerializeField] private bool needRarity;
    [SerializeField] private Rarities targetRarity;

    [Header("Reward")]
    public RewardType rewardType;
    public CurrencyCategory rewardCurrencyCategory;
    public CurrencyType rewardCurrency;
    [Min(0)] public int rewardAmount;

    public ExperienceType experienceType;
    [Min(0)] public int experienceReward;

    public bool NeedBusinessType => needBusinessType;
    public bool NeedRarity => needRarity;

    public BusinessType TargetBusinessType => targetBusinessType;
    public Rarities TargetRarity => targetRarity;
}