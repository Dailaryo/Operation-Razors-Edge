using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M30: one row of a level-up feat screen. The screen clones an inactive template row once per feat
public class FeatRow : MonoBehaviour
{
    public Button nameButton;  //shows the feat's description
    public TMP_Text nameLabel; //name, category, bonus-list marker, status or reason
    public Button pickButton;  //Take / Take (free) / Remove
    public TMP_Text pickLabel;
}