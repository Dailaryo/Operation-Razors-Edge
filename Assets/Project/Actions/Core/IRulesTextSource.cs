using UnityEngine;

//M33: an effect whose numbers appear in rules text ({dc}, {damage}, {duration}). Report values from the same fields
//and methods Execute uses, so the text always shows what combat rolls. Action effects and the status effects that
//feats and passives grant can both implement it. A power's {dc} comes from its definition: effects don't report it
public interface IRulesTextSource
{
    //values.user: the character the text is for; null = no character (creation screen, merchant list), so the
    //RulesValues builders report formulas
    void AddRulesValues(RulesValues values);
}