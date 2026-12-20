using System.Collections.Generic;
using UnityEngine;

public class Unit
{
    public string unitName;
    public string characterId;
    public string groupTag = "";

    public bool isEnemy;
    public bool isExtracted = false;
    public bool provokeImmunity = false;

    public int maxHP;
    public int currentHP;
    public int initiativeRoll;
    public int initiativeModifier; //Initiative modifier at the last roll (CombatManager.RollInitiative): first tie-break
    public int xpValue;

    public List<StatusEffect> activeEffects = new List<StatusEffect>();

    //Planned actions this unit has not yet resolved this round (maintained by CombatResolver.ExecuteActions)
    public int pendingActionCount = 0;

    //Movement cost walked by this unit's own move actions this round (reset when resolution starts; Brutal Strike)
    public int tilesMovedThisRound = 0;
    public CombatAction armedReaction; //Reaction armed this round; cleared in the end phase
    public HashSet<string> triggerAttemptsThisRound = new HashSet<string>(); //Trigger Power: one attempt per power per round
    public bool defeatProcessed = false;     //Removal from the encounter has run (once per unit)
    public bool removedFromEncounter = false; //Out of the fight without dying (Microcosm): counts as dead
    public bool isInvulnerableTarget = false;   //Training target (D6-B): set by EnemyFactory from EnemyDefinition
    public string enemyId;                      //Set by EnemyFactory: the EnemyDefinition this unit was built from (null for the squad)
    public Unit.SaveType? riggedSave = null;    //Training: set by EnemyFactory. Saves of this type roll a natural 20, all others a natural 1
    public int? fixedInitiativeRoll = null;     //Training: set by EnemyFactory. Replaces the initiative d20 (RollInitiative)
    public bool usesDyingRules = true;          //Disabled/Dying at 0 HP and below (squad). False = dies at 0 HP (general enemies; set by EnemyFactory)
    public bool actsInSurpriseRound = false;    //Set by CombatManager.StartCombat: surprising side, or AlwaysActsInSurpriseRound
    public bool limitedToSingleAction = false;  //This round only: a single move OR standard action (surprise round). Set and cleared by CombatManager

    //d20/Pathfinder flat-footed: from combat start until this unit first acts. No Agility bonus to Defense and no
    //attacks of opportunity or reactions (unless Combat Reflexes). Set by CombatManager.StartCombat;
    //cleared by CombatResolver when the unit acts, or in the end phase once its turn has come round
    public bool IsFlatFooted { get; private set; } = false;

    public void SetFlatFooted(bool value)
    {
        IsFlatFooted = value;
        if (oaState != null) oaState.isFlatFooted = value;
    }
    private int invulnerableDamageThisRound = 0; //Running total for the damage log, cleared in the end phase
    public List<PatternStep> attackPattern;     //Scripted enemy pattern (D4): set by EnemyFactory, null/empty = utility planner
    public int patternStepIndex = 0;            //Current step; advanced by EnemyPlanner each round, wraps
    public List<IActionSource> actionSources = new List<IActionSource>();
    public List<IEffectSource> effectSources = new List<IEffectSource>();

    public Dictionary<ActionDefinition, int> cooldowns = new Dictionary<ActionDefinition, int>();

    //Uses of limited actions this combat (ActionDefinition.usesPerCombat). Cleared at combat start
    public Dictionary<ActionDefinition, int> combatUses = new Dictionary<ActionDefinition, int>();

    //Round in which Rampage last fired (once per round). Reset at combat start
    public int rampageRound = -1;

    //Savage Momentum (Helix Berserker): +1 untyped Accuracy per melee kill, up to +3, lost at the end of a round
    //with no melee kill. savageMomentumRound = the last round with a melee kill
    public const string SavageMomentumSource = PassiveIds.HelixSavageMomentum;
    public int savageMomentum = 0;
    public int savageMomentumRound = -1;

    public void GainSavageMomentum(int round)
    {
        savageMomentumRound = round;
        if (savageMomentum >= 3) return;

        SetSavageMomentum(savageMomentum + 1);
        CombatLog.Add($"{unitName}'s Savage Momentum: +{savageMomentum} attack.");
    }

    //End phase: no melee kill this round, so the momentum is lost
    public void CheckSavageMomentum(int round)
    {
        if (savageMomentum == 0 || savageMomentumRound == round) return;

        SetSavageMomentum(0);
        CombatLog.Add($"{unitName}'s Savage Momentum fades.");
    }

    public void ResetSavageMomentum()
    {
        SetSavageMomentum(0);
        savageMomentumRound = -1;
    }

    void SetSavageMomentum(int value)
    {
        var old = activeEffects.Find(e => e is StatBonusEffect && e.effectName.StartsWith(SavageMomentumSource));
        if (old != null) RemoveEffect(old);

        savageMomentum = value;
        if (value > 0)
            AddEffect(new StatBonusEffect(StatType.Accuracy, value, SavageMomentumSource) { isPersistent = true });
    }

    public int GetCombatUses(ActionDefinition action)
    {
        return combatUses.TryGetValue(action, out int used) ? used : 0;
    }

    public Vector2Int position;

    public System.Action<Unit> OnHealthChanged;
    public System.Action<Unit> OnDeath;

    public CharacterData sourceCharacterData;
    public Dictionary<string, ResourceState> resources = new Dictionary<string, ResourceState>(); //M32: one per resource-defining class, by resourceId
    public PowerPointManager.PowerPointState powerPoints;
    public OAState oaState;

    public const int CombatCooldown = -1; //Sentinel: used this combat, resets at combat start

    public enum AIBehaviorType
    {
        Aggressive, //prioritize damage
        Defender, //prioritize taunt/defense
        Balanced
    }

    public enum SaveType
    {
        Resolve,
        Response,
        Focus
    }

    public enum SizeCategory
    {
        Fine,
        Diminutive,
        Tiny,
        Small,
        Medium,
        Large,
        Huge,
        Gargantuan,
        Colossal
    }

    public AIBehaviorType behaviorType;

    public SizeCategory sizeCategory = SizeCategory.Medium;

    public bool HasPhantomProtocol
    {
        get
        {
            foreach (var effect in activeEffects)
                if (effect is PhantomProtocolEffect) return true;
            return false;
        }
    }

    //Re-entry guard: effects that read attribute modifiers inside GetStatModifiers
    //see the unmodified score while attribute modifiers are being collected
    private bool collectingAttributeModifiers = false;

    //initiativeRoll stays 0 until CombatManager.RollInitiative sets it at combat start
    public Unit(string name, bool enemy, int hp)
    {
        unitName = name;
        isEnemy = enemy;
        maxHP = hp;
        currentHP = hp;
    }
    public void TakeDamage(int damage)
    {
        int minimumDamage = Mathf.Max(1, damage);
        int afterDR = Mathf.Max(0, minimumDamage - GetDamageReduction());
        DrainInertialBarrier(minimumDamage - afterDR);

        //Kinetic Absorbtion: one per combat
        int absorption = 0;
        foreach (var effect in activeEffects)
        {
            if (effect is KineticAbsorptionEffect ka)
            {
                absorption = ka.GetAbsorption(this);
                break;
            }
        }

        int finalDamage = Mathf.Max(0, afterDR - absorption);

        //Maintained concentration powers: any damage forces a check
        if (finalDamage > 0)
            CheckConcentrationOnDamage(finalDamage);
        int beforeTempHP = finalDamage; //training target log: separates Kinetic Absorption from temp HP
        finalDamage = AbsorbWithTemporaryHP(finalDamage);

        // Resilience — once per combat survival
        foreach (var effect in activeEffects)
        {
            if (effect is ResilienceEffect resilience)
            {
                if (resilience.TryTrigger(this, finalDamage))
                {
                    currentHP = 1;
                    OnHealthChanged?.Invoke(this);
                    return;
                }
                break;
            }
        }

        // Bastion Last Stand — once per combat, holds at 1 HP
        foreach (var effect in activeEffects)
        {
            if (effect is BastionLastStandEffect lastStand)
            {
                if (lastStand.TryTrigger(this, finalDamage))
                {
                    currentHP = 1;
                    OnHealthChanged?.Invoke(this);
                    return;
                }
                break;
            }
        }


        //Invulnerable training target (D6-B): the full chain above has resolved. Log every stage,
        //then hold at 1 HP so later hits this round still resolve; the end phase restores full HP.
        if (isInvulnerableTarget)
        {
            invulnerableDamageThisRound += finalDamage;

            CombatLog.Add($"[Target] {unitName}: raw {damage} | DR -{minimumDamage - afterDR} " +
                          $"| absorbed -{afterDR - beforeTempHP} | temp HP -{beforeTempHP - finalDamage} " +
                          $"| applied {finalDamage} | round total {invulnerableDamageThisRound}");

            currentHP = Mathf.Max(1, currentHP - finalDamage);
            OnHealthChanged?.Invoke(this);
            return;
        }

        currentHP -= finalDamage;
        if (!CanAct()) EndConcentration("incapacitated");
        OnHealthChanged?.Invoke(this);
        if (IsDead()) OnDeath?.Invoke(this);
    }

    public int GetDamageReduction()
    {
        int best = 0;

        foreach (var source in effectSources)
        {
            foreach (var effect in source.GetEffects(this))
            {
                if (effect is DamageReductionEffect dr)
                    best = Mathf.Max(best, dr.amount);
            }
        }

        // Also check activeEffects for any temporarily applied DR
        foreach (var effect in activeEffects)
        {
            if (effect is DamageReductionEffect dr)
                best = Mathf.Max(best, dr.amount);
        }

        return best;
    }

    public StatusEffect AddEffect(StatusEffect newEffect)
    {
        if (IsImmuneTo(newEffect.descriptors, newEffect.sourceLevel, consume: true))
        {
            Debug.Log($"{unitName} is immune to {newEffect.effectName}");
            return null;
        }

        //Durations count the recipient's own turns. An effect landing during resolution on a unit with no actions
        //left this round would lose a round at the end phase without covering any of its turns, so extend it to
        //cover the unit's next turn (d20 "until your next turn"). Applies to buffs and debuffs alike
        if (CombatResolver.ResolutionInProgress && pendingActionCount == 0 &&
            !newEffect.isPersistent && !newEffect.lastsUntilHub && newEffect.duration > 0)
            newEffect.duration += 1;

        //Same effect doesn't stack (d20): keep one instance with the longer duration
        //and the stronger source level. Matching on name as well as type lets
        //differently-named instances of a shared class (StatBonusEffect) coexist.
        foreach (var existing in activeEffects)
        {
            if (existing.GetType() != newEffect.GetType() || existing.effectName != newEffect.effectName)
                continue;

            if (newEffect.isPersistent)
                existing.isPersistent = true;
            else if (!existing.isPersistent)
                existing.duration = Mathf.Max(existing.duration, newEffect.duration);

            existing.sourceLevel = Mathf.Max(existing.sourceLevel, newEffect.sourceLevel);
            existing.OnRefresh(newEffect);
            return existing;
        }

        //Otherwise apply new effect
        newEffect.OnApply(this);
        activeEffects.Add(newEffect);
        AudioEventBus.Fire(AudioEventIds.Combat.StatusEffectApplied);
        OnHealthChanged?.Invoke(this);
        return newEffect;
    }

    public void ProcessEffects()
    {
        //Iterate a snapshot: an expiring effect (e.g. ConcentrationEffect) may remove others
        foreach (var effect in new List<StatusEffect>(activeEffects))
        {
            if (!activeEffects.Contains(effect)) continue; //already removed this tick

            effect.OnTurnEnd(this);

            if (effect.IsExpired())
            {
                activeEffects.Remove(effect);
                effect.OnExpire(this);
                AudioEventBus.Fire(AudioEventIds.Combat.StatusEffectExpired);
            }
        }

        OnHealthChanged?.Invoke(this);
    }

    public void RemoveEffect<T>() where T : StatusEffect
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            if (i >= activeEffects.Count) continue; //an OnExpire removed others

            if (activeEffects[i] is T)
            {
                var effect = activeEffects[i];
                activeEffects.RemoveAt(i);
                effect.OnExpire(this);
            }
        }

        OnHealthChanged?.Invoke(this);
    }

    public void RemoveEffect(StatusEffect effect)
    {
        if (!activeEffects.Remove(effect)) return;

        effect.OnExpire(this);
        AudioEventBus.Fire(AudioEventIds.Combat.StatusEffectExpired);
        OnHealthChanged?.Invoke(this);
    }

    //Removes an effect without running its expiry logic: it is moving to another unit (Sympathetic Link)
    public bool DetachEffect(StatusEffect effect)
    {
        if (!activeEffects.Remove(effect)) return false;

        OnHealthChanged?.Invoke(this);
        return true;
    }

    public ConcentrationEffect GetConcentration()
    {
        return activeEffects.Find(e => e is ConcentrationEffect) as ConcentrationEffect;
    }

    public bool IsActionBlocked()
    {
        return activeEffects.Exists(e => e.BlocksActions && !IsSuppressed(e));
    }

    public bool IsManifestingBlocked()
    {
        return activeEffects.Exists(e => e.BlocksManifesting && !IsSuppressed(e));
    }

    //Highest concentration DC any active effect imposes on manifesting this power; 0 = no check
    public int GetManifestConcentrationDC(PsionicPowerDefinition power)
    {
        int best = 0;
        foreach (var effect in activeEffects)
            if (!IsSuppressed(effect))
                best = Mathf.Max(best, effect.GetManifestConcentrationDC(this, power));

        return best;
    }

    //Immediate death (e.g. negative levels >= character level)
    public void Kill()
    {
        //Invulnerable training target (D6-B): report the death effect, never die
        if (isInvulnerableTarget)
        {
            CombatLog.Add($"[Target] {unitName}: would be killed outright (death effect) — ignored, training target.");
            return;
        }

        currentHP = GetDeathThreshold();
        OnHealthChanged?.Invoke(this);
        OnDeath?.Invoke(this);
    }

    //End phase: an invulnerable training target returns to full HP and clears its round total
    public void ResetInvulnerableTarget()
    {
        if (!isInvulnerableTarget) return;

        if (invulnerableDamageThisRound > 0)
            CombatLog.Add($"[Target] {unitName}: took {invulnerableDamageThisRound} damage this round. HP reset to {GetMaxHP()}.");

        currentHP = GetMaxHP();
        invulnerableDamageThisRound = 0;
        OnHealthChanged?.Invoke(this);
    }

    //Manifester level after penalties (negative levels). 0 for non-manifesters
    public int GetEffectiveManifesterLevel()
    {
        int ml = sourceCharacterData != null ? sourceCharacterData.manifesterLevel : 0;

        var negative = activeEffects.Find(e => e is NegativeLevelsEffect) as NegativeLevelsEffect;
        if (negative != null) ml -= negative.levels;

        return Mathf.Max(0, ml);
    }

    //Free voluntary drop is deferred to the power-planning UI; it will call this
    public void EndConcentration(string reason)
    {
        var concentration = GetConcentration();
        if (concentration == null) return;

        CombatLog.Add($"{unitName} stops concentrating on {concentration.power.DisplayName} ({reason}).");
        RemoveEffect(concentration);
    }

    private void CheckConcentrationOnDamage(int damage)
    {
        var concentration = GetConcentration();
        if (concentration == null) return;

        ConcentrationManager.RequestDamagedCheck(this, damage, concentration.power.powerLevel,
            success => { if (!success) EndConcentration("damage"); },
            $"{unitName}: concentration check failed.");
    }

    //Temporary hit points soak damage before real HP; depleted buffers are removed
    private int AbsorbWithTemporaryHP(int damage)
    {
        foreach (var effect in new List<StatusEffect>(activeEffects))
        {
            if (damage <= 0) break;
            if (!(effect is TemporaryHitPointsEffect temp)) continue;

            int before = damage;
            damage = temp.Absorb(damage);
            CombatLog.Add($"{unitName}'s temporary hit points absorb {before - damage} damage.");

            if (temp.amount <= 0) RemoveEffect(temp);
        }
        return damage;
    }
    //Inertial Barrier counts the damage DR prevented toward its capacity
    private void DrainInertialBarrier(int prevented)
    {
        if (prevented <= 0) return;

        var barrier = activeEffects.Find(e => e is InertialBarrierEffect) as InertialBarrierEffect;
        if (barrier == null) return;

        barrier.remaining -= prevented;
        if (barrier.remaining <= 0)
        {
            CombatLog.Add($"{unitName}'s inertial barrier is discharged.");
            RemoveEffect(barrier);
        }
    }


    public void SetCooldown(ActionDefinition action, int turns)
    {
        cooldowns[action] = turns;
    }

    public void ReduceCooldowns()
    {
        List<ActionDefinition> keys = new List<ActionDefinition>(cooldowns.Keys);

        foreach (var action in keys)
        {
            if (cooldowns[action] == CombatCooldown) continue; // Don't decrement combat cooldowns
            cooldowns[action] = Mathf.Max(0, cooldowns[action] - 1);
        }
    }

    public void SetPosition(int x, int y)
    {
        position = new Vector2Int(x, y);
    }

    public bool IsDead()
    {
        return removedFromEncounter || currentHP <= GetDeathThreshold();
    }

    public bool IsDisabled()
    {
        return currentHP == 0 && !IsDead();
    }

    public bool IsDying()
    {
        return currentHP < 0 && currentHP > GetDeathThreshold();
    }

    //Class, path or mutation passive unlocked on this unit's character (Greater Rapid Healing and similar checks)
    public bool HasPassive(string passiveId) =>
        sourceCharacterData != null && sourceCharacterData.unlockedPassiveIds.Contains(passiveId);

    public bool IsStabilized()
    {
        return activeEffects.Exists(e => e is StabilizedState);
    }

    public int GetDeathThreshold()
    {
        //General enemies skip Disabled/Dying: dead at 0 HP
        if (!usesDyingRules) return 0;
        
        if (sourceCharacterData != null)
            return -sourceCharacterData.GetAttributeScore(StatType.Endurance);

        return -10; //fallback for units without CharacterData
    }

    public bool IsActionAvailable(ActionDefinition action)
    {
        int maxUses = action.GetUsesPerCombat(this);
        if (maxUses > 0 && GetCombatUses(action) >= maxUses) return false;

        if (!cooldowns.TryGetValue(action, out int cd))
            return true;

        //CombatCooldown (-1) = used this combat; ReduceCooldowns never takes regular cooldowns below 0
        return cd == 0;
    }

    //Actions from every source, without duplicates (Universal, class, feat or item can grant the same action).
    //ActionDatabase entries are shared instances, so reference equality identifies duplicates.
    public List<ActionDefinition> GetAllActions()
    {
        List<ActionDefinition> result = new List<ActionDefinition>();
        HashSet<ActionDefinition> seen = new HashSet<ActionDefinition>();

        foreach (var source in actionSources)
        {
            foreach (var action in source.GetActions(this))
            {
                if (seen.Add(action)) result.Add(action);
            }
        }

        return result;
    }

    public int GetMaxHP()
    {
        return Mathf.Max(1, GetStat(StatType.MaxHP));
    }

    public int GetStat(StatType stat, EffectDescriptor context = EffectDescriptor.None)
    {
        int baseValue = GetStatBase(stat);

        List<StatModifier> modifiers = CollectStatModifiers(stat, context);

        //Apply flat bonuses
        foreach (var mod in modifiers)
        {
            baseValue += mod.flatBonus;
        }

        //Apply multipliers
        foreach (var mod in modifiers)
        {
            baseValue = Mathf.RoundToInt(baseValue * mod.multiplier);
        }

        return baseValue;
    }

    //Base value of a stat before modifiers: shared by GetStat and GetStatBreakdown so the two can't drift apart
    int GetStatBase(StatType stat)
    {
        switch (stat)
        {
            case StatType.MaxHP:
                return maxHP;

            case StatType.MoveSpeed:
                return sourceCharacterData != null ? sourceCharacterData.moveSpeed : 6;

            case StatType.Power:
            case StatType.Agility:
            case StatType.Endurance:
            case StatType.Cognition:
            case StatType.Insight:
            case StatType.Presence:
                return sourceCharacterData != null ? sourceCharacterData.GetAttributeScore(stat) : 10;

            default:
                return 0;
        }
    }

    //GetStat as labelled parts (M33 3.3): the base value, every modifier that counts, the typed bonuses that lost to a
    //higher one of the same type (counts = false), and multipliers. The total is computed exactly as GetStat computes it.
    //Built only when a tooltip opens, never during planning
    //includeBase: false leaves out the "Base" line (the total still includes it) for callers that split the base themselves
    public StatBreakdown GetStatBreakdown(StatType stat, string label, EffectDescriptor context = EffectDescriptor.None,
        bool includeBase = true)
    {
        var breakdown = new StatBreakdown(label);

        int value = GetStatBase(stat);
        if (includeBase && value != 0)
            breakdown.AddBase("Base", value);

        var discarded = new List<StatModifier>();
        List<StatModifier> modifiers = CollectStatModifiers(stat, context, discarded);

        foreach (var mod in modifiers)
        {
            value += mod.flatBonus;
            breakdown.AddModifier(mod, true);
        }

        foreach (var mod in modifiers)
            value = Mathf.RoundToInt(value * mod.multiplier);

        foreach (var mod in discarded)
            breakdown.AddModifier(mod, false);

        breakdown.total = value;
        return breakdown;
    }

    //Debug: log which typed bonus wins when several of the same type compete. Off by default; stat lookups run
    //hundreds of times per planning click (simulation replays), so this floods the Console when on
    public static bool LogStackingDetails = false;

    //discarded: when given, receives the typed modifiers that lost to a stronger one of the same type (breakdowns only)
    private List<StatModifier> CollectStatModifiers(StatType stat, EffectDescriptor context = EffectDescriptor.None,
        List<StatModifier> discarded = null)
    {
        List<StatModifier> all = new List<StatModifier>();

        //Runtime effects
        foreach (var effect in activeEffects)
        {
            if (IsSuppressed(effect)) continue;

            all.AddRange(effect.GetStatModifiers(this));
            if (context != EffectDescriptor.None)
                all.AddRange(effect.GetConditionalStatModifiers(this, context));
        }

        //Source effects
        foreach (var source in effectSources)
        {
            foreach (var effect in source.GetEffects(this))
            {
                all.AddRange(effect.GetStatModifiers(this));
                if (context != EffectDescriptor.None)
                    all.AddRange(effect.GetConditionalStatModifiers(this, context));
            }
        }

        //Filter to requested stat
        all = all.FindAll(m => m.stat == stat);

        List<StatModifier> result = new List<StatModifier>();

        //Untyped and dodge modifiers always stack - add all of them
        result.AddRange(all.FindAll(m => m.bonusType == StatModifier.BonusType.Untyped));
        result.AddRange(all.FindAll(m => m.bonusType == StatModifier.BonusType.Dodge));

        //Typed modifiers: bonuses of one type don't stack (the highest counts) and penalties of one type don't stack
        //(the most severe counts); a bonus and a penalty of the same type both apply
        System.Array bonusTypes = System.Enum.GetValues(typeof(StatModifier.BonusType));

        foreach (StatModifier.BonusType type in bonusTypes)
        {
            if (type == StatModifier.BonusType.Untyped) continue;
            if (type == StatModifier.BonusType.Dodge) continue;

            List<StatModifier> pool = all.FindAll(m => m.bonusType == type);
            if (pool.Count == 0) continue;

            KeepStrongest(pool.FindAll(m => m.flatBonus >= 0), true, result, discarded, stat, type);
            KeepStrongest(pool.FindAll(m => m.flatBonus < 0), false, result, discarded, stat, type);
        }

        return result;
    }

    //Keeps the strongest of a group of same-type modifiers pulling one way: the highest bonus, or the most severe
    //penalty. The rest are discarded (breakdowns show them greyed as not stacking)
    void KeepStrongest(List<StatModifier> group, bool bonuses, List<StatModifier> result, List<StatModifier> discarded,
        StatType stat, StatModifier.BonusType type)
    {
        if (group.Count == 0) return;

        StatModifier best = group[0];
        foreach (var mod in group)
            if (bonuses ? mod.flatBonus > best.flatBonus : mod.flatBonus < best.flatBonus)
                best = mod;

        result.Add(best);

        if (discarded != null)
            foreach (var mod in group)
                if (mod != best)
                    discarded.Add(mod);

        if (group.Count > 1 && LogStackingDetails)
            Debug.Log($"{unitName}: {stat} {type} {(bonuses ? "bonus" : "penalty")} -- " +
                $"kept {best.flatBonus:+#;-#;0} from '{best.source}', ignored {group.Count - 1} other(s)");
    }

    public int GetAttribute(StatType type)
    {
        if (!CharacterProgression.IsCoreAttribute(type)) return 0;

        int score = sourceCharacterData != null ? sourceCharacterData.GetAttributeScore(type) : 10;

        //Nested read from an effect's GetStatModifiers: return the unmodified score
        if (collectingAttributeModifiers) return score;

        collectingAttributeModifiers = true;
        try
        {
            //Data score (base + species + ASI) plus active modifiers (buffs, drain)
            return Mathf.Max(0, GetStat(type));
        }
        finally
        {
            collectingAttributeModifiers = false;
        }
    }

    //Attribute score as labelled parts (M33 3.3), under the same re-entry guard GetAttribute uses. The stored score is
    //split into its base value (level-up increases included) and species modifier; drain and buffs follow as modifiers
    public StatBreakdown GetAttributeBreakdown(StatType attribute, string label)
    {
        collectingAttributeModifiers = true;
        try
        {
            var breakdown = new StatBreakdown(label);

            if (sourceCharacterData != null)
            {
                sourceCharacterData.GetAttributeScoreParts(attribute, out int baseScore, out int species);
                breakdown.AddBase("Base score", baseScore);
                if (species != 0) breakdown.AddPart("Species", species);
            }
            else
                breakdown.AddBase("Base score", 10);

            var modifiers = GetStatBreakdown(attribute, label, includeBase: false);
            breakdown.AddLines(modifiers);
            breakdown.total = Mathf.Max(0, modifiers.total); //GetAttribute floors the score at 0
            return breakdown;
        }
        finally
        {
            collectingAttributeModifiers = false;
        }
    }

    public int GetModifier(StatType attribute)
    {
        switch (attribute)
        {
            case StatType.Power:
            case StatType.Agility:
            case StatType.Endurance:
            case StatType.Cognition:
            case StatType.Insight:
            case StatType.Presence:
                int score = GetAttribute(attribute);
                return CharacterProgression.GetAbilityModifier(score);

            default:
                Debug.LogWarning($"Tried to get modifier for non-attribute stat: {attribute}");
                return 0;
        }
    }

    public int GetDerivedStat(StatType type, EffectDescriptor context = EffectDescriptor.None)
    {
        switch (type)
        {
            case StatType.MeleePower: return GetModifier(StatType.Power) + GetStat(StatType.MeleePower);
            case StatType.Accuracy: return GetModifier(StatType.Agility);
            case StatType.Response: return GetModifier(StatType.Agility) + GetStat(StatType.Response, context);
            case StatType.Resolve: return GetModifier(StatType.Endurance) + GetStat(StatType.Resolve, context);
            case StatType.Focus: return GetModifier(StatType.Insight) + GetStat(StatType.Focus, context);
            case StatType.Initiative:
                return GetModifier(StatType.Agility) + GetStat(StatType.Initiative);

            case StatType.BaseAttackBonus: return GetStat(StatType.BaseAttackBonus);
            case StatType.PresenceModifier: return GetModifier(StatType.Presence);
            case StatType.Defense: return GetModifier(StatType.Agility) + GetStat(StatType.Defense);

            default:
                Debug.LogWarning($"Unhandled derived stat: {type}");
                return 0;
        }
    }

    //Attack roll bonus: ability modifier (Power melee, Agility ranged or override) plus Accuracy modifiers
    //(Shaken, Sickened, Fighting Defensively). BAB is added separately by the caller.
    public int GetAccuracy(bool isMelee, bool useAgilityOverride = false)
    {
        int ability = (useAgilityOverride || !isMelee)
            ? GetModifier(StatType.Agility)
            : GetModifier(StatType.Power);

        int unarmed = (isMelee && IsUnarmed()) ? GetStat(StatType.UnarmedAccuracy) : 0;
        //Attack-type-only accuracy: Power Attack (melee), Deadly Aim (ranged)
        int attackTypeOnly = isMelee ? GetStat(StatType.MeleeAccuracy) : GetStat(StatType.RangedAccuracy);

        return ability + GetStat(StatType.Accuracy) + attackTypeOnly + unarmed;
    }

    //Unarmed: no main-hand weapon, or one tagged Unarmed. Units without CharacterData use natural attacks, not unarmed strikes
    public bool IsUnarmed()
    {
        if (sourceCharacterData == null) return false;
        if (!sourceCharacterData.HasItemEquipped(EquipmentSlot.MainHand)) return true;

        ItemInstance instance = sourceCharacterData.GetEquippedItem(EquipmentSlot.MainHand);
        var weapon = instance != null ? ItemDatabase.Get(instance.definitionId) : null;
        return weapon == null || weapon.weaponTag == WeaponTag.Unarmed;
    }

    //Debug breakdown of GetAccuracy, built from the attack breakdown without BAB (CombatResolver logs BAB beside it):
    //"POW +8, Improved Combat Martial Arts +1, Tactical Uplink +2"
    public string DescribeAccuracy(bool isMelee, bool useAgilityOverride = false)
    {
        return StatBreakdowns.Attack(this, isMelee, useAgilityOverride, includeBAB: false).ToInlineString();
    }

    //MeleePower damage bonus by source, for the damage breakdown: the POW modifier, then each MeleePower modifier that
    //applies (Enhanced Musculature, Berserk Apotheosis, ...). Built from the melee damage breakdown, so a bonus beaten by
    //a higher one of the same type is left out, as GetStat leaves it out
    public List<(string label, int amount)> GetMeleePowerParts()
    {
        var parts = new List<(string label, int amount)>();

        foreach (var line in StatBreakdowns.MeleeDamageBonus(this).lines)
            if (line.counts) parts.Add((line.label, line.amount));

        return parts;
    }

    //Unarmed strike die: 1d4 base, raised by the unarmed feat chain (highest wins)
    public int GetUnarmedDamageDie()
    {
        var feats = sourceCharacterData?.equippedFeatIds;
        if (feats == null) return 4;

        if (feats.Contains(FeatIds.ImprovedBrawl)) return 8;
        if (feats.Contains(FeatIds.Brawl)) return 6;
        return 4;
    }

    //d20: an unarmed character threatens (and makes OAs) only with Combat Martial Arts.
    //Units without CharacterData use natural attacks and always threaten. Gate is wired but commented out in ThreatZoneManager
    public bool CanThreatenUnarmed()
    {
        if (!IsUnarmed()) return true;
        return sourceCharacterData != null && sourceCharacterData.HasFeat(FeatIds.CombatMartialArts);
    }

    public int GetDefense()
    {
        int baseValue = 10;

        //Flat-footed: loses a positive Agility bonus (penalties still apply).
        //DEFERRED: dodge bonuses should also be lost while flat-footed; Uncanny Dodge would keep both
        int agilityMod = GetModifier(StatType.Agility);
        int avoidance = (IsFlatFooted ? Mathf.Min(0, agilityMod) : agilityMod) + GetStat(StatType.Defense);

        int protection = GetProtection();
        
        int naturalArmor = GetStat(StatType.NaturalArmor);

        return baseValue + avoidance + protection + naturalArmor;
    }

    public int GetProtection()
    {
        if (sourceCharacterData == null) return 0;

        if (!sourceCharacterData.HasItemEquipped(EquipmentSlot.Armor)) return 0;

        ItemInstance armorInstance = sourceCharacterData.GetEquippedItem(EquipmentSlot.Armor);

        var armor = ItemDatabase.Get(armorInstance.definitionId);
        if (armor == null) return 0;

        int fullProtection = 0;
        foreach (var mod in armor.statModifiers)
        {
            if (mod.stat == StatType.Response)
                fullProtection += mod.flatBonus;
        }

        // Check proficiency — unproficient units receive a capped bonus
        bool proficient = IsArmorProficient(armor.armorWeightClass);
        if (proficient) return fullProtection;

        int cap = armor.armorWeightClass switch
        {
            ItemDefinition.ArmorWeightClass.Light   => 1,
            ItemDefinition.ArmorWeightClass.Medium  => 2,
            ItemDefinition.ArmorWeightClass.Heavy   => 3,
            ItemDefinition.ArmorWeightClass.Powered => 3,
            _                                       => fullProtection
        };

        return Mathf.Min(fullProtection, cap);
    }

    private bool IsArmorProficient(ItemDefinition.ArmorWeightClass weightClass)
    {
        if (weightClass == ItemDefinition.ArmorWeightClass.None) return true;

        var feats = sourceCharacterData?.equippedFeatIds;
        if (feats == null) return false;

        return weightClass switch
        {
            ItemDefinition.ArmorWeightClass.Light   => feats.Contains(FeatIds.ArmorProficiencyLight),
            ItemDefinition.ArmorWeightClass.Medium  => feats.Contains(FeatIds.ArmorProficiencyMedium),
            ItemDefinition.ArmorWeightClass.Heavy   => feats.Contains(FeatIds.ArmorProficiencyHeavy),
            ItemDefinition.ArmorWeightClass.Powered => feats.Contains(FeatIds.ArmorProficiencyHeavy), // powered uses heavy prof
            _                                       => true
        };
    }

    public int GetMassiveDamageThreshold()
    {
        int endScore = sourceCharacterData != null
            ? sourceCharacterData.GetAttributeScore(StatType.Endurance)
            : 10;

        int level = sourceCharacterData?.level ?? 1;

        int baseMDT = endScore + (level * 2);

        // Additive bonuses from feats and passives (e.g. ImprovedDamageThreshold)
        baseMDT += GetStat(StatType.MassiveDamageThreshold);

        return baseMDT;
    }

    public int GetSaveValue(SaveType type, EffectDescriptor context = EffectDescriptor.None)
    {
        switch (type)
        {
            case SaveType.Resolve: return GetDerivedStat(StatType.Resolve, context);
            case SaveType.Response: return GetDerivedStat(StatType.Response, context);
            case SaveType.Focus: return GetDerivedStat(StatType.Focus, context);

            default:
                Debug.LogWarning($"Unhandled SaveType: {type}");
                return 0;
        }
    }

    public SaveRoll RollSave(SaveType type, EffectDescriptor context = EffectDescriptor.None, bool log = true)
        => RollSave(type, out _, context, log);

    public SaveRoll RollSave(SaveType type, out int natural, EffectDescriptor context = EffectDescriptor.None, bool log = true)
    {
        //Training targets (TR-02): natural 20 on their own save type, natural 1 on every other
        natural = riggedSave.HasValue ? (type == riggedSave.Value ? 20 : 1) : Random.Range(1, 21);
        int value = GetSaveValue(type, context);
        var save = new SaveRoll(natural + value, natural);

        //M33: the roll's parts for its log line (SaveRoll.Record adds the DC)
        save.parts = new StatBreakdown($"{unitName}'s {type} save");
        save.parts.AddBase("d20", natural);
        save.parts.AddLines(StatBreakdowns.Save(this, type, context));
        save.parts.total = save.total;

        if (log) Debug.Log($"{unitName} {type} save: {natural} + {value} = {save}");

        return save;
    }

    public void ApplyFeats()
    {
        if (sourceCharacterData == null)
        {
            Debug.LogWarning($"{unitName}: ApplyFeats called but sourceCharacterData is null");
            return;
        }

        foreach (string featId in sourceCharacterData.equippedFeatIds)
        {
            var feat = FeatDatabase.Get(featId);
            if (feat == null) continue;

            if (!feat.MeetsPrerequisites(sourceCharacterData))
                Debug.LogWarning($"{unitName}: Feat '{feat.displayName}' prerequisites not met — check authoring order.");

            if (feat.actionSource != null)
                actionSources.Add(feat.actionSource);

            if (feat.effectSource != null)
            {
                // Persistent effects modify unit state directly on apply — route through AddEffect()
                // Stat bonus effects are polled passively — route through effectSources
                foreach (var effect in feat.effectSource.GetEffects(this))
                {
                    if (effect.isPersistent)
                    {
                        StatusEffect instance = effect.CreateInstance();
                        instance.isPassive = true;
                        AddEffect(instance);
                    }
                    else
                        effectSources.Add(new SimpleEffectSource(new List<StatusEffect> { effect }));
                }
            }
            if (CharacterFactory.LogBuildDetails)
                Debug.Log($"{unitName}: Applied feat '{feat.displayName}'");
        }
    }

    public void RemoveFeats()
    {
        if (sourceCharacterData == null) return;

        foreach (string featId in sourceCharacterData.equippedFeatIds)
        {
            var feat = FeatDatabase.Get(featId);
            if (feat == null) continue;

            if (feat.actionSource != null)
                actionSources.Remove(feat.actionSource);

            if (feat.effectSource != null)
                effectSources.Remove(feat.effectSource);
        }
    }

    //M32: every class the character has, each at its own class level. Base attack and saves are each class's whole-number
    //bonus added together (D1). Class actions, choice options and passives are read once for the whole character
    public void ApplyClass()
    {
        if (sourceCharacterData == null)
        {
            Debug.LogWarning($"{unitName}: ApplyClass called but sourceCharacterData is null");
            return;
        }

        var data = sourceCharacterData;
        var classIds = data.GetClassesInOrder();
        if (classIds.Count == 0) return;

        //Class actions from every class's level table (ClassActionSource walks each at its own class level)
        actionSources.Add(new ClassActionSource(data));

        bool anyPsionicClass = false;

        foreach (var classId in classIds)
        {
            var classDef = ClassDatabase.Get(classId);
            if (classDef == null) continue;

            int classLevel = data.GetClassLevel(classId);
            if (classDef.isPsionicClass) anyPsionicClass = true;

            //One pool per class that defines a resource, at that class's level (3.5)
            if (classDef.resource != null)
                resources[classDef.resource.resourceId] = new ResourceState(classDef.resource, classLevel);

            //Base attack and saves at this class's level. Untyped bonuses stack, so the classes add together
            effectSources.Add(new SimpleEffectSource(new List<StatusEffect>
            {
                new StatBonusEffect(StatType.BaseAttackBonus, classDef.GetBAB(classLevel),
                    classId, StatModifier.BonusType.Untyped),
                new StatBonusEffect(StatType.Resolve, classDef.GetSaveBonus(classDef.resolveSave, classLevel),
                    classId, StatModifier.BonusType.Untyped),
                new StatBonusEffect(StatType.Response, classDef.GetSaveBonus(classDef.responseSave, classLevel),
                    classId, StatModifier.BonusType.Untyped),
                new StatBonusEffect(StatType.Focus, classDef.GetSaveBonus(classDef.focusSave, classLevel),
                    classId, StatModifier.BonusType.Untyped),
            }));

            if (CharacterFactory.LogBuildDetails)
                Debug.Log($"{unitName}: Applied class '{classDef.displayName}' at class level {classLevel}");
        }

        //Known psionic powers, once, if any class is psionic
        if (anyPsionicClass)
            actionSources.Add(new PowerActionSource(data));

        // Apply effects from taken choice options. Their passives were recorded on the character when the option
        // was taken (ChoiceOption.ApplyPassives); building a unit only reads them
        foreach (var node in ChoiceNodeDatabase.Definitions.Values)
        {
            foreach (var option in node.options)
            {
                if (!sourceCharacterData.takenChoiceOptionIds.Contains(option.optionId)) continue;

                if (option.effectSource != null)
                    AddClassEffectSource(option.effectSource);
            }
        }

        // Apply passive unlocks from class level table
        foreach (string passiveId in sourceCharacterData.unlockedPassiveIds)
        {
            var passive = PassiveDatabase.Get(passiveId);
            if (passive == null) continue;

            if (passive.effectSource != null)
                AddClassEffectSource(passive.effectSource);

            if (CharacterFactory.LogBuildDetails)
                Debug.Log($"{unitName}: Applied passive '{passive.displayName}'");
        }
    }

    //Class passives and choice options. Effects flagged instancedPassive get their own copy in activeEffects
    //(OnApply runs, per-unit state, found by activeEffects lookups); the rest stay one shared effectSources entry.
    //A source with nothing instanced is added as-is, so sources that build their effects per unit keep doing so
    void AddClassEffectSource(IEffectSource source)
    {
        var effects = source.GetEffects(this);
        if (!effects.Exists(e => e.instancedPassive))
        {
            effectSources.Add(source);
            return;
        }

        var shared = new List<StatusEffect>();
        foreach (var effect in effects)
        {
            if (effect.instancedPassive)
            {
                StatusEffect instance = effect.CreateInstance();
                instance.isPassive = true;
                AddEffect(instance);
            }
            else
                shared.Add(effect);
        }

        if (shared.Count > 0)
            effectSources.Add(new SimpleEffectSource(shared));
    }

    public void ApplyBackground()
    {
        if (sourceCharacterData == null)
        {
            Debug.LogWarning($"{unitName}: ApplyBackground called but sourceCharacterData is null");
            return;
        }

        if (string.IsNullOrEmpty(sourceCharacterData.backgroundId)) return;

        var background = BackgroundDatabase.Get(sourceCharacterData.backgroundId);
        if (background == null) return;

        //Apply passive effects
        if (background.effectSource != null)
            effectSources.Add(background.effectSource);

        //Apply stat bonuses
        if (background.statBonuses != null && background.statBonuses.Count > 0)
        {
            var bonusEffects = new List<StatusEffect>();

            foreach (var mod in background.statBonuses)
            {
                bonusEffects.Add(new StatBonusEffect(
                    mod.stat,
                    mod.flatBonus,
                    background.backgroundId,
                    mod.bonusType));
            }

            effectSources.Add(new SimpleEffectSource(bonusEffects));
        }

        // Apply background skill bonuses (granted when a background skill was already a class skill)
        if (sourceCharacterData.backgroundSkillBonuses != null &&
            sourceCharacterData.backgroundSkillBonuses.Count > 0)
        {
            var bonusEffects = new List<StatusEffect>();

            foreach (var mod in sourceCharacterData.backgroundSkillBonuses)
            {
                bonusEffects.Add(new StatBonusEffect(
                    mod.stat,
                    mod.flatBonus,
                    mod.source,
                    mod.bonusType));
            }

            effectSources.Add(new SimpleEffectSource(bonusEffects));
        }

        if (CharacterFactory.LogBuildDetails)
            Debug.Log($"{unitName}: Applied background '{background.displayName}'");
    }

    public class ResourceState
    {
        public ClassDefinition.ResourceDefinition definition;
        public int current;
        public int max;

        public ResourceState(ClassDefinition.ResourceDefinition def, int level)
        {
            this.definition = def;
            int levelMax = def.GetMaxAtLevel(level);
            this.max = levelMax;
            this.current = levelMax;
        }

        public bool CanAfford(int cost) => current >= cost;

        public void Spend(int cost)
        {
            current -= cost;
            if (current < 0) current = 0;
        }

        public void Regen()
        {
            if (definition.regenMode != ClassDefinition.ResourceDefinition.RegenMode.PerTurn) return;
            current = Mathf.Min(current + definition.regenAmount, max);
        }

        public void Restore(int amount)
        {
            current = Mathf.Min(current + amount, max);
        }
    }

    //M32: a class resource pool by ID (ResourceIds); null if the character has no class that defines it
    public ResourceState GetResource(string resourceId)
    {
        if (string.IsNullOrEmpty(resourceId)) return null;
        return resources.TryGetValue(resourceId, out var pool) ? pool : null;
    }

    //An action that names no pool has nothing to check. A named pool the unit doesn't have can't pay
    public bool HasResource(string resourceId, int cost)
    {
        if (cost <= 0 || string.IsNullOrEmpty(resourceId)) return true;
        var pool = GetResource(resourceId);
        return pool != null && pool.CanAfford(cost);
    }

    public void SpendResource(string resourceId, int cost)
    {
        GetResource(resourceId)?.Spend(cost);
    }

    //Per-turn regeneration for every pool (only PerTurn pools regenerate)
    public void RegenResources()
    {
        foreach (var pool in resources.Values)
            pool.Regen();
    }

    //M32: level in one class (0 for classless units). Class features scale with their own class's level (3.4)
    public int GetClassLevel(string classId)
    {
        return sourceCharacterData != null ? sourceCharacterData.GetClassLevel(classId) : 0;
    }

    //M32: a class feature's save DC: 10 + half the level in the granting class + the ability modifier
    public int GetClassFeatureDC(string classId, StatType ability)
    {
        return 10 + GetClassLevel(classId) / 2 + GetModifier(ability);
    }

    //A feat's save DC: 10 + half the character level + the ability modifier (Knockout Punch, Frightful Presence).
    //Classless units count as level 1
    public int GetCharacterLevelDC(StatType ability)
    {
        int level = sourceCharacterData != null ? sourceCharacterData.level : 1;
        return 10 + level / 2 + GetModifier(ability);
    }

    public void ApplyEquipment()
    {
        if (sourceCharacterData == null)
        {
            Debug.LogWarning($"{unitName}: ApplyEquipment called but sourceCharacterData is null");
            return;
        }

        int cyberneticCapacity = sourceCharacterData.GetCyberneticCapacity();
        int cyberneticsEquipped = sourceCharacterData.GetEquippedCyberneticCount();

        if (cyberneticsEquipped > cyberneticCapacity)
        {
            int excess = cyberneticsEquipped - cyberneticCapacity;
            int penalty = excess * 2;

            effectSources.Add(new SimpleEffectSource(new List<StatusEffect>
        {
            new StatBonusEffect(
                StatType.Resolve,
                -penalty,
                StatusEffectIds.CyberneticOverload,
                StatModifier.BonusType.Untyped),

            new StatBonusEffect(
                StatType.Response,
                -penalty,
                StatusEffectIds.CyberneticOverload,
                StatModifier.BonusType.Untyped)
        }));

            Debug.LogWarning($"{unitName}: Cybernetic overload — {cyberneticsEquipped}/{cyberneticCapacity} slots used, -{penalty} to Resolve and Response");
        }

        foreach (var kvp in sourceCharacterData.equippedItemIds)
        {
            ItemInstance instance = kvp.Value;
            var item = ItemDatabase.Get(instance.definitionId);
            if (item == null) continue;

            if (item.actionSource != null)
                actionSources.Add(item.actionSource);

            if (item.effectSource != null)
                effectSources.Add(item.effectSource);

            // Apply installed mods
            foreach (string modId in instance.installedModIds)
            {
                var mod = ItemModDatabase.Get(modId);
                if (mod == null) continue;

                if (mod.effectSource != null)
                    effectSources.Add(mod.effectSource);

                foreach (var modStat in mod.statModifiers)
                {
                    effectSources.Add(new SimpleEffectSource(new List<StatusEffect>
                    {
                        new StatBonusEffect(modStat.stat, modStat.flatBonus, modId, modStat.bonusType)
                    }));
                }

                if (CharacterFactory.LogBuildDetails)
                    Debug.Log($"{unitName}: Applied mod '{mod.displayName}' from '{item.displayName}'");
            }

            if (CharacterFactory.LogBuildDetails)
                Debug.Log($"{unitName}: Applied item '{item.displayName}' in slot {kvp.Key}");
        }
    }

    public void RemoveEquipment()
    {
        if (sourceCharacterData == null) return;

        foreach (var kvp in sourceCharacterData.equippedItemIds)
        {
            var item = ItemDatabase.Get(kvp.Value.definitionId);
            if (item == null) continue;

            if (item.actionSource != null)
                actionSources.Remove(item.actionSource);

            if (item.effectSource != null)
                effectSources.Remove(item.effectSource);
        }
    }

    public void ApplySpecies()
    {
        if (sourceCharacterData == null)
        {
            Debug.LogWarning($"{unitName}: ApplySpecies called but sourceCharacterData is null");
            return;
        }

        if (string.IsNullOrEmpty(sourceCharacterData.speciesId)) return;

        var species = SpeciesDatabase.Get(sourceCharacterData.speciesId);
        if (species == null) return;

        //Apply actions
        if (species.actionSource != null)
            actionSources.Add(species.actionSource);

        //Apply passive effects
        if (species.effectSource != null)
            effectSources.Add(species.effectSource);

        //Apply stat bonuses
        if (species.statBonuses != null && species.statBonuses.Count > 0)
        {
            var bonusEffects = new List<StatusEffect>();

            foreach (var mod in species.statBonuses)
            {
                //Core attributes are applied at the data level (CharacterData.GetAttributeScore)
                if (CharacterProgression.IsCoreAttribute(mod.stat)) continue;

                bonusEffects.Add(new StatBonusEffect(
                    mod.stat,
                    mod.flatBonus,
                    species.speciesId,
                    mod.bonusType));
            }

            effectSources.Add(new SimpleEffectSource(bonusEffects));
        }

        // Apply species passives
        foreach (string passiveId in species.passiveIds)
        {
            var passive = PassiveDatabase.Get(passiveId);
            if (passive == null) continue;

            if (passive.effectSource != null)
                effectSources.Add(passive.effectSource);

            if (CharacterFactory.LogBuildDetails)
                Debug.Log($"{unitName}: Applied species passive '{passive.displayName}'");
        }

        if (CharacterFactory.LogBuildDetails)
            Debug.Log($"{unitName}: Applied species '{species.displayName}'");
    }

    //planningBonus: speed from planned actions not yet resolved (Burst on self).
    //Added before Slowed halves the total, matching d20 order (bonuses, then halving)
    public int GetMoveSpeed(int planningBonus = 0)
    {
        int speed = GetStat(StatType.MoveSpeed) + planningBonus;

        if (IsDisabled() || activeEffects.Exists(e => e.HalvesSpeed && !IsSuppressed(e)))
            speed = Mathf.Max(1, speed / 2);

        return speed;
    }

    public int GetSkillModifierBonus(StatType stat)
    {
        List<StatModifier> modifiers = CollectStatModifiers(stat);
        int total = 0;

        foreach (var mod in modifiers)
        {
            total += mod.flatBonus;
        }

        return total;
    }

    public int GetBAB()
    {
        return GetSkillModifierBonus(StatType.BaseAttackBonus);
    }

    //Average base damage of the main-hand weapon (dice + bonus), mirroring CombatResolver.RollBaseDamage; unarmed 1d4 = 2.5.
    //Shared estimate for simulations (EnemyPlanner, ActionValidator, GridHighlighter); replaces the retired attackRating.
    public float GetExpectedBaseDamage()
    {
        if (sourceCharacterData != null && sourceCharacterData.HasItemEquipped(EquipmentSlot.MainHand))
        {
            ItemInstance instance = sourceCharacterData.GetEquippedItem(EquipmentSlot.MainHand);
            var weapon = instance != null ? ItemDatabase.Get(instance.definitionId) : null;

            if (weapon != null)
                return weapon.damageDiceCount * (weapon.damageDiceSides + 1) / 2f + weapon.damageBonus;
        }

        return 2.5f;
    }

    //Highest miss chance from active effects and effect sources (miss chances don't stack)
    public int GetMissChance(bool outgoing) => GetMissChance(outgoing, out _);

    //source: effectName of the effect that supplies the highest miss chance (null when there is none)
    public int GetMissChance(bool outgoing, out string source)
    {
        int best = 0;
        source = null;

        foreach (var effect in activeEffects)
        {
            if (IsSuppressed(effect)) continue;

            int chance = outgoing ? effect.GetOutgoingMissChance(this) : effect.GetIncomingMissChance(this);
            if (chance > best) { best = chance; source = effect.effectName; }
        }

        foreach (var src in effectSources)
        {
            foreach (var effect in src.GetEffects(this))
            {
                int chance = outgoing ? effect.GetOutgoingMissChance(this) : effect.GetIncomingMissChance(this);
                if (chance > best) { best = chance; source = effect.effectName; }
            }
        }

        return best;
    }

    //An effect is suppressed while another effect on this unit suppresses one of its descriptors
    public bool IsSuppressed(StatusEffect effect)
    {
        if (effect.descriptors == EffectDescriptor.None) return false;

        if (AuraOfCalm.Suppresses(this, effect)) return true;

        foreach (var other in activeEffects)
        {
            if (other == effect) continue;
            if ((effect.descriptors & other.SuppressedDescriptors) != 0) return true;
        }

        return false;
    }

    //Damage from a mind-affecting source after the lowest active multiplier
    public int ApplyMindAffectingDamageReduction(int damage)
    {
        float multiplier = 1f;
        foreach (var effect in activeEffects)
            multiplier = Mathf.Min(multiplier, effect.MindAffectingDamageMultiplier);

        return Mathf.FloorToInt(damage * multiplier);
    }

    //True if a successful save against these descriptors negates the effect entirely
    public bool NegatesOnSuccessfulSave(EffectDescriptor incoming)
    {
        foreach (var effect in activeEffects)
            if (effect.NegatesOnSuccessfulSave(incoming)) return true;

        return false;
    }

    public void NotifySaveFailed(SaveType save, EffectDescriptor incoming)
    {
        foreach (var effect in new List<StatusEffect>(activeEffects))
            effect.OnSaveFailed(this, save, incoming);
    }

    public bool HasBlindSight
    {
        get
        {
            foreach (var source in effectSources)
            {
                foreach (var effect in source.GetEffects(this))
                {
                    if (effect is BlindSightEffect) return true;
                }
            }
            return false;
        }
    }

    public int BlindSightRange
    {
        get
        {
            foreach (var source in effectSources)
            {
                foreach (var effect in source.GetEffects(this))
                {
                    if (effect is BlindSightEffect bse) return bse.range;
                }
            }
            return 0;
        }
    }

    public int GetEffectiveResourceCost(ActionDefinition def)
    {
        int cost = def.resourceCost;

        if (def.actionID == ActionIds.Overcharge &&
            activeEffects.Exists(e => e is CyberneticMasteryEffect))
        {
            cost = Mathf.Max(0, cost - 1);
        }

        return cost;
    }

    public bool IsImmuneTo(EffectDescriptor incoming, int sourceLevel = 0, bool consume = false)
    {
        if (incoming == EffectDescriptor.None) return false;

        //Mindless creatures are immune to mind-affecting effects
        if ((incoming & EffectDescriptor.MindAffecting) != 0 &&
            sourceCharacterData != null && sourceCharacterData.IsMindless)
            return true;

        foreach (var effect in activeEffects)
        {
            if (!effect.BlocksDescriptors(incoming, sourceLevel, this)) continue;
            if (consume) effect.OnBlockedDescriptors(this, incoming);
            return true;
        }

        foreach (var source in effectSources)
            foreach (var effect in source.GetEffects(this))
                if (effect.BlocksDescriptors(incoming, sourceLevel, this)) return true;

        return false;
    }

    //Abilities that let this unit act in every surprise round (StatusEffect.ActsInSurpriseRound)
    public bool AlwaysActsInSurpriseRound()
    {
        foreach (var effect in activeEffects)
            if (effect.ActsInSurpriseRound && !IsSuppressed(effect)) return true;

        foreach (var source in effectSources)
            foreach (var effect in source.GetEffects(this))
                if (effect.ActsInSurpriseRound) return true;

        return false;
    }

    //Dead, dying (unconscious) and stabilized units cannot act.
    //Disabled (0 HP) units CAN act: one move or standard action per round (ActionEconomyResolver).
    public bool CanAct()
    {
        return !isExtracted && !IsDead() && !IsDying() && !IsStabilized();
    }
}
