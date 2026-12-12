using System;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ExperienceConfig",
    menuName = "Configs/Experience Config")]
public class ExperienceConfig : ScriptableObject
{
    [Serializable]
    public struct ExperienceEntry
    {
        public Rarities Rarity;
        public int UniversityXPToNextRarity;
        public int WorkerXPToNextRarity;
    }

    [SerializeField] private ExperienceEntry[] experienceEntries;

    public int GetRequiredXP(Rarities rarity, bool isWorker)
    {
        foreach (var entry in experienceEntries)
        {
            if (entry.Rarity == rarity)
            {
                return isWorker
                    ? entry.WorkerXPToNextRarity
                    : entry.UniversityXPToNextRarity;
            }
        }

        return 0;
    }
}