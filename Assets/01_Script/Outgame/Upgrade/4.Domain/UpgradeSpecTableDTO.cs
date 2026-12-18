using System;
using System.Collections.Generic;

[Serializable]
public class UpgradeSpecTableDTO
{
    public List<UpgradeSpecDTO> upgrades;
}

[Serializable]
public class UpgradeSpecDTO
{
    public string type;
    public string name;
    public string description_format;
    public string cost_currency_type;
    public double base_cost;
    public double cost_growth_rate;
    public double effect_per_level;
    public int max_level;
}