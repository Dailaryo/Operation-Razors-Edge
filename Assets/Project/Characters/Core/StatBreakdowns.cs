using UnityEngine;

//Breakdowns of the derived numbers the player sees (M33 3.3), built from Unit.GetStatBreakdown and the same terms the
//Unit's own Get methods use. Each checks its total against the method the game calls and logs a warning on a mismatch,
//so a breakdown that drifts from the game's math shows up in testing. Built only when a tooltip opens
public static class StatBreakdowns
{
    public static StatBreakdown Attribute(Unit unit, StatType attribute)
    {
        var breakdown = unit.GetAttributeBreakdown(attribute, Abbreviation(attribute));
        int modifier = CharacterProgression.GetAbilityModifier(breakdown.total);
        breakdown.note = $"Modifier {Signed(modifier)}: (score - 10) ÷ 2, rounded down";
        return Check(breakdown, unit.GetAttribute(attribute));
    }

    //The stored maximum split into hit dice with Endurance and favored class HP; anything else stored there shows as
    //"Other". Then MaxHP modifiers (Toughness). GetMaxHP never goes below 1
    public static StatBreakdown MaxHP(Unit unit)
    {
        var breakdown = new StatBreakdown("Hit Points");
        var data = unit.sourceCharacterData;

        if (data != null)
        {
            int endMod = CharacterProgression.GetAbilityModifier(data.GetAttributeScore(StatType.Endurance));
            int fromRolls = data.GetHitPointsFromRolls(endMod);
            int favored = data.favoredClassBonuses.FindAll(b => b == CharacterData.FavoredClassBonus.HitPoint).Count;
            int other = unit.maxHP - fromRolls - favored;

            breakdown.AddBase("Hit dice + END", fromRolls);
            if (favored != 0) breakdown.AddPart("Favored class", favored);
            if (other != 0) breakdown.AddPart("Other", other);
        }
        else
            breakdown.AddBase("Base", unit.maxHP);

        var modifiers = unit.GetStatBreakdown(StatType.MaxHP, "Hit points", includeBase: false);
        breakdown.AddLines(modifiers);
        breakdown.total = Mathf.Max(1, modifiers.total);
        return Check(breakdown, unit.GetMaxHP());
    }

    //One line per class (M32: each class add its own BAB)
    public static StatBreakdown BAB(Unit unit)
    {
        return Check(unit.GetStatBreakdown(StatType.BaseAttackBonus, "Base attack bonus"), unit.GetBAB());
    }

    public static StatBreakdown Defense(Unit unit)
    {
        var breakdown = new StatBreakdown("Defense");
        breakdown.AddBase("Base", 10);

        //Flat-footed loses the Agility bonus: a modifier of 0 or more shows muted with the reason, so the tooltip says
        //why it isn't counted. A penalty still applies and shows as a normal line
        int agility = unit.GetModifier(StatType.Agility);
        bool agilityLost = unit.IsFlatFooted && agility >= 0;
        int agilityPart = agilityLost ? 0 : agility;
        if (agilityLost)
            breakdown.AddMutedPart("AGI", agility, "lost: flat-footed");
        else
            breakdown.AddPart("AGI", agility);

        int total = 10 + agilityPart + AddStat(breakdown, unit, StatType.Defense, "Defense");

        int armor = unit.GetProtection();
        if (armor != 0)
            breakdown.AddPart("Armor", armor);
        total += armor;

        total += AddStat(breakdown, unit, StatType.NaturalArmor, "Natural Armor");

        breakdown.total = total;
        return Check(breakdown, unit.GetDefense());
    }

    public static StatBreakdown Save(Unit unit, Unit.SaveType save, EffectDescriptor context = EffectDescriptor.None)
    {
        StatType stat, ability;
        string label;

        switch (save)
        {
            case Unit.SaveType.Resolve: stat = StatType.Resolve; ability = StatType.Endurance; label = "Resolve"; break;
            case Unit.SaveType.Response: stat = StatType.Response; ability = StatType.Agility; label = "Response"; break;
            default: stat = StatType.Focus; ability = StatType.Insight; label = "Focus"; break;
        }

        var breakdown = new StatBreakdown(label);
        int abilityMod = unit.GetModifier(ability);
        breakdown.AddPart(Abbreviation(ability), abilityMod);

        breakdown.total = abilityMod + AddStat(breakdown, unit, stat, label, context);
        return Check(breakdown, unit.GetSaveValue(save, context));
    }

    public static StatBreakdown Initiative(Unit unit)
    {
        var breakdown = new StatBreakdown("Initiative");
        int agility = unit.GetModifier(StatType.Agility);
        breakdown.AddPart("AGI", agility);

        breakdown.total = agility + AddStat(breakdown, unit, StatType.Initiative, "Initiative");
        return Check(breakdown, unit.GetDerivedStat(StatType.Initiative));
    }

    //Attack bonus as the player sees it: BAB plus GetAccuracy's terms (ability, Accuracy, melee or ranged, unarmed).
    //Weapon nonproficiency (-4) is applied per attack in CombatResolver, so it belongs in the roll tooltip (step 14)
    //includeBAB false: the accuracy part only (ability + Accuracy modifiers), which CombatResolver logs beside BAB
    public static StatBreakdown Attack(Unit unit, bool melee, bool useAgilityOverride = false, bool includeBAB = true)
    {
        var breakdown = new StatBreakdown(melee ? "Melee Attack" : "Ranged Attack");

        int bab = includeBAB ? unit.GetBAB() : 0;
        if (includeBAB) breakdown.AddPart("BAB", bab);

        StatType ability = (useAgilityOverride || !melee) ? StatType.Agility : StatType.Power;
        int abilityMod = unit.GetModifier(ability);
        breakdown.AddPart(Abbreviation(ability), abilityMod);

        int total = bab + abilityMod;
        total += AddStat(breakdown, unit, StatType.Accuracy, "Accuracy");
        total += melee
            ? AddStat(breakdown, unit, StatType.MeleeAccuracy, "Melee accuracy")
            : AddStat(breakdown, unit, StatType.RangedAccuracy, "Ranged accuracy");
        if (melee && unit.IsUnarmed())
            total += AddStat(breakdown, unit, StatType.UnarmedAccuracy, "Unarmed accuracy");

        breakdown.total = total;
        return Check(breakdown, bab + unit.GetAccuracy(melee, useAgilityOverride));
    }

    //Melee damage bonus: POW plus MeleePower modifiers (Enhanced Musculature, Power Attack...)
    public static StatBreakdown MeleeDamageBonus(Unit unit)
    {
        var breakdown = new StatBreakdown("Melee damage bonus");
        int power = unit.GetModifier(StatType.Power);
        breakdown.AddPart("POW", power);

        breakdown.total = power + AddStat(breakdown, unit, StatType.MeleePower, "Melee damage");
        return Check(breakdown, unit.GetDerivedStat(StatType.MeleePower));
    }

    //Tiles per move. Disabled or slowed halves it (minimum 1), shown as its own line so the parts still add up.
    //Speed from planned actions (Burst on self) is planning-only and isn't part of this breakdown
    public static StatBreakdown MoveSpeed(Unit unit)
    {
        var breakdown = new StatBreakdown("Move speed");
        int speed = AddStat(breakdown, unit, StatType.MoveSpeed, "Move speed");

        bool disabled = unit.IsDisabled();
        bool halved = disabled || unit.activeEffects.Exists(e => e.HalvesSpeed && !unit.IsSuppressed(e));
        if (halved)
        {
            int half = Mathf.Max(1, speed / 2);
            breakdown.AddPart(disabled ? "Halved (disabled)" : "Halved (slowed)", half - speed);
            speed = half;
        }

        breakdown.total = speed;
        return Check(breakdown, unit.GetMoveSpeed());
    }

    //GetMassiveDamageThreshold uses the stored END score (temporary END changes don't count) plus twice the level
    public static StatBreakdown MassiveDamageThreshold(Unit unit)
    {
        var breakdown = new StatBreakdown("Massive damage threshold");
        var data = unit.sourceCharacterData;

        int end = data != null ? data.GetAttributeScore(StatType.Endurance) : 10;
        int level = data != null ? data.level : 1;
        breakdown.AddBase("END score", end);
        breakdown.AddPart("Level × 2", level * 2);

        breakdown.total = end + level * 2
                          + AddStat(breakdown, unit, StatType.MassiveDamageThreshold, "Massive damage threshold");
        return Check(breakdown, unit.GetMassiveDamageThreshold());
    }

    //Ranks (capped at character level, as GetSkillTotal counts them), the governing attribute, the class skill +3
    //(needs at least 1 rank) and skill modifiers. Classless units have no skills: null
    public static StatBreakdown Skill(Unit unit, SkillType skill)
    {
        var data = unit.sourceCharacterData;
        if (data == null) return null;

        var def = SkillDatabase.Definitions[skill.ToString()];
        var breakdown = new StatBreakdown(def.displayName);

        data.skillRanks.TryGetValue(skill, out int stored);
        int ranks = Mathf.Min(stored, data.level);
        breakdown.AddBase(stored > ranks ? $"Ranks ({stored}, capped at level {data.level})" : "Ranks", ranks);

        int attribute = unit.GetModifier(def.governingAttribute);
        breakdown.AddPart(Abbreviation(def.governingAttribute), attribute);

        int classSkill = SkillResolver.IsClassSkill(unit, skill) && ranks >= 1 ? 3 : 0;
        if (classSkill != 0)
            breakdown.AddPart("Class skill", classSkill);

        breakdown.total = ranks + attribute + classSkill
                          + AddStat(breakdown, unit, SkillResolver.GetSkillStatType(skill), def.displayName);
        return Check(breakdown, SkillResolver.GetSkillTotal(unit, skill));
    }

    //Each psionic class's table value at its own level, plus the 3.5 bonus: key ability modifier × manifester level ÷ 2
    public static StatBreakdown PowerPoints(Unit unit)
    {
        var data = unit.sourceCharacterData;
        if (data == null) return null;

        var psionicClasses = data.GetPsionicClasses();
        if (psionicClasses.Count == 0) return null;

        var breakdown = new StatBreakdown("Power points");
        int basePoints = 0;

        foreach (var classDef in psionicClasses)
        {
            int level = data.GetClassLevel(classDef.classId);
            if (classDef.powerPointProgression != null && classDef.powerPointProgression.TryGetValue(level, out int points))
            {
                breakdown.AddBase($"{classDef.displayName} {level}", points);
                basePoints += points;
            }
        }

        StatType key = psionicClasses[0].psionicKeyAbility;
        int keyMod = unit.GetModifier(key);
        int bonus = Mathf.Max(0, keyMod * data.manifesterLevel / 2);
        breakdown.AddPart($"{Abbreviation(key)} bonus", bonus);
        breakdown.note = $"{Abbreviation(key)} bonus: {Abbreviation(key)} {Signed(keyMod)} × manifester level " +
                         $"{data.manifesterLevel} ÷ 2, rounded down (minimum 0)";

        breakdown.total = Mathf.Max(0, basePoints + bonus);
        return Check(breakdown, PowerPointManager.CalculateMaxPowerPoints(unit));
    }

    //Psionic class levels, the species bonus on the first psionic level (Psionic Affinity), then negative levels.
    //Anything else stored in manifesterLevel shows as "Other"
    public static StatBreakdown ManifesterLevel(Unit unit)
    {
        var data = unit.sourceCharacterData;
        if (data == null) return null;

        var breakdown = new StatBreakdown("Manifester level");
        int total = 0;

        foreach (var classDef in data.GetPsionicClasses())
        {
            int level = data.GetClassLevel(classDef.classId);
            breakdown.AddPart($"{classDef.displayName} {level}", level);
            total += level;
        }

        int species = 0;
        if (total > 0 && !string.IsNullOrEmpty(data.speciesId))
            species = SpeciesDatabase.Get(data.speciesId)?.manifesterLevelBonus ?? 0;
        if (species != 0)
        {
            breakdown.AddPart("Species", species, data.speciesId);
            total += species;
        }

        int other = data.manifesterLevel - total;
        if (other != 0)
        {
            breakdown.AddPart("Other", other);
            total += other;
        }

        var negative = unit.activeEffects.Find(e => e is NegativeLevelsEffect) as NegativeLevelsEffect;
        if (negative != null && negative.levels > 0)
        {
            breakdown.AddPart("Negative levels", -negative.levels);
            total -= negative.levels;
        }

        breakdown.total = Mathf.Max(0, total);
        return Check(breakdown, unit.GetEffectiveManifesterLevel());
    }

    //The owning class's maximum at its own level, then effects that raise the pool directly (Apotheosis, Cybernetic Mastery)
    public static StatBreakdown ResourceMax(Unit unit, string resourceId)
    {
        var pool = unit.GetResource(resourceId);
        var data = unit.sourceCharacterData;
        if (pool == null || data == null) return null;

        var breakdown = new StatBreakdown($"{pool.definition.displayName} maximum");
        int total = 0;

        foreach (var classId in data.GetClassesInOrder())
        {
            var classDef = ClassDatabase.Get(classId);
            if (classDef?.resource == null || classDef.resource.resourceId != resourceId) continue;

            int level = data.GetClassLevel(classId);
            int fromLevel = classDef.resource.GetMaxAtLevel(level);
            breakdown.AddPart($"{classDef.displayName} {level}", fromLevel);
            total += fromLevel;
        }

        foreach (var effect in unit.activeEffects)
        {
            if (effect is IResourceMaxBonus bonus && bonus.ResourceMaxBonusId == resourceId)
            {
                breakdown.AddPart(SourceNames.Get(bonus.ResourceMaxBonusSource), bonus.ResourceMaxBonus,
                    bonus.ResourceMaxBonusSource);
                total += bonus.ResourceMaxBonus;
            }
        }

        breakdown.total = total;
        return Check(breakdown, pool.max);
    }

    //Class feature DC (M32): 10 + half the granting class's level + the ability modifier
    public static StatBreakdown ClassFeatureDC(Unit unit, string classId, StatType ability, string label)
    {
        var breakdown = new StatBreakdown(label);
        int level = unit.GetClassLevel(classId);
        string className = ClassDatabase.Get(classId)?.displayName ?? classId;
        int mod = unit.GetModifier(ability);

        breakdown.AddBase("Base", 10);
        breakdown.AddPart($"½ {className} level ({level})", level / 2);
        breakdown.AddPart(Abbreviation(ability), mod);

        breakdown.total = 10 + level / 2 + mod;
        return Check(breakdown, unit.GetClassFeatureDC(classId, ability));
    }

    //Feat DC: 10 + half the character level + the ability modifier (Knockout Punch, Frightful Presence)
    public static StatBreakdown CharacterLevelDC(Unit unit, StatType ability, string label)
    {
        var breakdown = new StatBreakdown(label);
        int level = unit.sourceCharacterData != null ? unit.sourceCharacterData.level : 1;
        int mod = unit.GetModifier(ability);

        breakdown.AddBase("Base", 10);
        breakdown.AddPart($"½ character level ({level})", level / 2);
        breakdown.AddPart(Abbreviation(ability), mod);

        breakdown.total = 10 + level / 2 + mod;
        return Check(breakdown, unit.GetCharacterLevelDC(ability));
    }

    //Psionic power DC: 10 + power level + the manifester's key ability modifier. Augment DC increases are per
    //manifestation, so they belong in the roll tooltip (step 14)
    public static StatBreakdown PowerDC(Unit unit, PsionicPowerDefinition power)
    {
        var breakdown = new StatBreakdown("Save DC");
        StatType key = power.GetKeyAbility(unit);
        int mod = unit.GetModifier(key);

        breakdown.AddBase("Base", 10);
        breakdown.AddPart("Power level", power.powerLevel);
        breakdown.AddPart(Abbreviation(key), mod);

        breakdown.total = 10 + power.powerLevel + mod;
        return Check(breakdown, power.GetSaveDC(unit));
    }

    public static string Abbreviation(StatType attribute)
    {
        switch (attribute)
        {
            case StatType.Power: return "POW";
            case StatType.Agility: return "AGI";
            case StatType.Endurance: return "END";
            case StatType.Cognition: return "COG";
            case StatType.Insight: return "INS";
            case StatType.Presence: return "PRE";
            default: return attribute.ToString();
        }
    }

    //Adds a stat's modifier lines (no base line) and returns its total
    static int AddStat(StatBreakdown into, Unit unit, StatType stat, string label,
        EffectDescriptor context = EffectDescriptor.None)
    {
        var part = unit.GetStatBreakdown(stat, label, context, includeBase: stat == StatType.MoveSpeed);
        into.AddLines(part);
        return part.total;
    }

    static StatBreakdown Check(StatBreakdown breakdown, int actual)
    {
        if (breakdown.total != actual)
            Debug.LogWarning($"[Breakdown] {breakdown.label}: parts total {breakdown.total}, but the game uses {actual}");

        return breakdown;
    }

    static string Signed(int value) => value >= 0 ? $"+{value}" : value.ToString();
}
