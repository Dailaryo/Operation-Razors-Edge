using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M30: one row of the level-up Skill ranks screen. The screen clones an inactive template row once per skill
public class SkillRankRow : MonoBehaviour
{
    public Button nameButton;   //shows the skill's description
    public TMP_Text nameLabel;  //name, attribute, class marker, ranks, total
    public Button minusButton;
    public Button plusButton;
}