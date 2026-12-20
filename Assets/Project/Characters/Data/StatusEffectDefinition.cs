using UnityEngine;

//A named status effect's display data (M33): conditions and shared effects that no power, action, feat or passive owns
public class StatusEffectDefinition
{
    public string statusEffectId;
    public string displayName;
    public string rulesText;
    public string flavorText; //Optional flavor, shown under the rules text in a different style

    public StatusEffectDefinition(string statusEffectId, string displayName, string rulesText = null)
    {
        this.statusEffectId = statusEffectId;
        this.displayName = displayName;
        this.rulesText = rulesText;
    }
}