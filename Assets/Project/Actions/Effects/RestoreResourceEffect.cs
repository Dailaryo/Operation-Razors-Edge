using UnityEngine;

public class RestoreResourceEffect : IActionEffect
{
    private string resourceId;
    private int amount;

    //M32: restores one named class resource pool (a character can hold several)
    public RestoreResourceEffect(string resourceId, int amount)
    {
        this.resourceId = resourceId;
        this.amount = amount;
    }

    public void Execute(ActionContext ctx, CombatResolver resolver)
    {
        //Planning simulations replay this effect on the real unit: restore, cooldown and log only when it resolves
        if (resolver.IsSimulation) return;

        var pool = ctx.attacker.GetResource(resourceId);
        pool?.Restore(amount);
        ctx.attacker.SetCooldown(ctx.definition, Unit.CombatCooldown);

        if (pool != null)
            CombatLog.Add($"{ctx.attacker.unitName} restores {amount} {pool.definition.displayName}.");
    }
}