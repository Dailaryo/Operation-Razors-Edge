using UnityEngine;

public class SkillDefinition
{
    public string skillId;
    public string displayName;
    public string rulesText;
    public string flavorText; //M33: optional flavor, shown under the rules text in a different style

    public StatType governingAttribute;

    public bool trainedOnly;
    public bool psionicOnly;

    public SkillDefinition(
        string skillId,
        string displayName,
        string rulesText,
        StatType govAtt,
        bool trained,
        bool psionicOnly = false)
    {
        this.skillId = skillId;
        this.displayName = displayName;
        this.rulesText = rulesText;
        governingAttribute = govAtt;
        trainedOnly = trained;
        this.psionicOnly = psionicOnly;
    }

}
