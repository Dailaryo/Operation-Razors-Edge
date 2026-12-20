using System.Collections.Generic;
using UnityEngine;

//Definition text lookup (M33 3.3, 3.4): turns any ID into what the player sees (name, rules text, flavor) by checking
//every database that owns IDs. Modifier lines use the name; status effects use all three through StatusEffect.sourceId.
//Background skill bonuses ("<backgroundId>_<skill>") resolve to the background's name.
//A modifier source nothing can name shows as written and logs one warning, so missing names stand out in testing
public static class SourceNames
{
    //A definition's player-facing text. Rules and flavor are "" where the definition has none yet
    public readonly struct Text
    {
        public readonly string name;
        public readonly string rules;
        public readonly string flavor;

        public Text(string name, string rules, string flavor)
        {
            this.name = name;
            this.rules = rules ?? "";
            this.flavor = flavor ?? "";
        }
    }

    private static readonly HashSet<string> warned = new HashSet<string>();

    public static string Get(string source)
    {
        if (string.IsNullOrEmpty(source)) return "";

        if (TryFind(source, out Text text)) return text.name;

        int cut = source.IndexOf('_');
        if (cut > 0 && BackgroundDatabase.Definitions.TryGetValue(source.Substring(0, cut), out var background))
            return background.displayName;

        if (warned.Add(source))
            Debug.LogWarning($"[SourceNames] No display name for modifier source '{source}'");
        return source;
    }

    //Name, rules and flavor for an ID (status effects, tooltips). False when no database owns it. No warning here:
    //callers fall back on their own (StatusEffect.DisplayName uses the formatted effect name)
    public static bool TryGetText(string id, out Text text)
    {
        text = default;
        return !string.IsNullOrEmpty(id) && TryFind(id, out text);
    }

    //Dictionaries are read directly: each database's Get warns on a miss, and most checks here miss on purpose
    static bool TryFind(string id, out Text text)
    {
        text = default;

        //Skills are linked as "skill:<SkillType>": TreatInjury is both a skill and an action ID
        if (id.StartsWith("skill:"))
        {
            if (!SkillDatabase.Definitions.TryGetValue(id.Substring(6), out var skill)) return false;

            text = new Text(skill.displayName, skill.rulesText, skill.flavorText);
            return true;
        }

        if (StatusEffectDatabase.Definitions.TryGetValue(id, out var effect))
            text = new Text(effect.displayName, effect.rulesText, effect.flavorText);
        else if (KeywordDatabase.Definitions.TryGetValue(id, out var keyword))
            text = new Text(keyword.displayName, keyword.rulesText, keyword.flavorText);
        else if (FeatDatabase.Definitions.TryGetValue(id, out var feat))
            text = new Text(feat.displayName, feat.rulesText, feat.flavorText);
        else if (PassiveDatabase.Definitions.TryGetValue(id, out var passive))
            text = new Text(passive.displayName, passive.rulesText, passive.flavorText);
        else if (PowerDatabase.Definitions.TryGetValue(id, out var power))
            text = new Text(power.DisplayName, power.rulesText, power.flavorText);
        else if (ActionDatabase.Definitions.TryGetValue(id, out var action))
            text = new Text(action.DisplayName, action.rulesText, action.flavorText);
        else if (ClassDatabase.Definitions.TryGetValue(id, out var classDef))
            text = new Text(classDef.displayName, classDef.rulesText, classDef.flavorText);
        else if (SpeciesDatabase.Definitions.TryGetValue(id, out var species))
            text = new Text(species.displayName, species.rulesText, species.flavorText);
        else if (BackgroundDatabase.Definitions.TryGetValue(id, out var background))
            text = new Text(background.displayName, background.rulesText, background.flavorText);
        else if (EnemyDatabase.Definitions.TryGetValue(id, out var enemy))
            text = new Text(enemy.displayName, enemy.rulesText, enemy.flavorText);
        else if (ItemDatabase.Definitions.TryGetValue(id, out var item))
            text = new Text(item.displayName, item.rulesText, item.flavorText);
        else if (ItemModDatabase.Definitions.TryGetValue(id, out var itemMod))
            text = new Text(itemMod.displayName, itemMod.rulesText, itemMod.flavorText);
        else
        {
            foreach (var node in ChoiceNodeDatabase.Definitions.Values)
            {
                foreach (var option in node.options)
                {
                    if (option.optionId != id) continue;

                    text = new Text(option.displayName, option.rulesText, option.flavorText);
                    return true;
                }
            }

            //Class resources live on their classes (ResourceIds has no database)
            foreach (var owner in ClassDatabase.Definitions.Values)
            {
                var resource = owner.resource;
                if (resource == null || resource.resourceId != id) continue;

                text = new Text(resource.displayName, resource.rulesText, resource.flavorText);
                return true;
            }
            return false;
        }

        return true;
    }
}