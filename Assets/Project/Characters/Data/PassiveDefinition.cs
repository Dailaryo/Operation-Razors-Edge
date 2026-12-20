using System.Collections.Generic;
using UnityEngine;

public class PassiveDefinition
{
    public string passiveId;
    public string displayName;
    public string rulesText;
    public string flavorText; //M33: optional flavor, shown under the rules text in a different style

    //Helix Warrior mutations: Mutation Point cost to purchase (0 = not purchasable; upgrade tiers come from choice nodes)
    public int mutationCost;

    //Actions on the bar while this passive is unlocked (active mutations). ClassActionSource reads them
    public List<string> grantedActionIds;
    public IEffectSource effectSource;

    public PassiveDefinition(
        string passive,
        string name,
        string rules,
        IEffectSource effect = null,
        int mutationCost = 0,
        List<string> actions = null,
        string flavor = null) //M33: flavor text (step 18)
    {
        passiveId = passive;
        displayName = name;
        rulesText = rules;
        flavorText = flavor;
        effectSource = effect;
        this.mutationCost = mutationCost;
        grantedActionIds = actions ?? new List<string>();
    }
}
