public static class RaritySystem
{
    public static ColorCategory GetColorCategory(Rarities rarity)
    {
        return rarity switch
        {
            Rarities.Primitive => ColorCategory.PrimitiveColor,
            Rarities.Developed => ColorCategory.DevelopedColor,
            Rarities.Industrial => ColorCategory.IndustrialColor,
            Rarities.Modern => ColorCategory.ModernColor,
            Rarities.Futuristic => ColorCategory.FuturisticColor,
            _ => ColorCategory.PrimitiveColor
        };
    }

    public static bool IsRaritySufficient(
    Rarities currentRarity,
    Rarities requiredRarity)
    {
        return GetRarityRank(currentRarity) >=
               GetRarityRank(requiredRarity);
    }

    private static int GetRarityRank(Rarities rarity)
    {
        return rarity switch
        {
            Rarities.Primitive => 0,
            Rarities.Developed => 1,
            Rarities.Industrial => 2,
            Rarities.Modern => 3,
            Rarities.Futuristic => 4,
            _ => -1
        };
    }
}