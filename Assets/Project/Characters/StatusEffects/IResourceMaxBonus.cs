using UnityEngine;

//An effect that raises a class resource pool's maximum directly (in OnApply) instead of through a stat modifier.
//Resource maximum breakdowns (M33) find these by scanning active effects
public interface IResourceMaxBonus
{
    string ResourceMaxBonusId { get; }     //ResourceIds pool the bonus goes to (null = none)
    int ResourceMaxBonus { get; }
    string ResourceMaxBonusSource { get; } //Source for the breakdown line's name lookup (step 6)
}