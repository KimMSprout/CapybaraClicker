using System.Collections.Generic;

[System.Serializable]
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new();
    public Dictionary<UpgradeType, int> upgrades = new();
}
